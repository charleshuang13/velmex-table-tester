using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace VelmexTableTester
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Log.Init();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object s, System.Threading.ThreadExceptionEventArgs e)
            {
                Log.Error("SYS", "未处理的界面异常", e.Exception);
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
            {
                Log.Error("SYS", "未处理的异常（程序即将退出）", e.ExceptionObject as Exception);
                Log.Shutdown();
            };
            int code = 0;
            try
            {
                if (args.Length >= 1 && args[0] == "--self-test")
                {
                    string outFile = args.Length >= 2 ? args[1] : Path.Combine(Path.GetTempPath(), "velmex_selftest.txt");
                    code = SelfTest.Run(outFile);
                    return code;
                }
                if (args.Length >= 2 && args[0] == "--smoke")
                {
                    code = RunSmoke(args[1]);
                    return code;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
                return 0;
            }
            catch (Exception ex)
            {
                Log.Error("SYS", "程序异常退出", ex);
                throw;
            }
            finally
            {
                Log.Shutdown();
            }
        }

        private static int RunSmoke(string dir)
        {
            Directory.CreateDirectory(dir);
            var report = new List<string>();
            int code = 0;
            try
            {
                using (var f = new MainForm())
                {
                    f.Show();
                    Application.DoEvents();
                    var size = f.Size;
                    for (int i = 0; i < f.TabCount; i++)
                    {
                        f.SelectTabIndex(i);
                        Application.DoEvents();
                        using (var bmp = new Bitmap(size.Width, size.Height))
                        {
                            f.DrawToBitmap(bmp, new Rectangle(0, 0, size.Width, size.Height));
                            bmp.Save(Path.Combine(dir, "tab" + (i + 1) + ".png"), ImageFormat.Png);
                        }
                    }
                    // 稳定性页放演示数据再截一张
                    f.SelectTabIndex(2);
                    f.PopulateDemoForShot();
                    Application.DoEvents();
                    using (var bmp = new Bitmap(size.Width, size.Height))
                    {
                        f.DrawToBitmap(bmp, new Rectangle(0, 0, size.Width, size.Height));
                        bmp.Save(Path.Combine(dir, "tab3_demo.png"), ImageFormat.Png);
                    }
                    string sgFile = Environment.GetEnvironmentVariable("VELMEX_SG_FILE");
                    string xmlFile = Environment.GetEnvironmentVariable("VELMEX_XML_FILE");
                    if (!string.IsNullOrEmpty(sgFile) && !string.IsNullOrEmpty(xmlFile))
                    {
                        f.SmokeImport(sgFile, xmlFile);
                        f.SelectTabIndex(0);
                        Application.DoEvents();
                        using (var bmp = new Bitmap(size.Width, size.Height))
                        {
                            f.DrawToBitmap(bmp, new Rectangle(0, 0, size.Width, size.Height));
                            bmp.Save(Path.Combine(dir, "tab1_import.png"), ImageFormat.Png);
                        }
                        f.SelectTabIndex(4);
                        Application.DoEvents();
                        using (var bmp = new Bitmap(size.Width, size.Height))
                        {
                            f.DrawToBitmap(bmp, new Rectangle(0, 0, size.Width, size.Height));
                            bmp.Save(Path.Combine(dir, "tab5_import.png"), ImageFormat.Png);
                        }
                        report.Add("IMPORT STATE: " + f.SmokeStateSummary());
                        f.SmokeStationPreset();
                        report.Add("STATION PRESET: " + f.SmokeStateSummary());
                    }
                    var issues = f.GeometryCheck();
                    report.Add("FORM SIZE: " + size.Width + "x" + size.Height);
                    if (issues.Count == 0) report.Add("GEOMETRY OK");
                    else { report.Add("GEOMETRY ISSUES: " + issues.Count); report.AddRange(issues); code = 2; }
                    f.Close();
                }
            }
            catch (Exception ex)
            {
                report.Add("SMOKE ERROR: " + ex);
                code = 3;
            }
            File.WriteAllLines(Path.Combine(dir, "geometry_report.txt"), report.ToArray(), new UTF8Encoding(true));
            return code;
        }
    }
}
