using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace VelmexTableTester
{
    /// <summary>无硬件自检：假串口模拟 VXM / VRO 协议，验证换算、指令序列、报告、配置读写、站配置读取。</summary>
    public static class SelfTest
    {
        private class FakeVxmLink : ISerialLink
        {
            public bool IsOpenFlag = false;
            public readonly List<string> Sent = new List<string>();
            private readonly Queue<char> _rx = new Queue<char>();
            private readonly List<Action> _ops = new List<Action>();
            public int Steps = 0;

            public bool IsOpen { get { return IsOpenFlag; } }
            public string PortName { get { return "FAKE_VXM"; } }
            public void Open() { IsOpenFlag = true; }
            public void Close() { IsOpenFlag = false; }
            public void DiscardIn() { _rx.Clear(); }
            public int ReadChar(int timeoutMs) { return _rx.Count > 0 ? (int)_rx.Dequeue() : -1; }
            public void Dispose() { Close(); }

            public void Write(string text)
            {
                Sent.Add(text);
                string cmd = (text ?? "").Trim();
                if (cmd.Length == 0) return;
                if (cmd == "V") { _rx.Enqueue('R'); return; }
                if (cmd == "X")
                {
                    string s = Steps.ToString().PadLeft(8);
                    foreach (var ch in s) _rx.Enqueue(ch);
                    return;
                }
                if (cmd == "C") return; // "C "
                if (cmd.StartsWith("setM") || cmd.StartsWith("setL") || cmd.StartsWith("S1M") || cmd.StartsWith("A1M")) return;
                if (cmd == "R")
                {
                    foreach (var op in _ops) op();
                    _ops.Clear();
                    _rx.Enqueue('^');
                    return;
                }
                string t = cmd.TrimEnd(',');
                if (t.StartsWith("IA1M"))
                {
                    string num = t.Substring(4);
                    if (num == "-0") { _ops.Add(delegate { Steps = 0; }); }
                    else
                    {
                        int v;
                        if (int.TryParse(num, out v)) _ops.Add(delegate { Steps = v; });
                    }
                    return;
                }
                if (t.StartsWith("I1M"))
                {
                    string num = t.Substring(3);
                    if (num == "-0") { _ops.Add(delegate { Steps = 0; }); }
                    else
                    {
                        int v;
                        if (int.TryParse(num, out v)) _ops.Add(delegate { Steps += v; });
                    }
                    return;
                }
            }
        }

        private class FakeVroLink : ISerialLink
        {
            public bool IsOpenFlag = false;
            private readonly Queue<char> _rx = new Queue<char>();
            public readonly List<string> Sent = new List<string>();
            public string ValueToReturn = "6200\r";
            public bool IsOpen { get { return IsOpenFlag; } }
            public string PortName { get { return "FAKE_VRO"; } }
            public void Open() { IsOpenFlag = true; }
            public void Close() { IsOpenFlag = false; }
            public void DiscardIn() { _rx.Clear(); }
            public int ReadChar(int timeoutMs) { return _rx.Count > 0 ? (int)_rx.Dequeue() : -1; }
            public void Dispose() { Close(); }
            public void Write(string text)
            {
                Sent.Add(text);
                if (text == "1") { foreach (var ch in ValueToReturn) _rx.Enqueue(ch); }
            }
        }

        public static int Run(string outFile)
        {
            var lines = new List<string>();
            int fail = 0;
            Action<string, bool, string> check = delegate(string name, bool ok, string detail)
            {
                lines.Add((ok ? "PASS " : "FAIL ") + name + (string.IsNullOrEmpty(detail) ? "" : "  [" + detail + "]"));
                if (!ok) fail++;
            };
            try
            {
                // 1) 角度换算
                var cfg = new AppConfig();
                check("DegToSteps(-65)==2600", cfg.DegToSteps(-65) == 2600, cfg.DegToSteps(-65).ToString());
                check("DegToSteps(90)==-3600", cfg.DegToSteps(90) == -3600, cfg.DegToSteps(90).ToString());
                check("StepsToDeg(2600)==-65", Math.Abs(cfg.StepsToDeg(2600) + 65) < 1e-9, cfg.StepsToDeg(2600).ToString());
                check("步距 0.025°/步", Math.Abs(1.0 / cfg.StepsPerDeg - 0.025) < 1e-9, "");

                var spc = AppConfig.StationPreset();
                check("StationPreset 原站设置（COM1/COM13/VRO开/3309/4/40/6000/800）",
                    spc.PortName == "COM1" && spc.VroPort == "COM13" && spc.VroEnabled && spc.HomeSteps == 3309 && spc.MotorType == 4
                    && spc.Acceleration == 40 && spc.Speed == 6000 && spc.HomeSpeed == 800 && spc.IncrementalForHome == 1200 && spc.VroTolDeg == 2.0, "");

                // 2) 假 VXM 协议
                var fake = new FakeVxmLink();
                var vxm = new VxmController();
                bool opened = vxm.Open(fake, cfg);
                check("VXM Open 握手 (Q/F/K,C/V → R)", opened && vxm.ControllerStatus == "R", "status=" + vxm.ControllerStatus + " err=" + vxm.LastError);
                long ms; int steps;
                bool moved = vxm.MoveAbs(-65, 3000, out ms, out steps);
                check("MoveAbs(-65): ok && steps=2600 && 位置=2600", moved && steps == 2600 && fake.Steps == 2600 && ms >= 0, "ok=" + moved + " steps=" + steps + " fake=" + fake.Steps + " ms=" + ms);
                check("MoveAbs 指令含 C 空格 / IA1M2600, / R", fake.Sent.Contains("C ") && fake.Sent.Contains("IA1M2600,") && fake.Sent.Contains("R"), "");
                int backSteps; string raw;
                bool rd = vxm.ReadPositionSteps(out backSteps, out raw);
                check("ReadPositionSteps 读回 2600", rd && backSteps == 2600, "ok=" + rd + " back=" + backSteps + " raw=" + raw);
                bool rel = vxm.MoveRel(5, 3000, out ms, out steps);
                check("MoveRel(+5°)= -200 步 → 2400", rel && steps == -200 && fake.Steps == 2400, "rel=" + rel + " steps=" + steps + " fake=" + fake.Steps);
                bool home = vxm.Home(3000, out ms);
                bool hasHome = fake.Sent.Contains("setM1M4,") && fake.Sent.Contains("setL1M-2,") && fake.Sent.Contains("A1M40,")
                    && fake.Sent.Contains("S1M800,") && fake.Sent.Contains("I1M-0,") && fake.Sent.Contains("I1M1200,")
                    && fake.Sent.Contains("I1M3309,") && fake.Sent.Contains("IA1M-0,") && fake.Sent.Contains("IA1M0,");
                check("Home 序列完整且结束位置=0", home && hasHome && fake.Steps == 0, "home=" + home + " has=" + hasHome + " steps=" + fake.Steps);
                bool sp = vxm.SetSpeed(3000, 2000, out ms);
                check("SetSpeed → S1M3000,", sp && fake.Sent.Contains("S1M3000,"), "");
                bool sa = vxm.SetSpeedAccel(6000, 40, 2000, out ms);
                check("SetSpeedAccel → S1M6000, + A1M40,", sa && fake.Sent.Contains("S1M6000,") && fake.Sent.Contains("A1M40,"), "");
                check("默认 RestoreAfterHome=true", cfg.RestoreAfterHome == true, "");

                // 3) 假 VRO
                var fvro = new FakeVroLink();
                var vro = new VroReader(40.0);
                bool vopen = vro.Open(fvro);
                int counts;
                bool vrd = vro.ReadCounts(out counts);
                check("VRO Open(@) + ReadCounts=6200 → 155°", vopen && fvro.Sent.Contains("@") && vrd && counts == 6200 && Math.Abs(vro.CountsToDeg(counts) - 155.0) < 1e-9, "open=" + vopen + " rd=" + vrd + " counts=" + counts);
                bool vz = vro.Zero();
                check("VRO Zero(<)", vz && fvro.Sent.Contains("<"), "");

                // 4) 统计与结论
                var pts = new List<MoveResult>();
                pts.Add(new MoveResult { Completed = true, ElapsedMs = 100, TargetDeg = -65, BackDeg = -65, BackErrDeg = 0, HasVro = true, VroErrDeg = 0.3 });
                pts.Add(new MoveResult { Completed = true, ElapsedMs = 200, TargetDeg = 90, BackDeg = 90, BackErrDeg = 0, HasVro = true, VroErrDeg = -1.2 });
                var st = RunStats.Compute(pts, true, 2.0);
                check("RunStats 全通过 (VRO ±2)", st.Pass && st.Total == 2 && st.Completed == 2 && st.VroOutOfTol == 0, st.VerdictText + " " + st.VerdictDetail);
                pts[1].VroErrDeg = -2.5; pts[1].OutOfTol = true;
                var st2 = RunStats.Compute(pts, true, 2.0);
                check("RunStats 超差判不通过", !st2.Pass && st2.VroOutOfTol == 1, st2.VerdictText);
                pts.Clear();
                pts.Add(new MoveResult { Completed = false, Timeout = true, ElapsedMs = 30000, TargetDeg = 0 });
                var st3 = RunStats.Compute(pts, false, 2.0);
                check("RunStats 超时判不通过", !st3.Pass && st3.Timeouts == 1, st3.VerdictText);

                // 5) 报告
                string dir = Path.Combine(Path.GetTempPath(), "velmex_selftest_runs_" + Guid.NewGuid().ToString("N").Substring(0, 6));
                string hp, cp;
                ReportWriter.Write(dir, "20261222_120000", cfg, "0,-65,90,0", 1, 300, true, 2.0, pts, st2, out hp, out cp);
                bool files = File.Exists(hp) && File.Exists(cp);
                string html = files ? File.ReadAllText(hp) : "";
                string csv = files ? File.ReadAllText(cp) : "";
                check("报告生成 html+csv", files && html.Contains("结论") && html.Contains("不通过") && csv.Contains("Round,Index,TargetDeg"), "html=" + hp);
                try { Directory.Delete(dir, true); } catch { }

                // 6) 配置读写
                string cpath = Path.Combine(Path.GetTempPath(), "velmex_selftest_cfg_" + Guid.NewGuid().ToString("N").Substring(0, 6) + ".json");
                var c1 = new AppConfig(); c1.PortName = "COM9"; c1.HomeSteps = 3350; c1.VroPort = "COM13"; c1.SaveTo(cpath);
                var c2 = AppConfig.LoadFrom(cpath);
                check("config.json 往返", c2.PortName == "COM9" && c2.HomeSteps == 3350 && c2.VroPort == "COM13" && c2.StepsPerDeg == 40.0, cpath);
                try { File.Delete(cpath); } catch { }

                // 7) TestStand 站配置读取
                string sgp = Path.Combine(Path.GetTempPath(), "velmex_selftest_sg_" + Guid.NewGuid().ToString("N").Substring(0, 6) + ".ini");
                File.WriteAllText(sgp, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><teststandfileheader type='Globals'><Data><value><ForSale><iVROComPort classname='Num'><value>13</value></iVROComPort><iVROBaudRate classname='Num'><value>9600</value></iVROBaudRate><HasVelmexEncoder classname='Bool'><value>true</value></HasVelmexEncoder></ForSale></value></Data></teststandfileheader>");
                var sg = TestStandConfigReader.ReadStationGlobals(sgp);
                check("StationGlobals.ini → VRO COM13/9600/HasVelmexEncoder=true", sg.VroPort == "COM13" && sg.VroBaud == 9600 && sg.HasVelmexEncoder == true, sg.Describe().Replace("\r\n", " | "));
                string xmlp = Path.Combine(Path.GetTempPath(), "velmex_selftest_xml_" + Guid.NewGuid().ToString("N").Substring(0, 6) + ".xml");
                File.WriteAllText(xmlp, "<?xml version=\"1.0\"?><TestSettings><CoffinSettings><VMXSetup><UseVelmex>true</UseVelmex><ComPort>COM1</ComPort><Unit>Steps</Unit><Motors><Motor><MotorId>1</MotorId><IsRotaryTable>true</IsRotaryTable><IsUsed>true</IsUsed><MotorType>4</MotorType><MotorDescription>B4836TS-ZRS-RE</MotorDescription><Acceleration>40</Acceleration><HomeSpeed>800</HomeSpeed><MotorSpeed>6000</MotorSpeed><Positions><MotorState><Name>Home</Name><Value>3309</Value></MotorState><MotorState><Name>IncrementalForHome</Name><Value>1200</Value></MotorState></Positions></Motor></Motors></VMXSetup><VROSetup><UseVRO>false</UseVRO><ComPort>COM3</ComPort></VROSetup></CoffinSettings></TestSettings>");
                var xs = TestStandConfigReader.ReadSettingsXml(xmlp);
                check("StationSettings.xml → COM1/Motor4/40/800/6000/3309/1200/COM3",
                    xs.VmxPort == "COM1" && xs.Unit == "Steps" && xs.MotorType == 4 && xs.Acceleration == 40 && xs.HomeSpeed == 800
                    && xs.Speed == 6000 && xs.HomeSteps == 3309 && xs.IncrementalForHome == 1200 && xs.VroPort == "COM3" && xs.UseVro == false,
                    xs.Describe().Replace("\r\n", " | "));
                try { File.Delete(sgp); File.Delete(xmlp); } catch { }

                // 8) 日志
                string logDir = Path.Combine(Path.GetTempPath(), "velmex_selftest_logs_" + Guid.NewGuid().ToString("N").Substring(0, 6));
                string oldLogDir = Log.DirOverride;
                Log.DirOverride = logDir;
                Log.Info("TEST", "selftest 日志写入 ABC 123");
                Log.Warn("TEST", "selftest warn 行");
                Log.Error("TEST", "selftest error 行", new InvalidOperationException("示例异常"));
                string curLog = Log.CurrentFile;
                bool logExists = File.Exists(curLog);
                bool truncFlag;
                string logText = Log.ReadTail(curLog, 100000, out truncFlag);
                check("日志写入 logs 文件（级别/类别/中文/异常）",
                    logExists && logText.Contains("[INFO ] [TEST]") && logText.Contains("selftest 日志写入 ABC 123")
                    && logText.Contains("[WARN ] [TEST]") && logText.Contains("[ERROR] [TEST]") && logText.Contains("示例异常"),
                    "file=" + curLog);
                string[] logFiles = Log.ListFiles();
                check("日志列表包含当前文件", logFiles.Length >= 1 && logFiles[0] == curLog, "count=" + logFiles.Length);
                check("日志 ReadTail 可读", logText.Contains("selftest 日志写入 ABC 123") && !truncFlag, "len=" + logText.Length);
                var flog = new FakeVxmLink();
                var vxmLogTest = new VxmController();
                vxmLogTest.Log = delegate(string m) { Log.Info("VXM", m); };
                vxmLogTest.Open(flog, cfg);
                long lms; int lsteps;
                vxmLogTest.MoveAbs(-65, 3000, out lms, out lsteps);
                string logText2 = Log.ReadTail(curLog, 100000, out truncFlag);
                check("日志记录 VXM 串口收发（→/←）",
                    logText2.Contains("[VXM ]") && logText2.Contains("→ IA1M2600,") && logText2.Contains("← ^") && logText2.Contains("打开串口 FAKE_VXM"),
                    "len=" + logText2.Length);
                Log.Shutdown();
                Log.DirOverride = oldLogDir;
                try { Directory.Delete(logDir, true); } catch { }

                // 9) 可选：用真实现场文件复核（环境变量 VELMEX_SG_FILE / VELMEX_XML_FILE）
                string realSg = Environment.GetEnvironmentVariable("VELMEX_SG_FILE");
                if (!string.IsNullOrEmpty(realSg) && File.Exists(realSg))
                {
                    var rsg = TestStandConfigReader.ReadStationGlobals(realSg);
                    lines.Add("INFO 真实 StationGlobals.ini: " + rsg.Describe().Replace("\r\n", " | "));
                }
                string realXml = Environment.GetEnvironmentVariable("VELMEX_XML_FILE");
                if (!string.IsNullOrEmpty(realXml) && File.Exists(realXml))
                {
                    var rxs = TestStandConfigReader.ReadSettingsXml(realXml);
                    lines.Add("INFO 真实 StationSettings.xml: " + rxs.Describe().Replace("\r\n", " | "));
                }
            }
            catch (Exception ex)
            {
                lines.Add("FAIL EXCEPTION " + ex);
                fail++;
            }
            lines.Insert(0, fail == 0 ? "SELFTEST ALL PASS (" + (lines.Count - 1) + " checks)" : "SELFTEST FAILED (" + fail + " failed)");
            File.WriteAllLines(outFile, lines.ToArray(), new UTF8Encoding(true));
            return fail == 0 ? 0 : 1;
        }
    }
}
