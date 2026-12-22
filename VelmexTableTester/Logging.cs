using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace VelmexTableTester
{
    /// <summary>
    /// 全局日志：写程序目录 logs\velmex_yyyyMMdd.log（按天一个文件，UTC+本地时间），
    /// 同时通过 UiMirror 镜像到主窗体「通信日志」框。
    /// 格式：yyyy-MM-dd HH:mm:ss.fff [级别] [类别] 内容
    /// 任何写盘异常都不抛出，不影响主流程。
    /// </summary>
    public static class Log
    {
        private static readonly object _lock = new object();
        private static StreamWriter _writer;
        private static DateTime _writerDay = DateTime.MinValue;
        private static string _writerPath = "";

        /// <summary>测试用：改日志目录（null 表示默认 程序目录\logs）。</summary>
        public static string DirOverride;

        /// <summary>界面镜像回调：传入已格式化的显示行（HH:mm:ss.fff 内容）。可为 null。</summary>
        public static Action<string> UiMirror;

        /// <summary>日志保留天数。</summary>
        public static int KeepDays = 30;

        public static string Dir
        {
            get
            {
                string d = string.IsNullOrEmpty(DirOverride)
                    ? Path.Combine(AppContext.BaseDirectory, "logs")
                    : DirOverride;
                return d;
            }
        }

        public static string CurrentFile
        {
            get { return Path.Combine(Dir, "velmex_" + DateTime.Now.ToString("yyyyMMdd") + ".log"); }
        }

        public static string EnsureDir()
        {
            try
            {
                string d = Dir;
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
                return d;
            }
            catch { return Dir; }
        }

        /// <summary>启动时调用：写会话头，清理过期日志。</summary>
        public static void Init()
        {
            try
            {
                EnsureDir();
                CleanupOld();
                string ver = "?";
                try { ver = typeof(Log).Assembly.GetName().Version.ToString(); } catch { }
                Info("SYS", "================ 程序启动 ================");
                Info("SYS", "版本 " + ver + " | 用户 " + Environment.UserName + " | 主机 " + Environment.MachineName
                    + " | 系统 " + Environment.OSVersion.VersionString + " | 运行时 " + Environment.Version);
                Info("SYS", "程序目录 " + AppContext.BaseDirectory);
                Info("SYS", "日志文件 " + CurrentFile);
            }
            catch { }
        }

        public static void Shutdown()
        {
            try { Info("SYS", "================ 程序退出 ================"); } catch { }
            lock (_lock)
            {
                try { if (_writer != null) { _writer.Flush(); _writer.Dispose(); } } catch { }
                _writer = null;
                _writerDay = DateTime.MinValue;
                _writerPath = "";
            }
        }

        public static void Info(string cat, string msg) { Write("INFO", cat, msg); }
        public static void Warn(string cat, string msg) { Write("WARN", cat, msg); }

        public static void Error(string cat, string msg, Exception ex = null)
        {
            if (ex != null) msg = (msg ?? "") + "：" + ex.GetType().Name + ": " + ex.Message;
            Write("ERROR", cat, msg);
            if (ex != null && !string.IsNullOrEmpty(ex.StackTrace))
                Write("ERROR", cat, "  " + ex.StackTrace.Replace("\r\n", " | ").Replace("\n", " | "));
        }

        public static void Write(string level, string cat, string msg)
        {
            DateTime now = DateTime.Now;
            string clean = (msg ?? "").Replace("\r\n", " | ").Replace("\n", " | ").Replace("\r", " ");
            if (cat == null || cat.Length == 0) cat = "APP";
            string fileLine = now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " [" + (level ?? "INFO").PadRight(5) + "] [" + cat.PadRight(4) + "] " + clean;
            string uiLine = now.ToString("HH:mm:ss.fff") + "  [" + cat + "] " + clean;
            lock (_lock)
            {
                try
                {
                    OpenWriterLocked(now);
                    if (_writer != null) _writer.WriteLine(fileLine);
                }
                catch { }
            }
            var m = UiMirror;
            if (m != null)
            {
                try { m(uiLine); } catch { }
            }
        }

        private static void OpenWriterLocked(DateTime now)
        {
            if (now.Date != _writerDay || _writer == null || _writerPath != CurrentFile)
            {
                try { if (_writer != null) _writer.Dispose(); } catch { }
                _writer = null;
                string d = EnsureDir();
                string path = Path.Combine(d, "velmex_" + now.ToString("yyyyMMdd") + ".log");
                var fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                var sw = new StreamWriter(fs, new UTF8Encoding(false));
                sw.AutoFlush = true;
                _writer = sw;
                _writerDay = now.Date;
                _writerPath = path;
            }
        }

        /// <summary>删除超过 KeepDays 天的旧日志（当前正在写的文件不删）。</summary>
        public static void CleanupOld()
        {
            try
            {
                string d = Dir;
                if (!Directory.Exists(d)) return;
                string cur = Path.GetFileName(CurrentFile);
                DateTime cutoff = DateTime.Now.AddDays(-Math.Max(1, KeepDays));
                foreach (var f in Directory.GetFiles(d, "velmex_*.log"))
                {
                    try
                    {
                        if (string.Equals(Path.GetFileName(f), cur, StringComparison.OrdinalIgnoreCase)) continue;
                        if (File.GetLastWriteTime(f) < cutoff) File.Delete(f);
                    }
                    catch { }
                }
            }
            catch { }
        }

        /// <summary>日志文件列表，最新的在前。</summary>
        public static string[] ListFiles()
        {
            try
            {
                string d = Dir;
                if (!Directory.Exists(d)) return new string[0];
                return Directory.GetFiles(d, "velmex_*.log").OrderByDescending(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase).ToArray();
            }
            catch { return new string[0]; }
        }

        /// <summary>读取日志文件的最后 maxChars 个字符（文件被写入时也能读）。truncated 表示前面被截掉。</summary>
        public static string ReadTail(string path, int maxChars, out bool truncated)
        {
            truncated = false;
            try
            {
                if (!File.Exists(path)) return "";
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    long len = fs.Length;
                    long start = 0;
                    if (len > maxChars * 2)
                    {
                        // 按 UTF-8 最坏 4 字节/字符估算，多留余量
                        start = Math.Max(0, len - (long)maxChars * 4);
                        truncated = true;
                    }
                    fs.Seek(start, SeekOrigin.Begin);
                    byte[] buf = new byte[len - start];
                    int read = 0;
                    while (read < buf.Length)
                    {
                        int n = fs.Read(buf, read, buf.Length - read);
                        if (n <= 0) break;
                        read += n;
                    }
                    string text = Encoding.UTF8.GetString(buf, 0, read);
                    if (start > 0)
                    {
                        int nl = text.IndexOf('\n');
                        if (nl >= 0 && nl + 1 < text.Length) text = text.Substring(nl + 1);
                    }
                    if (text.Length > maxChars)
                    {
                        text = text.Substring(text.Length - maxChars);
                        truncated = true;
                        int nl2 = text.IndexOf('\n');
                        if (nl2 >= 0 && nl2 + 1 < text.Length) text = text.Substring(nl2 + 1);
                    }
                    return text;
                }
            }
            catch { return ""; }
        }
    }
}
