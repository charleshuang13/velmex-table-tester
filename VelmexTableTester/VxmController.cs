using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace VelmexTableTester
{
    /// <summary>
    /// Velmex VXM 控制器串口协议（复刻原测试站的做法）：
    /// 9600 8N1；指令以逗号结尾（部分单字母指令不带）；R 运行，控制器回 '^' 表示完成；
    /// 读位置发 X 读 8 字符；角度换算 -40 步/度。
    /// </summary>
    public sealed class VxmController : IDisposable
    {
        private ISerialLink _link;
        private AppConfig _cfg;
        private string _lastError = "";

        public Action<string> Log;
        public string LastError { get { return _lastError; } }
        public bool IsOpen { get { return _link != null && _link.IsOpen; } }
        public string ControllerStatus { get; private set; } = "";
        public ISerialLink Link { get { return _link; } }

        public bool Open(AppConfig cfg)
        {
            return Open(new SerialPortLink(cfg.PortName, cfg.BaudRate), cfg);
        }

        /// <summary>打开串口并握手：Q → F → K,C → V（读状态）。只握手，不动电机。</summary>
        public bool Open(ISerialLink link, AppConfig cfg)
        {
            _cfg = cfg;
            _link = link;
            _lastError = "";
            ControllerStatus = "";
            try
            {
                link.Open();
            }
            catch (Exception ex)
            {
                _lastError = "打开串口失败：" + ex.Message;
                Emit("打开串口失败：" + ex.Message);
                return false;
            }
            Emit("打开串口 " + link.PortName + " @ " + cfg.BaudRate + " 8N1");
            try
            {
                link.DiscardIn();
                Raw("Q");
                Thread.Sleep(30);
                Raw("F");
                Thread.Sleep(30);
                Raw("K,C");
                Thread.Sleep(30);
                link.DiscardIn();
                Raw("V");
                int c = SafeRead(700);
                if (c < 0)
                {
                    _lastError = "控制器无响应（V 指令没有返回）";
                    Emit("V → 无响应/超时");
                    return false;
                }
                ControllerStatus = ((char)c).ToString();
                Emit("V → " + ControllerStatus);
                return true;
            }
            catch (Exception ex)
            {
                _lastError = "握手失败：" + ex.Message;
                Emit("握手失败：" + ex.Message);
                return false;
            }
        }

        public void Close()
        {
            try { if (_link != null) _link.Dispose(); } catch { }
            _link = null;
        }

        public void Dispose()
        {
            Close();
        }

        public void UpdateConfig(AppConfig cfg)
        {
            _cfg = cfg;
        }

        private void Emit(string s)
        {
            var h = Log;
            if (h != null) h(s);
        }

        private void Raw(string s)
        {
            Emit("→ " + s);
            _link.Write(s);
        }

        private int SafeRead(int timeoutMs)
        {
            try { return _link.ReadChar(timeoutMs); } catch { return -1; }
        }

        /// <summary>读字符直到 '^'（完成标志）或超时。</summary>
        private bool WaitForDone(int timeoutMs)
        {
            var sw = Stopwatch.StartNew();
            var got = new System.Text.StringBuilder();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                int remain = (int)(timeoutMs - sw.ElapsedMilliseconds);
                if (remain < 1) remain = 1;
                int c = SafeRead(remain);
                if (c < 0)
                {
                    // 读超时：继续等剩余时间
                    if (sw.ElapsedMilliseconds >= timeoutMs) break;
                    continue;
                }
                char ch = (char)c;
                if (ch == '^')
                {
                    if (got.Length > 0) Emit("← " + got.ToString() + "^");
                    else Emit("← ^");
                    return true;
                }
                if (got.Length < 200) got.Append(ch);
            }
            if (got.Length > 0) Emit("← " + got.ToString() + "（未等到 ^，超时）");
            else Emit("（未等到 ^，超时 " + timeoutMs + " ms）");
            return false;
        }

        /// <summary>执行一段程序并 Run，等待 '^'。</summary>
        private bool RunProgram(List<string> cmds, int timeoutMs, out long elapsedMs)
        {
            elapsedMs = 0;
            var sw = Stopwatch.StartNew();
            if (_link == null || !_link.IsOpen)
            {
                _lastError = "串口未打开";
                return false;
            }
            try
            {
                foreach (var c in cmds) Raw(c);
                _link.DiscardIn();
                Raw("R");
                bool ok = WaitForDone(timeoutMs);
                if (!ok) _lastError = "等待完成标志 ^ 超时（" + timeoutMs + " ms）";
                elapsedMs = sw.ElapsedMilliseconds;
                return ok;
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                Emit("发送失败：" + ex.Message);
                elapsedMs = sw.ElapsedMilliseconds;
                return false;
            }
        }

        private string M { get { return _cfg.MotorId.ToString(); } }

        /// <summary>转到绝对角度（度）。C → IA{m}M{steps}, → R。</summary>
        public bool MoveAbs(double deg, int timeoutMs, out long elapsedMs, out int steps)
        {
            steps = _cfg.DegToSteps(deg);
            var cmds = new List<string>();
            cmds.Add("C ");
            cmds.Add("IA" + M + "M" + steps + ",");
            return RunProgram(cmds, timeoutMs, out elapsedMs);
        }

        /// <summary>相对转动（度）。C → I{m}M{steps}, → R。</summary>
        public bool MoveRel(double deg, int timeoutMs, out long elapsedMs, out int steps)
        {
            steps = _cfg.DegToSteps(deg);
            var cmds = new List<string>();
            cmds.Add("C ");
            cmds.Add("I" + M + "M" + steps + ",");
            return RunProgram(cmds, timeoutMs, out elapsedMs);
        }

        /// <summary>完整回零（复刻原站 InitMotor + RehomeMotor）：
        /// C → setM → setL → A → S(回零速度) → I-0 → I(中间) → I-0 → I(Home) → IA-0 → IA0 → R。</summary>
        public bool Home(int timeoutMs, out long elapsedMs)
        {
            var cmds = new List<string>();
            cmds.Add("C ");
            cmds.Add("setM" + M + "M" + _cfg.MotorType + ",");
            cmds.Add("setL" + M + "M" + _cfg.LimitMode + ",");
            cmds.Add("A" + M + "M" + _cfg.Acceleration + ",");
            cmds.Add("S" + M + "M" + _cfg.HomeSpeed + ",");
            cmds.Add("I" + M + "M-0,");
            cmds.Add("I" + M + "M" + _cfg.IncrementalForHome + ",");
            cmds.Add("I" + M + "M-0,");
            cmds.Add("I" + M + "M" + _cfg.HomeSteps + ",");
            cmds.Add("IA" + M + "M-0,");
            cmds.Add("IA" + M + "M0,");
            return RunProgram(cmds, timeoutMs, out elapsedMs);
        }

        /// <summary>设置速度（步/秒）：C → S{m}M…, → R。</summary>
        public bool SetSpeed(int speed, int timeoutMs, out long elapsedMs)
        {
            var cmds = new List<string>();
            cmds.Add("C ");
            cmds.Add("S" + M + "M" + speed + ",");
            return RunProgram(cmds, timeoutMs, out elapsedMs);
        }

        /// <summary>设置加速度（1~127）：C → A{m}M…, → R。</summary>
        public bool SetAccel(int accel, int timeoutMs, out long elapsedMs)
        {
            var cmds = new List<string>();
            cmds.Add("C ");
            cmds.Add("A" + M + "M" + accel + ",");
            return RunProgram(cmds, timeoutMs, out elapsedMs);
        }

        /// <summary>一次设好运行速度 + 加速度：C → S{m}M…, → A{m}M…, → R（回零后恢复用，原站做法）。</summary>
        public bool SetSpeedAccel(int speed, int accel, int timeoutMs, out long elapsedMs)
        {
            var cmds = new List<string>();
            cmds.Add("C ");
            cmds.Add("S" + M + "M" + speed + ",");
            cmds.Add("A" + M + "M" + accel + ",");
            return RunProgram(cmds, timeoutMs, out elapsedMs);
        }

        /// <summary>读 Motor1 当前位置（步）。发 X，收 8 个有效字符（丢弃 '^'）。</summary>
        public bool ReadPositionSteps(out int steps, out string rawText)
        {
            steps = 0;
            rawText = "";
            if (_link == null || !_link.IsOpen)
            {
                _lastError = "串口未打开";
                return false;
            }
            try
            {
                _link.DiscardIn();
                Raw("X");
                var sb = new System.Text.StringBuilder();
                var sw = Stopwatch.StartNew();
                while (sb.Length < 8 && sw.ElapsedMilliseconds < 1500)
                {
                    int remain = (int)(1500 - sw.ElapsedMilliseconds);
                    if (remain < 1) remain = 1;
                    int c = SafeRead(remain);
                    if (c < 0) break;
                    char ch = (char)c;
                    if (ch == '^') continue;
                    sb.Append(ch);
                }
                rawText = sb.ToString();
                Emit("← " + rawText);
                string t = rawText.Trim();
                int v;
                if (t.Length == 0 || !int.TryParse(t, out v))
                {
                    _lastError = "位置回读无法解析：" + rawText;
                    return false;
                }
                steps = v;
                return true;
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return false;
            }
        }

        /// <summary>立即停止（K）。</summary>
        public void StopNow()
        {
            try { Raw("K"); } catch (Exception ex) { Emit("停止失败：" + ex.Message); }
        }

        /// <summary>减速停止（D）。</summary>
        public void DecelStop()
        {
            try { Raw("D"); } catch (Exception ex) { Emit("减速停止失败：" + ex.Message); }
        }

        /// <summary>发送原始命令（调试用）。自动补逗号；<paramref name="withComma"/>。</summary>
        public string SendRaw(string text, bool withComma)
        {
            string cmd = text;
            if (withComma && !cmd.EndsWith(",")) cmd += ",";
            try
            {
                Raw(cmd);
                Thread.Sleep(80);
                var sb = new System.Text.StringBuilder();
                while (true)
                {
                    int c = SafeRead(250);
                    if (c < 0) break;
                    sb.Append((char)c);
                }
                string resp = sb.ToString();
                if (resp.Length > 0) Emit("← " + resp);
                return resp;
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                Emit("发送失败：" + ex.Message);
                return "";
            }
        }
    }
}
