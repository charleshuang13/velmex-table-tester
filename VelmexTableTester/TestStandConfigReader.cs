using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace VelmexTableTester
{
    public class ImportedSettings
    {
        public string SourceFile = "";
        public string VmxPort = "";
        public string Unit = "";
        public string MotorDescription = "";
        public int? MotorType;
        public int? Acceleration;
        public int? Speed;
        public int? HomeSpeed;
        public int? HomeSteps;
        public int? IncrementalForHome;
        public int? LimitSwitch;
        public string VroPort = "";
        public int? VroBaud;
        public bool? HasVelmexEncoder;
        public bool? UseVro;
        public List<string> Notes = new List<string>();

        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("来源：" + SourceFile);
            if (!string.IsNullOrEmpty(VmxPort)) sb.AppendLine("VXM 串口：" + VmxPort);
            if (!string.IsNullOrEmpty(Unit)) sb.AppendLine("单位(Unit)：" + Unit);
            if (!string.IsNullOrEmpty(MotorDescription)) sb.AppendLine("电机：" + MotorDescription);
            if (MotorType.HasValue) sb.AppendLine("MotorType：" + MotorType.Value);
            if (Acceleration.HasValue) sb.AppendLine("加速度：" + Acceleration.Value);
            if (Speed.HasValue) sb.AppendLine("运行速度：" + Speed.Value + " 步/秒");
            if (HomeSpeed.HasValue) sb.AppendLine("回零速度：" + HomeSpeed.Value + " 步/秒");
            if (HomeSteps.HasValue) sb.AppendLine("Home 步数：" + HomeSteps.Value);
            if (IncrementalForHome.HasValue) sb.AppendLine("回零中间步数：" + IncrementalForHome.Value);
            if (LimitSwitch.HasValue) sb.AppendLine("限位模式：" + LimitSwitch.Value);
            if (!string.IsNullOrEmpty(VroPort)) sb.AppendLine("VRO 串口：" + VroPort);
            if (VroBaud.HasValue) sb.AppendLine("VRO 波特率：" + VroBaud.Value);
            if (HasVelmexEncoder.HasValue) sb.AppendLine("HasVelmexEncoder：" + HasVelmexEncoder.Value);
            if (UseVro.HasValue) sb.AppendLine("VROSetup.UseVRO：" + UseVro.Value);
            foreach (var n in Notes) sb.AppendLine("说明：" + n);
            return sb.ToString();
        }
    }

    /// <summary>
    /// 读现场 TestStand 站配置：
    ///  1) StationGlobals.ini（TestStand 全局变量 XML）：iVROComPort / iVROBaudRate / HasVelmexEncoder
    ///  2) StationSettings.xml（站设置）：CoffinSettings.VMXSetup.ComPort + Motor1 参数 + VROSetup
    /// </summary>
    public static class TestStandConfigReader
    {
        public static readonly string[] StationGlobalsCandidates = new string[]
        {
            @"C:\ProgramData\National Instruments\TestStand 2020 (32-bit)\Cfg\StationGlobals.ini",
            @"C:\ProgramData\National Instruments\TestStand 2020 (64-bit)\Cfg\StationGlobals.ini",
            @"C:\ProgramData\National Instruments\TestStand 2021 (32-bit)\Cfg\StationGlobals.ini",
            @"C:\ProgramData\National Instruments\TestStand 2021 (64-bit)\Cfg\StationGlobals.ini",
            @"C:\ProgramData\National Instruments\TestStand 2013\Cfg\StationGlobals.ini",
            @"C:\Station\StationGlobals.ini",
            @"C:\Station\Settings\StationGlobals.ini",
            @"C:\Station\Sequence\StationGlobals.ini"
        };

        public static readonly string[] SettingsXmlCandidates = new string[]
        {
            @"C:\Station\Settings\StationSettings.xml",
            @"C:\Station\Dll\StationSettings.xml",
            @"C:\Station\DLL\StationSettings.xml"
        };

        public static string FindFirstExisting(string[] candidates)
        {
            foreach (var c in candidates)
            {
                try { if (File.Exists(c)) return c; } catch { }
            }
            return "";
        }

        private static string Val(XElement el)
        {
            if (el == null) return null;
            var v = el.Elements().FirstOrDefault(x => x.Name.LocalName == "value");
            string t = v != null ? (v.Value ?? "") : (el.Value ?? "");
            t = t.Trim();
            return t.Length == 0 ? null : t;
        }

        private static int? IntVal(XElement el)
        {
            string s = Val(el);
            if (s == null) return null;
            int v;
            if (int.TryParse(s, out v)) return v;
            double d;
            if (double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) return (int)Math.Round(d);
            return null;
        }

        private static bool? BoolVal(XElement el)
        {
            string s = Val(el);
            if (s == null) return null;
            if (s.Equals("true", StringComparison.OrdinalIgnoreCase) || s == "1") return true;
            if (s.Equals("false", StringComparison.OrdinalIgnoreCase) || s == "0") return false;
            return null;
        }

        private static XElement FirstLocal(XDocument doc, string localName)
        {
            return doc.Descendants().FirstOrDefault(e => e.Name.LocalName == localName);
        }

        /// <summary>读 StationGlobals.ini（TestStand PropertyObjectFile XML）。</summary>
        public static ImportedSettings ReadStationGlobals(string path)
        {
            var r = new ImportedSettings();
            r.SourceFile = path;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                r.Notes.Add("文件不存在：" + path);
                return r;
            }
            try
            {
                var doc = XDocument.Load(path);
                int? port = IntVal(FirstLocal(doc, "iVROComPort"));
                int? baud = IntVal(FirstLocal(doc, "iVROBaudRate"));
                bool? has = BoolVal(FirstLocal(doc, "HasVelmexEncoder"));
                if (port.HasValue && port.Value > 0) r.VroPort = "COM" + port.Value;
                r.VroBaud = baud;
                r.HasVelmexEncoder = has;
                if (!port.HasValue) r.Notes.Add("未找到 iVROComPort");
                if (!baud.HasValue) r.Notes.Add("未找到 iVROBaudRate");
            }
            catch (Exception ex)
            {
                r.Notes.Add("解析失败：" + ex.Message);
            }
            return r;
        }

        /// <summary>读 StationSettings.xml（TestSettings XML）：VXM 串口 + Motor1 参数 + VROSetup。</summary>
        public static ImportedSettings ReadSettingsXml(string path)
        {
            var r = new ImportedSettings();
            r.SourceFile = path;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                r.Notes.Add("文件不存在：" + path);
                return r;
            }
            try
            {
                var doc = XDocument.Load(path);
                var vmx = FirstLocal(doc, "VMXSetup");
                if (vmx == null)
                {
                    r.Notes.Add("未找到 VMXSetup 节点");
                }
                else
                {
                    r.VmxPort = Val(vmx.Elements().FirstOrDefault(e => e.Name.LocalName == "ComPort")) ?? "";
                    r.Unit = Val(vmx.Elements().FirstOrDefault(e => e.Name.LocalName == "Unit")) ?? "";
                    var motors = vmx.Descendants().Where(e => e.Name.LocalName == "Motor").ToList();
                    XElement motor = motors.FirstOrDefault(m =>
                    {
                        string id = Val(m.Elements().FirstOrDefault(e => e.Name.LocalName == "MotorId"));
                        string rot = Val(m.Elements().FirstOrDefault(e => e.Name.LocalName == "IsRotaryTable"));
                        return (rot != null && rot.Equals("true", StringComparison.OrdinalIgnoreCase)) || id == "1";
                    });
                    if (motor != null)
                    {
                        r.MotorDescription = Val(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "MotorDescription")) ?? "";
                        r.MotorType = IntVal(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "MotorType"));
                        r.Acceleration = IntVal(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "Acceleration"));
                        r.Speed = IntVal(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "MotorSpeed"));
                        r.HomeSpeed = IntVal(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "HomeSpeed"));
                        r.LimitSwitch = IntVal(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "LimitSwitch"));
                        // Positions/MotorState: Home 与 IncrementalForHome
                        foreach (var ms in motor.Descendants().Where(e => e.Name.LocalName == "MotorState"))
                        {
                            string nm = Val(ms.Elements().FirstOrDefault(e => e.Name.LocalName == "Name"));
                            int? v = IntVal(ms.Elements().FirstOrDefault(e => e.Name.LocalName == "Value"));
                            if (nm == "Home" && v.HasValue) r.HomeSteps = v;
                            if (nm == "IncrementalForHome" && v.HasValue) r.IncrementalForHome = v;
                        }
                        // 兼容顶层 HomePosition / IncrementalPosition
                        if (!r.HomeSteps.HasValue) r.HomeSteps = IntVal(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "HomePosition"));
                        if (!r.IncrementalForHome.HasValue) r.IncrementalForHome = IntVal(motor.Elements().FirstOrDefault(e => e.Name.LocalName == "IncrementalPosition"));
                        if (string.IsNullOrEmpty(r.Unit)) r.Notes.Add("注意：Unit 未读到，原站按 Steps 处理");
                        else if (!r.Unit.Equals("Steps", StringComparison.OrdinalIgnoreCase))
                            r.Notes.Add("注意：Unit=" + r.Unit + "（原站程序按 Steps 使用这些数值）");
                    }
                    else
                    {
                        r.Notes.Add("未找到 Motor1 / IsRotaryTable=true 的电机");
                    }
                }
                var vro = FirstLocal(doc, "VROSetup");
                if (vro != null)
                {
                    r.UseVro = BoolVal(vro.Elements().FirstOrDefault(e => e.Name.LocalName == "UseVRO"));
                    string vp = Val(vro.Elements().FirstOrDefault(e => e.Name.LocalName == "ComPort"));
                    if (!string.IsNullOrEmpty(vp) && string.IsNullOrEmpty(r.VroPort)) r.VroPort = vp;
                }
            }
            catch (Exception ex)
            {
                r.Notes.Add("解析失败：" + ex.Message);
            }
            return r;
        }
    }
}
