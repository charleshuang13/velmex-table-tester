using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace VelmexTableTester
{
    /// <summary>生成 runs\run_yyyyMMdd_HHmmss.csv 和 .html。</summary>
    public static class ReportWriter
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static string RunsDir
        {
            get
            {
                string d = Path.Combine(AppContext.BaseDirectory, "runs");
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
                return d;
            }
        }

        public static string CsvPathFor(string htmlPath)
        {
            return Path.ChangeExtension(htmlPath, ".csv");
        }

        public static void Write(string dir, string stamp, AppConfig cfg, string anglesText, int rounds, int dwellMs,
            bool useVro, double vroTolDeg, List<MoveResult> pts, RunStats st, out string htmlPath, out string csvPath)
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string baseName = "run_" + stamp;
            htmlPath = Path.Combine(dir, baseName + ".html");
            csvPath = Path.Combine(dir, baseName + ".csv");
            File.WriteAllText(csvPath, BuildCsv(pts), new UTF8Encoding(true));
            File.WriteAllText(htmlPath, BuildHtml(stamp, cfg, anglesText, rounds, dwellMs, useVro, vroTolDeg, pts, st), new UTF8Encoding(true));
        }

        private static string Esc(string s)
        {
            if (s == null) return "";
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        private static string BuildCsv(List<MoveResult> pts)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Round,Index,TargetDeg,TargetSteps,Completed,Timeout,ElapsedMs,BackSteps,BackDeg,BackErrDeg,VroCounts,VroDeg,VroErrDeg,OutOfTol,Note");
            foreach (var p in pts)
            {
                sb.AppendLine(string.Join(",",
                    p.Round.ToString(Inv),
                    p.Index.ToString(Inv),
                    p.TargetDeg.ToString("0.###", Inv),
                    p.TargetSteps.ToString(Inv),
                    p.Completed ? "1" : "0",
                    p.Timeout ? "1" : "0",
                    p.ElapsedMs.ToString(Inv),
                    p.BackSteps.ToString(Inv),
                    p.BackDeg.ToString("0.###", Inv),
                    p.BackErrDeg.ToString("0.###", Inv),
                    p.HasVro ? p.VroCounts.ToString(Inv) : "",
                    p.HasVro ? p.VroDeg.ToString("0.###", Inv) : "",
                    p.HasVro ? p.VroErrDeg.ToString("0.###", Inv) : "",
                    p.HasVro ? (p.OutOfTol ? "1" : "0") : "",
                    p.Note.Replace(",", ";")));
            }
            return sb.ToString();
        }

        private static string BuildHtml(string stamp, AppConfig cfg, string anglesText, int rounds, int dwellMs,
            bool useVro, double vroTolDeg, List<MoveResult> pts, RunStats st)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"zh-CN\"><head><meta charset=\"utf-8\"><title>Velmex 转台稳定性测试报告 " + Esc(stamp) + "</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body{font-family:'Microsoft YaHei',sans-serif;font-size:13px;color:#111;margin:24px;}");
            sb.AppendLine("h1{font-size:20px;margin:0 0 4px 0;} h2{font-size:15px;margin:22px 0 8px 0;border-left:4px solid #003366;padding-left:8px;}");
            sb.AppendLine("table{border-collapse:collapse;width:100%;} th,td{border:1px solid #bbb;padding:4px 8px;text-align:left;} th{background:#eef2f7;}");
            sb.AppendLine("table.kv td:first-child{width:220px;background:#f7f9fc;}");
            sb.AppendLine("table.detail{font-size:12px;} table.detail td,table.detail th{padding:3px 6px;}");
            sb.AppendLine(".pass{color:#0a7a2f;font-weight:bold;font-size:16px;} .fail{color:#b00020;font-weight:bold;font-size:16px;}");
            sb.AppendLine(".note{color:#555;font-size:12px;margin-top:6px;} .num{text-align:right;}");
            sb.AppendLine("@media print{body{margin:10mm;}}");
            sb.AppendLine("</style></head><body>");
            sb.AppendLine("<h1>Velmex 转台稳定性测试报告</h1>");
            sb.AppendLine("<div class='note'>生成时间：" + Esc(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")) + "　版本：1.1.0　记录：" + Esc(stamp) + "</div>");

            sb.AppendLine("<h2>结论</h2>");
            sb.AppendLine("<table class='kv'>");
            sb.AppendLine("<tr><td>结论</td><td class='" + (st.Pass ? "pass" : "fail") + "'>" + Esc(st.VerdictText) + "</td></tr>");
            sb.AppendLine("<tr><td>说明</td><td>" + Esc(st.VerdictDetail) + "</td></tr>");
            sb.AppendLine("<tr><td>总定位次数 / 成功 / 超时 / 其它失败</td><td>" + st.Total + " / " + st.Completed + " / " + st.Timeouts + " / " + st.Failed + "</td></tr>");
            sb.AppendLine("<tr><td>到位时间 平均 / 最大 (ms)</td><td>" + st.AvgMs.ToString("0", Inv) + " / " + st.MaxMs.ToString(Inv) + "</td></tr>");
            sb.AppendLine("<tr><td>回读角度最大偏差 (°)</td><td>" + st.MaxAbsBackErrDeg.ToString("0.###", Inv) + "</td></tr>");
            if (useVro)
            {
                sb.AppendLine("<tr><td>VRO 实际角度 平均|偏差| / 最大|偏差| (°)</td><td>" + st.VroAvgAbsErrDeg.ToString("0.###", Inv) + " / " + st.VroMaxAbsErrDeg.ToString("0.###", Inv) + "</td></tr>");
                sb.AppendLine("<tr><td>VRO 超差次数（允许 ±" + vroTolDeg.ToString("0.##", Inv) + "°）</td><td>" + st.VroOutOfTol + " / " + st.VroPoints + "</td></tr>");
            }
            else
            {
                sb.AppendLine("<tr><td>VRO 角度表对照</td><td>未启用（未验证实际位移；VXM 的 X 回读是控制器内部计数，开环丢步检测不到）</td></tr>");
            }
            sb.AppendLine("</table>");

            sb.AppendLine("<h2>测试方案与设备参数</h2>");
            sb.AppendLine("<table class='kv'>");
            sb.AppendLine("<tr><td>角度序列 (°)</td><td>" + Esc(anglesText) + "</td></tr>");
            sb.AppendLine("<tr><td>循环轮数 / 每点停留 (ms)</td><td>" + rounds.ToString(Inv) + " / " + dwellMs.ToString(Inv) + "</td></tr>");
            sb.AppendLine("<tr><td>串口</td><td>" + Esc(cfg.PortName) + " @ " + cfg.BaudRate + "（9600 8N1 口径）</td></tr>");
            sb.AppendLine("<tr><td>步/度 / 方向</td><td>" + cfg.StepsPerDeg.ToString("0.###", Inv) + " / " + (cfg.DirSign < 0 ? "负" : "正") + "（" + cfg.DirSign + "）</td></tr>");
            sb.AppendLine("<tr><td>Motor / MotorType</td><td>" + cfg.MotorId + " / " + cfg.MotorType + "</td></tr>");
            sb.AppendLine("<tr><td>速度 / 加速度 / 回零速度 (步/秒)</td><td>" + cfg.Speed + " / " + cfg.Acceleration + " / " + cfg.HomeSpeed + "</td></tr>");
            sb.AppendLine("<tr><td>Home 步数 / 中间步数 / 限位模式</td><td>" + cfg.HomeSteps + " / " + cfg.IncrementalForHome + " / " + cfg.LimitMode + "</td></tr>");
            sb.AppendLine("<tr><td>定位超时 / 回零超时 (s)</td><td>" + cfg.MoveTimeoutSec + " / " + cfg.HomeTimeoutSec + "</td></tr>");
            if (useVro)
                sb.AppendLine("<tr><td>VRO</td><td>" + Esc(cfg.VroPort) + " @ " + cfg.VroBaudRate + "，计数/度 " + cfg.VroCountsPerDeg.ToString("0.###", Inv) + "，允许偏差 ±" + vroTolDeg.ToString("0.##", Inv) + "°</td></tr>");
            sb.AppendLine("</table>");

            sb.AppendLine("<h2>逐点明细（" + pts.Count + " 条）</h2>");
            sb.AppendLine("<table class='detail'><thead><tr><th>轮</th><th>点</th><th>目标(°)</th><th>目标步数</th><th>完成</th><th>超时</th><th>到位(ms)</th><th>回读步数</th><th>回读(°)</th><th>回读偏差(°)</th><th>VRO计数</th><th>VRO(°)</th><th>VRO偏差(°)</th><th>超差</th><th>备注</th></tr></thead><tbody>");
            foreach (var p in pts)
            {
                sb.Append("<tr><td>" + p.Round + "</td><td>" + p.Index + "</td><td class='num'>" + p.TargetDeg.ToString("0.###", Inv) + "</td><td class='num'>" + p.TargetSteps
                    + "</td><td>" + (p.Completed ? "是" : "否") + "</td><td>" + (p.Timeout ? "是" : "否") + "</td><td class='num'>" + p.ElapsedMs
                    + "</td><td class='num'>" + p.BackSteps + "</td><td class='num'>" + p.BackDeg.ToString("0.###", Inv)
                    + "</td><td class='num'>" + p.BackErrDeg.ToString("0.###", Inv) + "</td>"
                    + (p.HasVro ? "<td class='num'>" + p.VroCounts + "</td><td class='num'>" + p.VroDeg.ToString("0.###", Inv) + "</td><td class='num'>" + p.VroErrDeg.ToString("0.###", Inv) + "</td><td>" + (p.OutOfTol ? "是" : "否") + "</td>"
                                 : "<td></td><td></td><td></td><td></td>")
                    + "<td>" + Esc(p.Note) + "</td></tr>");
            }
            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<div class='note'>判据：定位必须在超时内收到控制器完成标志 ^；接 VRO 时实际角度与目标角度偏差 ≤ ±" + vroTolDeg.ToString("0.##", Inv) + "°。回读角度是 VXM 控制器内部计数（开环）。</div>");
            sb.AppendLine("</body></html>");
            return sb.ToString();
        }
    }
}
