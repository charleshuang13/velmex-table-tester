using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;

namespace VelmexTableTester
{
    /// <summary>
    /// Velmex VRO 角度数显表（可选）：独立串口 9600 8N1；'@' 初始化、'&lt;' 清零、
    /// '1' 读原始计数（到 CR 结束），40 计数/度。复刻原站 Source\Velmex_VRO\VRO.c。
    /// </summary>
    public sealed class VroReader : IDisposable
    {
        private ISerialLink _link;
        private readonly double _countsPerDeg;
        public Action<string> Log;
        public string LastError { get; private set; } = "";
        public bool IsOpen { get { return _link != null && _link.IsOpen; } }
        public double CountsPerDeg { get { return _countsPerDeg; } }

        public VroReader(double countsPerDeg)
        {
            _countsPerDeg = countsPerDeg > 0 ? countsPerDeg : 40.0;
        }

        private void Emit(string s)
        {
            var h = Log;
            if (h != null) h(s);
        }

        public bool Open(string port, int baud)
        {
            return Open(new SerialPortLink(port, baud));
        }

        public bool Open(ISerialLink link)
        {
            _link = link;
            LastError = "";
            try
            {
                link.Open();
                link.DiscardIn();
                link.Write("@");
                Emit("VRO: 打开 " + link.PortName + "，发 @ 初始化");
                Thread.Sleep(100);
                link.DiscardIn();
                return true;
            }
            catch (Exception ex)
            {
                LastError = "打开 VRO 串口失败：" + ex.Message;
                Emit(LastError);
                return false;
            }
        }

        /// <summary>清零（'&lt;'）。</summary>
        public bool Zero()
        {
            if (_link == null || !_link.IsOpen) { LastError = "VRO 串口未打开"; return false; }
            try
            {
                _link.Write("<");
                Emit("VRO: 发 < 清零");
                Thread.Sleep(120);
                _link.DiscardIn();
                return true;
            }
            catch (Exception ex) { LastError = ex.Message; return false; }
        }

        /// <summary>读原始计数：发 '1'，读到 CR。返回 false 表示读失败/超时。</summary>
        public bool ReadCounts(out int counts)
        {
            counts = 0;
            LastError = "";
            if (_link == null || !_link.IsOpen) { LastError = "VRO 串口未打开"; return false; }
            try
            {
                _link.DiscardIn();
                Emit("VRO → 1");
                _link.Write("1");
                var sb = new System.Text.StringBuilder();
                var sw = Stopwatch.StartNew();
                bool gotCr = false;
                while (sw.ElapsedMilliseconds < 1500)
                {
                    int c = _link.ReadChar(300);
                    if (c < 0) { if (sb.Length > 0) break; continue; }
                    char ch = (char)c;
                    if (ch == '\r' || ch == '\n') { gotCr = true; break; }
                    sb.Append(ch);
                    if (sb.Length > 40) break;
                }
                string raw = sb.ToString();
                Emit("VRO ← " + raw.Replace("\r", "").Replace("\n", "") + (gotCr ? "" : "（未见 CR）"));
                var ms = Regex.Matches(raw, @"-?\d+");
                if (ms.Count == 0)
                {
                    LastError = "VRO 读数无法解析：" + raw;
                    return false;
                }
                string num = ms[ms.Count - 1].Value;
                int v;
                if (!int.TryParse(num, out v))
                {
                    LastError = "VRO 读数无法解析：" + raw;
                    return false;
                }
                counts = v;
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return false;
            }
        }

        public double CountsToDeg(int counts)
        {
            return counts / _countsPerDeg;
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
    }
}
