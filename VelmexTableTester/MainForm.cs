using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VelmexTableTester
{
    public partial class MainForm : Form
    {
        private AppConfig _cfg = new AppConfig();
        private readonly VxmController _vxm = new VxmController();
        private VroReader _vro;
        private string _vroPort = "";
        private int _vroBaud = 0;
        private bool _connected = false;
        private bool _testing = false;
        private volatile bool _testStop = false;
        private readonly object _ptsLock = new object();
        private List<MoveResult> _lastPoints = new List<MoveResult>();
        private string _lastHtml = "";
        private string _lastCsv = "";
        private string _logViewFile = "";
        private long _logViewLen = -1;

        private class OpOutcome
        {
            public bool Ok;
            public long Ms;
            public int Steps;
            public bool HasBack;
            public int BackSteps;
            public double BackDeg;
            public double TargetDeg;
            public string Error = "";
            public string Note = "";
        }

        public MainForm()
        {
            InitializeComponent();
            // 不在这里读串口/设备；MainForm_Load 里加载 config.json
        }

        // ============================ 公共小工具 ============================

        private void SafeUi(Action a)
        {
            if (IsDisposed) return;
            try
            {
                if (InvokeRequired) BeginInvoke(a);
                else a();
            }
            catch { }
        }

        private static int SelectedInt(ComboBox cb, int def)
        {
            int v;
            if (int.TryParse((cb.Text ?? "").Trim(), out v)) return v;
            return def;
        }

        /// <summary>写日志：落盘 logs\velmex_yyyyMMdd.log + 镜像到「通信日志」框。</summary>
        private void AppendLog(string s)
        {
            Log.Info("APP", s);
        }

        /// <summary>「通信日志」框追加已格式化的一行（由 Log.UiMirror 回调）。</summary>
        private void AppendUiLogLine(string line)
        {
            try
            {
                if (rtbLog.IsDisposed) return;
                if (rtbLog.TextLength > 60000) rtbLog.Clear();
                rtbLog.AppendText(line + Environment.NewLine);
                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.ScrollToCaret();
            }
            catch { }
        }

        private void SetStatus(string s, Color? c = null)
        {
            lblRespTime.Text = s;
            lblRespTime.ForeColor = c.HasValue ? c.Value : Color.Black;
        }

        private void UpdateAngle(double deg, int steps)
        {
            lblAngleBig.Text = deg.ToString("0.000", CultureInfo.InvariantCulture) + " °";
            lblStepsBig.Text = "位置步数：" + steps.ToString(CultureInfo.InvariantCulture);
            lblDbgAngle.Text = deg.ToString("0.000", CultureInfo.InvariantCulture) + " °";
            lblDbgSteps.Text = "步数：" + steps.ToString(CultureInfo.InvariantCulture);
        }

        private static string StatusWord(string c)
        {
            switch (c)
            {
                case "R": return "就绪 (R)";
                case "B": return "忙 (B)";
                case "J": return "点动 (J)";
                case "b": return "点动中 (b)";
                default: return string.IsNullOrEmpty(c) ? "—" : ("未知(" + c + ")");
            }
        }

        private void SetStatusLabel(Label lbl, string text, Color color)
        {
            lbl.Text = text;
            lbl.ForeColor = color;
        }

        // ============================ 加载/配置 ============================

        private void MainForm_Load(object sender, EventArgs e)
        {
            Log.UiMirror = delegate(string line) { SafeUi(delegate { AppendUiLogLine(line); }); };
            _vxm.Log = delegate(string s) { Log.Info("VXM", s); };
            try { _cfg = AppConfig.Load(); }
            catch (Exception ex) { _cfg = new AppConfig(); Log.Error("CFG", "读取配置失败，用默认值", ex); }
            Log.Info("CFG", "加载配置 " + AppConfig.ConfigPath + " → 串口 " + _cfg.PortName + "@" + _cfg.BaudRate
                + " / 步每度 " + _cfg.StepsPerDeg + " 方向 " + _cfg.DirSign + " / MotorType " + _cfg.MotorType
                + " 加速度 " + _cfg.Acceleration + " 速度 " + _cfg.Speed + " 回零速度 " + _cfg.HomeSpeed
                + " Home " + _cfg.HomeSteps + " 中间 " + _cfg.IncrementalForHome + " 限位 " + _cfg.LimitMode
                + " 超时 " + _cfg.MoveTimeoutSec + "/" + _cfg.HomeTimeoutSec + "s 回零后恢复 " + _cfg.RestoreAfterHome
                + " / 角度 " + _cfg.Angles + " 轮数 " + _cfg.Rounds + " 停留 " + _cfg.DwellMs + "ms"
                + " / VRO " + (_cfg.VroEnabled ? "开 " + _cfg.VroPort + "@" + _cfg.VroBaudRate + " " + _cfg.VroCountsPerDeg + "计数/度 ±" + _cfg.VroTolDeg + "°" : "关"));
            ApplyConfigToUi(_cfg);
            RefreshPorts();
            string sg = TestStandConfigReader.FindFirstExisting(TestStandConfigReader.StationGlobalsCandidates);
            string xml = TestStandConfigReader.FindFirstExisting(TestStandConfigReader.SettingsXmlCandidates);
            txtSgPath.Text = sg;
            txtXmlPath.Text = xml;
            ApplyVroControls();
            RefreshRuns();
            SetConnUi(false);
            lblStats.Text = "尚未开始测试。";
            lblVerdict.Text = "未开始";
            lblVerdict.ForeColor = Color.Gray;
        }

        private static void SetNud(NumericUpDown n, double v)
        {
            if (v < (double)n.Minimum) v = (double)n.Minimum;
            if (v > (double)n.Maximum) v = (double)n.Maximum;
            n.Value = (decimal)v;
        }

        private void ApplyConfigToUi(AppConfig c)
        {
            SetNud(nudStepsPerDeg, c.StepsPerDeg);
            cmbDir.SelectedIndex = c.DirSign < 0 ? 0 : 1;
            SetNud(nudMotorType, c.MotorType);
            SetNud(nudAccel, c.Acceleration);
            SetNud(nudSpeed, c.Speed);
            SetNud(nudHomeSpeed, c.HomeSpeed);
            SetNud(nudHomeSteps, c.HomeSteps);
            SetNud(nudIncr, c.IncrementalForHome);
            SetNud(nudMoveTimeout, c.MoveTimeoutSec);
            SetNud(nudHomeTimeout, c.HomeTimeoutSec);
            int[] lims = new int[] { -2, 2, -1, 1, 0 };
            int li = Array.IndexOf(lims, c.LimitMode);
            cmbLimit.SelectedIndex = li >= 0 ? li : 0;
            cmbBaud.Text = c.BaudRate.ToString(CultureInfo.InvariantCulture);
            chkRestoreAfterHome.Checked = c.RestoreAfterHome;
            SetNud(nudDynSpeed, c.Speed);
            SetNud(nudDynAccel, c.Acceleration);
            txtAngles.Text = c.Angles ?? "0,-65,90,0";
            SetNud(nudRounds, c.Rounds);
            SetNud(nudDwell, c.DwellMs);
            SetNud(nudStabTimeout, c.MoveTimeoutSec);
            chkVro.Checked = c.VroEnabled;
            cmbVroBaud.Text = c.VroBaudRate.ToString(CultureInfo.InvariantCulture);
            SetNud(nudVroCpd, c.VroCountsPerDeg);
            SetNud(nudVroTol, c.VroTolDeg);
        }

        private void ReadConfigFromUi()
        {
            AppConfig c = _cfg;
            c.PortName = (cmbPort.Text ?? "").Trim();
            c.BaudRate = SelectedInt(cmbBaud, 9600);
            c.StepsPerDeg = (double)nudStepsPerDeg.Value;
            c.DirSign = cmbDir.SelectedIndex == 1 ? 1 : -1;
            c.MotorId = 1;
            c.MotorType = (int)nudMotorType.Value;
            c.Acceleration = (int)nudAccel.Value;
            c.Speed = (int)nudSpeed.Value;
            c.HomeSpeed = (int)nudHomeSpeed.Value;
            c.HomeSteps = (int)nudHomeSteps.Value;
            c.IncrementalForHome = (int)nudIncr.Value;
            c.MoveTimeoutSec = (int)nudMoveTimeout.Value;
            c.HomeTimeoutSec = (int)nudHomeTimeout.Value;
            c.RestoreAfterHome = chkRestoreAfterHome.Checked;
            int[] lims = new int[] { -2, 2, -1, 1, 0 };
            int li = cmbLimit.SelectedIndex;
            c.LimitMode = (li >= 0 && li < lims.Length) ? lims[li] : -2;
            c.Angles = (txtAngles.Text ?? "").Trim();
            c.Rounds = (int)nudRounds.Value;
            c.DwellMs = (int)nudDwell.Value;
            c.VroEnabled = chkVro.Checked;
            c.VroPort = (cmbVroPort.Text ?? "").Trim();
            c.VroBaudRate = SelectedInt(cmbVroBaud, 9600);
            c.VroCountsPerDeg = (double)nudVroCpd.Value;
            c.VroTolDeg = (double)nudVroTol.Value;
        }

        private void SaveConfig(object sender, EventArgs e)
        {
            ReadConfigFromUi();
            string err;
            if (!_cfg.Validate(out err))
            {
                Log.Warn("CFG", "参数未保存：校验不通过：" + err);
                MessageBox.Show(this, err, "参数不合法", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _cfg.Save();
                Log.Info("CFG", "参数已保存 " + AppConfig.ConfigPath + "：串口 " + _cfg.PortName + "@" + _cfg.BaudRate
                    + " / 步每度 " + _cfg.StepsPerDeg + " 方向 " + _cfg.DirSign + " / MotorType " + _cfg.MotorType
                    + " 加速度 " + _cfg.Acceleration + " 速度 " + _cfg.Speed + " 回零速度 " + _cfg.HomeSpeed
                    + " Home " + _cfg.HomeSteps + " 中间 " + _cfg.IncrementalForHome + " 限位 " + _cfg.LimitMode
                    + " 超时 " + _cfg.MoveTimeoutSec + "/" + _cfg.HomeTimeoutSec + "s 回零后恢复 " + _cfg.RestoreAfterHome
                    + " / 角度 " + _cfg.Angles + " 轮数 " + _cfg.Rounds + " 停留 " + _cfg.DwellMs + "ms"
                    + " / VRO " + (_cfg.VroEnabled ? "开 " + _cfg.VroPort + "@" + _cfg.VroBaudRate + " " + _cfg.VroCountsPerDeg + "计数/度 ±" + _cfg.VroTolDeg + "°" : "关"));
                SetStatus("参数已保存到 " + AppConfig.ConfigPath, Color.ForestGreen);
            }
            catch (Exception ex)
            {
                Log.Error("CFG", "保存参数失败", ex);
                MessageBox.Show(this, "保存失败：" + ex.Message, "保存参数", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSaveParams_Click(object sender, EventArgs e)
        {
            SaveConfig(sender, e);
        }

        private void btnStation_Click(object sender, EventArgs e)
        {
            _cfg = AppConfig.StationPreset();
            ApplyConfigToUi(_cfg);
            RefreshPorts();
            ApplyVroControls();
            Log.Info("CFG", "点击「原站设置」：填入原站参数（COM1 / VRO COM13·9600 / 40步每度 负方向 / MotorType4 / A40 / S6000 / 回零800 / Home3309 / 中间1200 / ±2°），未写盘");
            SetStatus("已填入原站设置（COM1 / VRO COM13·9600 / 40步/度 负方向 / MotorType4 / 加速度40 / 速度6000 / 回零800 / Home3309 / 中间1200 / ±2°），点「保存参数」写盘", Color.ForestGreen);
        }

        private void btnRestoreDefaults_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "恢复为默认参数（原站口径：COM1、9600、40 步/度、方向负…）？界面会重置，点「保存参数」才写盘。",
                "恢复默认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            ApplyConfigToUi(new AppConfig());
            RefreshPorts();
            ApplyVroControls();
            Log.Info("CFG", "点击「恢复默认」：界面重置为默认参数（未写盘）");
            SetStatus("已恢复默认参数（未写盘）", Color.DarkOrange);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Log.Info("APP", "程序关闭：测试中=" + _testing + "，串口打开=" + _vxm.IsOpen);
                if (_testing)
                {
                    _testStop = true;
                    try { _vxm.StopNow(); } catch { }
                }
                try
                {
                    ReadConfigFromUi();
                    _cfg.Save();
                }
                catch (Exception ex) { Log.Warn("CFG", "退出时自动保存配置失败：" + ex.Message); }
                CloseController();
                Log.Info("APP", "程序正常退出");
            }
            catch (Exception ex) { Log.Warn("APP", "关闭流程异常：" + ex.Message); }
        }

        // ============================ 串口连接 ============================

        private static int PortSortKey(string name)
        {
            var m = Regex.Match(name ?? "", @"\d+");
            int v;
            return m.Success && int.TryParse(m.Value, out v) ? v : 9999;
        }

        private void RefreshPorts()
        {
            string[] ports;
            try { ports = SerialPort.GetPortNames().OrderBy(PortSortKey).ToArray(); }
            catch { ports = new string[0]; }
            string keepVxm = cmbPort.Text;
            string keepVro = cmbVroPort.Text;

            cmbPort.Items.Clear();
            foreach (var p in ports) cmbPort.Items.Add(p);
            if (!string.IsNullOrEmpty(_cfg.PortName) && !cmbPort.Items.Contains(_cfg.PortName)) cmbPort.Items.Add(_cfg.PortName);
            string selVxm = "";
            if (!string.IsNullOrEmpty(keepVxm) && cmbPort.Items.Contains(keepVxm)) selVxm = keepVxm;
            else if (cmbPort.Items.Contains(_cfg.PortName)) selVxm = _cfg.PortName;
            else if (cmbPort.Items.Count > 0) selVxm = (string)cmbPort.Items[0];
            if (cmbPort.Items.Contains(selVxm)) cmbPort.SelectedItem = selVxm;

            cmbVroPort.Items.Clear();
            cmbVroPort.Items.Add("");
            foreach (var p in ports) cmbVroPort.Items.Add(p);
            if (!string.IsNullOrEmpty(_cfg.VroPort) && !cmbVroPort.Items.Contains(_cfg.VroPort)) cmbVroPort.Items.Add(_cfg.VroPort);
            string selVro = "";
            if (!string.IsNullOrEmpty(keepVro) && cmbVroPort.Items.Contains(keepVro)) selVro = keepVro;
            else if (!string.IsNullOrEmpty(_cfg.VroPort) && cmbVroPort.Items.Contains(_cfg.VroPort)) selVro = _cfg.VroPort;
            cmbVroPort.SelectedItem = selVro;
        }

        private void btnRefreshPort_Click(object sender, EventArgs e)
        {
            RefreshPorts();
            SetStatus("已刷新串口列表（" + Math.Max(0, cmbPort.Items.Count) + " 个）", Color.Black);
        }

        private bool EnsureConnected()
        {
            if (_vxm.IsOpen) return true;
            MessageBox.Show(this, "请先在「连接与参数」页打开串口。", "未连接", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void SetConnUi(bool ok)
        {
            _connected = ok;
            btnOpen.Text = ok ? "关闭串口" : "打开串口";
            SetStatusLabel(lblConnState, ok ? "状态：已连接" : "状态：未连接", ok ? Color.ForestGreen : Color.Gray);
            lblCtrlStatus.Text = "控制器：" + (ok ? StatusWord(_vxm.ControllerStatus) : "—");
        }

        private void CloseController()
        {
            try { if (_vro != null) { _vro.Dispose(); _vro = null; } } catch { }
            try { _vxm.Close(); } catch { }
            SetConnUi(false);
            Log.Info("APP", "控制器串口已关闭");
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (_testing) return;
            if (_vxm.IsOpen)
            {
                CloseController();
                AppendLog("已关闭串口");
                return;
            }
            ReadConfigFromUi();
            string err;
            if (!_cfg.Validate(out err))
            {
                Log.Warn("APP", "打开串口中止：参数不合法：" + err);
                MessageBox.Show(this, err, "参数不合法", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(_cfg.PortName))
            {
                Log.Warn("APP", "打开串口中止：未选 VXM 串口");
                MessageBox.Show(this, "请选择 VXM 串口。", "未选串口", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnOpen.Enabled = false;
            bool ok = false;
            try
            {
                _vxm.UpdateConfig(_cfg);
                Log.Info("APP", "打开 VXM 串口 " + _cfg.PortName + " @ " + _cfg.BaudRate + " 8N1 …");
                ok = _vxm.Open(_cfg);
            }
            finally { btnOpen.Enabled = true; }
            if (!ok)
            {
                Log.Error("APP", "打开 VXM 串口失败：" + _vxm.LastError);
                SetConnUi(false);
                try { _vxm.Close(); } catch { }
                MessageBox.Show(this, _vxm.LastError, "打开串口失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Log.Info("APP", "VXM 连接成功：串口 " + _cfg.PortName + "@" + _cfg.BaudRate + "，控制器状态 " + _vxm.ControllerStatus + "（" + StatusWord(_vxm.ControllerStatus) + "）");
            SetConnUi(true);
            SetStatus("串口 " + _cfg.PortName + " 已打开 @ " + _cfg.BaudRate, Color.ForestGreen);
        }

        // ============================ 调试 ============================

        private OpOutcome ExecReadPos()
        {
            var o = new OpOutcome();
            int steps;
            string raw;
            o.Ok = _vxm.ReadPositionSteps(out steps, out raw);
            o.Steps = steps;
            o.BackSteps = steps;
            o.BackDeg = _cfg.StepsToDeg(steps);
            if (!o.Ok) o.Error = _vxm.LastError;
            else o.HasBack = true;
            return o;
        }

        private void btnReadPos_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            int steps;
            string raw;
            bool ok = _vxm.ReadPositionSteps(out steps, out raw);
            if (ok)
            {
                double deg = _cfg.StepsToDeg(steps);
                UpdateAngle(deg, steps);
                Log.Info("OP", "读位置：步数 " + steps + " → " + deg.ToString("0.000", CultureInfo.InvariantCulture) + "°（原始返回 \"" + raw + "\"）");
                SetStatus("读位置：步数 " + steps + " → " + deg.ToString("0.000", CultureInfo.InvariantCulture) + " °", Color.ForestGreen);
            }
            else
            {
                Log.Error("OP", "读位置失败：" + _vxm.LastError + "（原始返回 \"" + raw + "\"）");
                SetStatus("读位置失败：" + _vxm.LastError, Color.Firebrick);
            }
        }

        private void SetMoveButtons(bool enabled)
        {
            btnReadPos.Enabled = enabled;
            btnMoveAbs.Enabled = enabled;
            btnRelPlus.Enabled = enabled;
            btnRelMinus.Enabled = enabled;
            btnHome.Enabled = enabled;
            btnReadPos.Refresh();
        }

        private OpOutcome ExecMoveAbs(double deg)
        {
            var o = new OpOutcome();
            o.TargetDeg = deg;
            _vxm.UpdateConfig(_cfg);
            Log.Info("OP", "转到绝对角度 " + deg.ToString("0.###", CultureInfo.InvariantCulture) + "°（" + _cfg.DegToSteps(deg) + " 步，超时 " + _cfg.MoveTimeoutSec + "s）");
            o.Ok = _vxm.MoveAbs(deg, _cfg.MoveTimeoutSec * 1000, out o.Ms, out o.Steps);
            if (o.Ok)
            {
                int bs; string raw;
                if (_vxm.ReadPositionSteps(out bs, out raw))
                {
                    o.HasBack = true; o.BackSteps = bs; o.BackDeg = _cfg.StepsToDeg(bs);
                }
                Log.Info("OP", "转到绝对角度 " + deg.ToString("0.###", CultureInfo.InvariantCulture) + "° 完成 " + o.Ms + " ms，指令 " + o.Steps + " 步"
                    + (o.HasBack ? "，回读 " + o.BackSteps + " 步 / " + o.BackDeg.ToString("0.000", CultureInfo.InvariantCulture) + "°（偏差 " + (o.BackDeg - deg).ToString("0.###", CultureInfo.InvariantCulture) + "°）" : "，回读失败"));
            }
            else
            {
                o.Error = _vxm.LastError;
                Log.Error("OP", "转到绝对角度 " + deg.ToString("0.###", CultureInfo.InvariantCulture) + "° 失败（" + o.Ms + " ms）：" + o.Error);
            }
            return o;
        }

        private OpOutcome ExecMoveRel(double deg)
        {
            var o = new OpOutcome();
            o.TargetDeg = deg;
            _vxm.UpdateConfig(_cfg);
            Log.Info("OP", "相对转动 " + deg.ToString("+0.###;-0.###;0", CultureInfo.InvariantCulture) + "°（" + _cfg.DegToSteps(deg) + " 步，超时 " + _cfg.MoveTimeoutSec + "s）");
            o.Ok = _vxm.MoveRel(deg, _cfg.MoveTimeoutSec * 1000, out o.Ms, out o.Steps);
            if (o.Ok)
            {
                int bs; string raw;
                if (_vxm.ReadPositionSteps(out bs, out raw))
                {
                    o.HasBack = true; o.BackSteps = bs; o.BackDeg = _cfg.StepsToDeg(bs);
                }
                Log.Info("OP", "相对转动 " + deg.ToString("+0.###;-0.###;0", CultureInfo.InvariantCulture) + "° 完成 " + o.Ms + " ms，指令 " + o.Steps + " 步"
                    + (o.HasBack ? "，回读 " + o.BackSteps + " 步 / " + o.BackDeg.ToString("0.000", CultureInfo.InvariantCulture) + "°" : "，回读失败"));
            }
            else
            {
                o.Error = _vxm.LastError;
                Log.Error("OP", "相对转动 " + deg.ToString("+0.###;-0.###;0", CultureInfo.InvariantCulture) + "° 失败（" + o.Ms + " ms）：" + o.Error);
            }
            return o;
        }

        private OpOutcome ExecHome()
        {
            var o = new OpOutcome();
            _vxm.UpdateConfig(_cfg);
            Log.Info("OP", "回零开始（MotorType " + _cfg.MotorType + "，回零速度 " + _cfg.HomeSpeed + "，Home " + _cfg.HomeSteps + " 步，中间 " + _cfg.IncrementalForHome + " 步，加速度 " + _cfg.Acceleration + "，限位 " + _cfg.LimitMode + "，超时 " + _cfg.HomeTimeoutSec + "s）");
            o.Ok = _vxm.Home(_cfg.HomeTimeoutSec * 1000, out o.Ms);
            if (o.Ok)
            {
                if (_cfg.RestoreAfterHome)
                {
                    long ms2;
                    if (_vxm.SetSpeedAccel(_cfg.Speed, _cfg.Acceleration, 5000, out ms2))
                        o.Note = "，已恢复运行速度 " + _cfg.Speed + " / 加速度 " + _cfg.Acceleration;
                    else
                        o.Note = "，恢复运行速度失败：" + _vxm.LastError;
                }
                int bs; string raw;
                if (_vxm.ReadPositionSteps(out bs, out raw))
                {
                    o.HasBack = true; o.BackSteps = bs; o.BackDeg = _cfg.StepsToDeg(bs);
                }
                Log.Info("OP", "回零完成 " + o.Ms + " ms" + (o.HasBack ? "，回读 " + o.BackSteps + " 步 / " + o.BackDeg.ToString("0.000", CultureInfo.InvariantCulture) + "°" : "，回读失败") + o.Note);
            }
            else
            {
                o.Error = _vxm.LastError;
                Log.Error("OP", "回零失败（" + o.Ms + " ms）：" + o.Error);
            }
            return o;
        }

        private OpOutcome ExecSetSpeed(int v)
        {
            var o = new OpOutcome();
            _vxm.UpdateConfig(_cfg);
            Log.Info("OP", "设置运行速度 " + v + " 步/秒");
            o.Ok = _vxm.SetSpeed(v, 5000, out o.Ms);
            if (o.Ok) Log.Info("OP", "设置运行速度 " + v + " 完成 " + o.Ms + " ms");
            else { o.Error = _vxm.LastError; Log.Error("OP", "设置运行速度 " + v + " 失败：" + o.Error); }
            return o;
        }

        private OpOutcome ExecSetAccel(int v)
        {
            var o = new OpOutcome();
            _vxm.UpdateConfig(_cfg);
            Log.Info("OP", "设置加速度 " + v);
            o.Ok = _vxm.SetAccel(v, 5000, out o.Ms);
            if (o.Ok) Log.Info("OP", "设置加速度 " + v + " 完成 " + o.Ms + " ms");
            else { o.Error = _vxm.LastError; Log.Error("OP", "设置加速度 " + v + " 失败：" + o.Error); }
            return o;
        }

        private async Task<OpOutcome> RunBusyAsync(Func<OpOutcome> f)
        {
            SetMoveButtons(false);
            try
            {
                return await Task.Run(f);
            }
            catch (Exception ex)
            {
                return new OpOutcome { Ok = false, Error = ex.Message };
            }
            finally
            {
                SetMoveButtons(true);
            }
        }

        private void ShowMoveOutcome(OpOutcome o, string what)
        {
            if (o.Ok)
            {
                if (o.HasBack) UpdateAngle(o.BackDeg, o.BackSteps);
                string txt = what + " 完成 " + o.Ms + " ms";
                if (o.Steps != 0) txt += "（指令 " + o.Steps + " 步";
                if (o.HasBack) txt += "，回读 " + o.BackSteps + " 步 / " + o.BackDeg.ToString("0.000", CultureInfo.InvariantCulture) + "°";
                if (o.Steps != 0) txt += "）";
                if (!string.IsNullOrEmpty(o.Note)) txt += o.Note;
                SetStatus(txt, Color.ForestGreen);
            }
            else
            {
                SetStatus(what + " 失败：" + o.Error, Color.Firebrick);
                AppendLog(what + " 失败：" + o.Error);
                MessageBox.Show(this, what + " 失败：" + o.Error, "命令失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnMoveAbs_Click(object sender, EventArgs e)
        {
            if (_testing) return;
            if (!EnsureConnected()) return;
            ReadConfigFromUi();
            double deg = (double)nudAbs.Value;
            OpOutcome o = await RunBusyAsync(delegate { return ExecMoveAbs(deg); });
            ShowMoveOutcome(o, "转到 " + deg.ToString("0.###", CultureInfo.InvariantCulture) + "°");
        }

        private async void btnRelPlus_Click(object sender, EventArgs e)
        {
            if (_testing) return;
            if (!EnsureConnected()) return;
            ReadConfigFromUi();
            double deg = (double)nudRel.Value;
            OpOutcome o = await RunBusyAsync(delegate { return ExecMoveRel(deg); });
            ShowMoveOutcome(o, "相对 +" + deg.ToString("0.###", CultureInfo.InvariantCulture) + "°");
        }

        private async void btnRelMinus_Click(object sender, EventArgs e)
        {
            if (_testing) return;
            if (!EnsureConnected()) return;
            ReadConfigFromUi();
            double deg = -(double)nudRel.Value;
            OpOutcome o = await RunBusyAsync(delegate { return ExecMoveRel(deg); });
            ShowMoveOutcome(o, "相对 " + deg.ToString("0.###", CultureInfo.InvariantCulture) + "°");
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            if (_testing) return;
            if (!EnsureConnected()) return;
            ReadConfigFromUi();
            string err;
            if (!_cfg.Validate(out err)) { MessageBox.Show(this, err, "参数不合法", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show(this, "回零会先按回零速度走到负限位，再回 Home 位置（" + _cfg.HomeSteps + " 步）。继续？",
                "回零确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            OpOutcome o = await RunBusyAsync(delegate { return ExecHome(); });
            ShowMoveOutcome(o, "回零");
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!_vxm.IsOpen) return;
            Log.Warn("OP", "点击「立即停止」：发送 K");
            _vxm.StopNow();
            SetStatus("已发送 K（立即停止）", Color.DarkOrange);
        }

        private void btnDecel_Click(object sender, EventArgs e)
        {
            if (!_vxm.IsOpen) return;
            Log.Warn("OP", "点击「减速停止」：发送 D");
            _vxm.DecelStop();
            SetStatus("已发送 D（减速停止）", Color.DarkOrange);
        }

        private async void btnSetSpeed_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            int v = (int)nudDynSpeed.Value;
            OpOutcome o = await RunBusyAsync(delegate { return ExecSetSpeed(v); });
            if (o.Ok) SetStatus("速度已设为 " + v + " 步/秒（" + o.Ms + " ms）", Color.ForestGreen);
            else SetStatus("设置速度失败：" + o.Error, Color.Firebrick);
        }

        private async void btnSetAccel_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            int v = (int)nudDynAccel.Value;
            OpOutcome o = await RunBusyAsync(delegate { return ExecSetAccel(v); });
            if (o.Ok) SetStatus("加速度已设为 " + v + "（" + o.Ms + " ms）", Color.ForestGreen);
            else SetStatus("设置加速度失败：" + o.Error, Color.Firebrick);
        }

        private async void btnSendRaw_Click(object sender, EventArgs e)
        {
            if (!EnsureConnected()) return;
            string cmd = (txtRaw.Text ?? "").Trim();
            if (cmd.Length == 0) return;
            bool withComma = !cmd.EndsWith(",");
            string resp = "";
            Log.Info("OP", "发送原始命令：" + cmd + (withComma ? "," : ""));
            try
            {
                resp = await Task.Run(delegate { return _vxm.SendRaw(cmd, withComma); });
            }
            catch (Exception ex)
            {
                Log.Error("OP", "原始命令发送失败：" + cmd, ex);
                rtbResp.Text = "发送失败：" + ex.Message;
                return;
            }
            Log.Info("OP", "原始命令返回：" + (string.IsNullOrEmpty(resp) ? "(无返回)" : resp));
            rtbResp.Text = "→ " + cmd + (withComma ? "," : "") + Environment.NewLine + "← " + (string.IsNullOrEmpty(resp) ? "(无返回)" : resp);
        }

        // ============================ VRO ============================

        private void ApplyVroControls()
        {
            bool on = chkVro.Checked;
            cmbVroPort.Enabled = on;
            cmbVroBaud.Enabled = on;
            nudVroCpd.Enabled = on;
            nudVroTol.Enabled = on;
            btnVroZero.Enabled = on;
        }

        private void chkVro_CheckedChanged(object sender, EventArgs e)
        {
            ApplyVroControls();
        }

        private bool EnsureVroOpen()
        {
            if (!chkVro.Checked) return false;
            string vp = (cmbVroPort.Text ?? "").Trim();
            if (vp.Length == 0)
            {
                MessageBox.Show(this, "已勾选 VRO 对照，请选择 VRO 串口。", "VRO 串口", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            int baud = SelectedInt(cmbVroBaud, 9600);
            double cpd = (double)nudVroCpd.Value;
            if (_vro != null && _vro.IsOpen && _vroPort == vp && _vroBaud == baud && Math.Abs(_vro.CountsPerDeg - cpd) < 1e-9) return true;
            try { if (_vro != null) _vro.Dispose(); } catch { }
            _vro = new VroReader(cpd);
            _vro.Log = delegate(string s) { Log.Info("VRO", s); };
            Log.Info("VRO", "打开 VRO 串口 " + vp + " @ " + baud + " 8N1，计数/度 " + cpd.ToString("0.###", CultureInfo.InvariantCulture));
            bool ok = _vro.Open(vp, baud);
            if (!ok)
            {
                Log.Error("VRO", "打开 VRO 串口失败：" + _vro.LastError);
                MessageBox.Show(this, _vro.LastError, "打开 VRO 串口失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                try { _vro.Dispose(); } catch { }
                _vro = null;
                return false;
            }
            _vroPort = vp;
            _vroBaud = baud;
            return true;
        }

        private void btnVroZero_Click(object sender, EventArgs e)
        {
            if (!EnsureVroOpen()) return;
            Log.Info("OP", "VRO 清零（发送 <）");
            bool ok = _vro.Zero();
            if (ok)
            {
                Log.Info("OP", "VRO 清零完成");
                SetStatus("VRO 已清零（<）", Color.ForestGreen);
            }
            else
            {
                Log.Error("OP", "VRO 清零失败：" + _vro.LastError);
                SetStatus("VRO 清零失败：" + _vro.LastError, Color.Firebrick);
            }
        }

        // ============================ 稳定性测试 ============================

        private static bool TryParseAngles(string text, out List<double> angles, out string err)
        {
            angles = new List<double>();
            err = "";
            var parts = (text ?? "").Split(new char[] { ',', ';', ' ', '，', '；', '、', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) { err = "角度序列为空"; return false; }
            foreach (var p in parts)
            {
                double v;
                if (!double.TryParse(p.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                {
                    err = "角度无法解析：" + p;
                    return false;
                }
                angles.Add(v);
            }
            return true;
        }

        private string BuildStatsText(RunStats st, bool useVro, double tol)
        {
            if (st.Total == 0) return "尚未开始测试。\r\n";
            var sb = new StringBuilder();
            sb.AppendLine("总定位次数：" + st.Total + "    成功：" + st.Completed + "    超时：" + st.Timeouts + "    其它失败：" + st.Failed);
            sb.AppendLine("到位时间：平均 " + st.AvgMs.ToString("0", CultureInfo.InvariantCulture) + " ms，最大 " + st.MaxMs + " ms");
            sb.AppendLine("回读角度最大偏差：" + st.MaxAbsBackErrDeg.ToString("0.###", CultureInfo.InvariantCulture) + " °（VXM 内部计数，开环）");
            if (useVro)
            {
                sb.AppendLine("VRO：点数 " + st.VroPoints + "，平均|偏差| " + st.VroAvgAbsErrDeg.ToString("0.###", CultureInfo.InvariantCulture)
                    + " °，最大|偏差| " + st.VroMaxAbsErrDeg.ToString("0.###", CultureInfo.InvariantCulture) + " °");
                sb.AppendLine("VRO 超差次数：" + st.VroOutOfTol + " / " + st.VroPoints + "（允许 ±" + tol.ToString("0.##", CultureInfo.InvariantCulture) + "°）");
            }
            else
            {
                sb.AppendLine("VRO：未启用（未验证实际位移，仅验证指令响应/超时/回读一致）");
            }
            sb.AppendLine("说明：" + st.VerdictDetail);
            return sb.ToString();
        }

        private void SetTestRunningUi(bool running)
        {
            btnStartTest.Enabled = !running;
            btnStopTest.Enabled = running;
            btnOpen.Enabled = !running;
            btnSaveParams.Enabled = !running;
            btnRestoreDefaults.Enabled = !running;
            btnStation.Enabled = !running;
            btnRefreshPort.Enabled = !running;
        }

        private async void btnStartTest_Click(object sender, EventArgs e)
        {
            if (_testing) return;
            if (!EnsureConnected()) return;
            ReadConfigFromUi();
            string err;
            if (!_cfg.Validate(out err)) { MessageBox.Show(this, err, "参数不合法", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            List<double> angles;
            if (!TryParseAngles(txtAngles.Text, out angles, out err)) { MessageBox.Show(this, err, "角度序列", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int rounds = (int)nudRounds.Value;
            int dwell = (int)nudDwell.Value;
            int toMs = (int)nudStabTimeout.Value * 1000;
            bool useVro = chkVro.Checked;
            double cpd = (double)nudVroCpd.Value;
            double tol = (double)nudVroTol.Value;
            if (useVro && !EnsureVroOpen()) return;

            _vxm.UpdateConfig(_cfg);
            _testStop = false;
            _testing = true;
            lock (_ptsLock) { _lastPoints = new List<MoveResult>(); }
            _lastHtml = ""; _lastCsv = "";
            int total = rounds * angles.Count;
            Log.Info("TEST", "======== 稳定性测试开始 ========");
            Log.Info("TEST", "方案：角度序列 [" + (txtAngles.Text ?? "").Trim() + "]（" + angles.Count + " 个角度），轮数 " + rounds + "，总定位 " + total + " 次，每点停留 " + dwell + " ms，定位超时 " + (toMs / 1000) + " s");
            Log.Info("TEST", "设备参数：VXM " + _cfg.PortName + "@" + _cfg.BaudRate + "，步/度 " + _cfg.StepsPerDeg.ToString("0.###", CultureInfo.InvariantCulture) + "，方向 " + _cfg.DirSign
                + "，MotorType " + _cfg.MotorType + "，运行速度 " + _cfg.Speed + "，加速度 " + _cfg.Acceleration + "，回零速度 " + _cfg.HomeSpeed + "，Home " + _cfg.HomeSteps + "，中间 " + _cfg.IncrementalForHome + "，限位 " + _cfg.LimitMode);
            Log.Info("TEST", useVro
                ? "VRO 对照开启：串口 " + _cfg.VroPort + "@" + _cfg.VroBaudRate + "，计数/度 " + cpd.ToString("0.###", CultureInfo.InvariantCulture) + "，允许偏差 ±" + tol.ToString("0.##", CultureInfo.InvariantCulture) + "°"
                : "VRO 对照关闭（未验证实际位移，仅验证指令响应/超时/回读一致）");
            progressBar1.Maximum = Math.Max(1, total);
            progressBar1.Value = 0;
            lblProgress.Text = "第 0 / " + rounds + " 轮 · 第 0 / " + angles.Count + " 点";
            lblVerdict.Text = "测试中...";
            lblVerdict.ForeColor = Color.DarkOrange;
            lblStats.Text = "测试进行中……\r\n";
            SetTestRunningUi(true);
            pnlChart.Invalidate();

            bool stopped = false;
            bool earlyStop = false;
            int done = 0;
            var ct = new CancellationTokenSource();
            try
            {
                await Task.Run(delegate
                {
                    for (int r = 1; r <= rounds; r++)
                    {
                        if (earlyStop) break;
                        for (int i = 0; i < angles.Count; i++)
                        {
                            if (_testStop) { earlyStop = true; break; }
                            double ang = angles[i];
                            var p = new MoveResult();
                            p.Round = r; p.Index = i + 1; p.TargetDeg = ang; p.TargetSteps = _cfg.DegToSteps(ang);
                            long ms; int steps;
                            bool ok = _vxm.MoveAbs(ang, toMs, out ms, out steps);
                            p.Completed = ok; p.Timeout = !ok; p.ElapsedMs = ms;
                            if (!ok) p.Note = _vxm.LastError;
                            if (ok)
                            {
                                int bs; string raw;
                                if (_vxm.ReadPositionSteps(out bs, out raw))
                                {
                                    p.BackSteps = bs; p.BackDeg = _cfg.StepsToDeg(bs); p.BackErrDeg = p.BackDeg - ang;
                                }
                                else p.Note = "回读失败";
                            }
                            if (useVro && _vro != null && _vro.IsOpen)
                            {
                                int c;
                                if (_vro.ReadCounts(out c))
                                {
                                    p.HasVro = true; p.VroCounts = c; p.VroDeg = c / cpd; p.VroErrDeg = p.VroDeg - ang;
                                    p.OutOfTol = Math.Abs(p.VroErrDeg) > tol;
                                }
                                else p.Note = (p.Note + " VRO读数失败").Trim();
                            }
                            Log.Info("TEST", "第 " + r + "/" + rounds + " 轮 第 " + (i + 1) + "/" + angles.Count + " 点 目标 " + ang.ToString("0.###", CultureInfo.InvariantCulture) + "°（" + p.TargetSteps + " 步）→ "
                                + (p.Completed ? "完成" : (p.Timeout ? "超时" : "失败")) + " " + p.ElapsedMs + " ms"
                                + (p.Completed ? "，回读 " + p.BackSteps + " 步 / " + p.BackDeg.ToString("0.000", CultureInfo.InvariantCulture) + "°（偏差 " + p.BackErrDeg.ToString("0.###", CultureInfo.InvariantCulture) + "°）" : "")
                                + (p.HasVro ? "，VRO " + p.VroCounts + " 计数 / " + p.VroDeg.ToString("0.000", CultureInfo.InvariantCulture) + "°（偏差 " + p.VroErrDeg.ToString("0.###", CultureInfo.InvariantCulture) + "°）" + (p.OutOfTol ? " 超差" : "") : "")
                                + (string.IsNullOrEmpty(p.Note) ? "" : " 备注：" + p.Note));
                            List<MoveResult> snap;
                            int dd, rr, ii;
                            lock (_ptsLock)
                            {
                                _lastPoints.Add(p);
                                snap = new List<MoveResult>(_lastPoints);
                            }
                            done++;
                            dd = done; rr = r; ii = i;
                            var rp = p;
                            SafeUi(delegate
                            {
                                progressBar1.Value = Math.Min(progressBar1.Maximum, dd);
                                lblProgress.Text = "第 " + rr + " / " + rounds + " 轮 · 第 " + (ii + 1) + " / " + angles.Count + " 点  目标 " + rp.TargetDeg.ToString("0.###", CultureInfo.InvariantCulture) + "°  " + (rp.Completed ? "完成 " + rp.ElapsedMs + " ms" : "失败") + (rp.HasVro ? "  VRO " + rp.VroErrDeg.ToString("0.##", CultureInfo.InvariantCulture) + "°" : "");
                                var stNow = RunStats.Compute(snap, useVro, tol);
                                lblStats.Text = BuildStatsText(stNow, useVro, tol);
                                pnlChart.Invalidate();
                            });
                            if (dwell > 0 && !_testStop) Thread.Sleep(dwell);
                        }
                    }
                    stopped = earlyStop || _testStop;
                });
            }
            catch (Exception ex)
            {
                AppendLog("测试异常：" + ex.Message);
                Log.Error("TEST", "稳定性测试异常中断", ex);
            }
            finally
            {
                ct.Cancel();
            }

            List<MoveResult> finalPts;
            lock (_ptsLock) { finalPts = new List<MoveResult>(_lastPoints); }
            var st = RunStats.Compute(finalPts, useVro, tol);
            if (stopped)
            {
                st.Pass = false;
                st.VerdictText = "已停止";
                st.VerdictDetail = "用户停止，已完成 " + finalPts.Count + " / " + total + " 次定位";
            }
            // 生成报告
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            try
            {
                string html, csv;
                ReportWriter.Write(ReportWriter.RunsDir, stamp, _cfg, txtAngles.Text.Trim(), rounds, dwell, useVro, tol, finalPts, st, out html, out csv);
                _lastHtml = html; _lastCsv = csv;
                Log.Info("RPT", "报告已生成：HTML=" + html + "，CSV=" + csv);
            }
            catch (Exception ex)
            {
                AppendLog("生成报告失败：" + ex.Message);
                Log.Error("RPT", "生成报告失败", ex);
            }
            _testing = false;
            SetTestRunningUi(false);
            lblProgress.Text = "完成 " + finalPts.Count + " / " + total + " 次定位" + (stopped ? "（已停止）" : "");
            lblStats.Text = BuildStatsText(st, useVro, tol);
            lblVerdict.Text = st.VerdictText;
            lblVerdict.ForeColor = st.Pass ? Color.ForestGreen : (stopped ? Color.DarkOrange : Color.Firebrick);
            Log.Info("TEST", "======== 稳定性测试结束 ========");
            Log.Info("TEST", "结论 " + st.VerdictText + "：" + st.VerdictDetail
                + "；总 " + st.Total + " 成功 " + st.Completed + " 超时 " + st.Timeouts + " 其它失败 " + st.Failed
                + "；到位时间 平均 " + st.AvgMs.ToString("0", CultureInfo.InvariantCulture) + " ms 最大 " + st.MaxMs + " ms"
                + "；回读最大偏差 " + st.MaxAbsBackErrDeg.ToString("0.###", CultureInfo.InvariantCulture) + "°"
                + (useVro ? "；VRO 点数 " + st.VroPoints + " 平均|偏差| " + st.VroAvgAbsErrDeg.ToString("0.###", CultureInfo.InvariantCulture) + "° 最大|偏差| " + st.VroMaxAbsErrDeg.ToString("0.###", CultureInfo.InvariantCulture) + "° 超差 " + st.VroOutOfTol + "/" + st.VroPoints + "（允许 ±" + tol.ToString("0.##", CultureInfo.InvariantCulture) + "°）" : "；VRO 未启用"));
            if (!string.IsNullOrEmpty(_lastHtml))
            {
                SetStatus("测试完成，报告：" + _lastHtml, Color.ForestGreen);
            }
            RefreshRuns();
            pnlChart.Invalidate();
        }

        private void btnStopTest_Click(object sender, EventArgs e)
        {
            if (!_testing) return;
            _testStop = true;
            lblVerdict.Text = "正在停止...";
            try { _vxm.StopNow(); } catch { }
            Log.Warn("TEST", "用户点击「停止测试」：置停止标志并发送 K");
            AppendLog("用户停止测试（已发 K）");
        }

        // ============================ 图表 ============================

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            List<MoveResult> pts;
            lock (_ptsLock) { pts = new List<MoveResult>(_lastPoints); }
            int w = pnlChart.Width;
            int h = pnlChart.Height;
            using (var f = new Font("微软雅黑", 8.5f))
            using (var fb = new Font("微软雅黑", 8.5f, FontStyle.Bold))
            {
                if (pts.Count == 0)
                {
                    g.DrawString("尚无数据", f, Brushes.Gray, 12, 12);
                    return;
                }
                bool useVro = pts.Any(p => p.HasVro);
                var vals = new List<double>();
                bool anyVro = pts.Any(p => p.HasVro);
                foreach (var p in pts)
                {
                    if (useVro && p.HasVro) vals.Add(p.VroErrDeg);
                    else if (!useVro) vals.Add(p.BackErrDeg);
                }
                if (vals.Count == 0) { g.DrawString("尚无数据", f, Brushes.Gray, 12, 12); return; }
                double maxAbs = vals.Max(v => Math.Abs(v));
                double tol = useVro ? (double)nudVroTol.Value : 0;
                double yMax = Math.Max(Math.Max(maxAbs, tol), 0.1) * 1.15;
                Rectangle plot = new Rectangle(50, 18, Math.Max(10, w - 50 - 16), Math.Max(10, h - 18 - 34));
                g.DrawRectangle(Pens.DimGray, plot);
                // zero line
                float y0 = plot.Top + plot.Height / 2f;
                using (var p0 = new Pen(Color.FromArgb(160, 160, 160), 1f))
                {
                    p0.DashStyle = DashStyle.Dash;
                    g.DrawLine(p0, plot.Left, y0, plot.Right, y0);
                }
                // tolerance lines
                if (useVro && tol > 0)
                {
                    using (var ptol = new Pen(Color.FromArgb(0, 150, 70), 1f))
                    {
                        ptol.DashStyle = DashStyle.Dot;
                        float yT = (float)(plot.Top + plot.Height / 2.0 - (Math.Min(tol, yMax) / yMax) * (plot.Height / 2.0));
                        float yB = (float)(plot.Top + plot.Height / 2.0 + (Math.Min(tol, yMax) / yMax) * (plot.Height / 2.0));
                        g.DrawLine(ptol, plot.Left, yT, plot.Right, yT);
                        g.DrawLine(ptol, plot.Left, yB, plot.Right, yB);
                    }
                }
                // y labels
                g.DrawString("+" + yMax.ToString("0.##", CultureInfo.InvariantCulture), f, Brushes.DimGray, 2, plot.Top - 2);
                g.DrawString("0", f, Brushes.DimGray, 30, y0 - 8);
                g.DrawString("-" + yMax.ToString("0.##", CultureInfo.InvariantCulture), f, Brushes.DimGray, 2, plot.Bottom - 14);
                // points & polyline
                var penLine = new Pen(Color.FromArgb(0, 80, 160), 1.4f);
                var blue = Brushes.RoyalBlue;
                var red = Brushes.Firebrick;
                PointF? prev = null;
                for (int i = 0; i < pts.Count; i++)
                {
                    var p = pts[i];
                    double v;
                    bool has = true;
                    if (useVro) { if (p.HasVro) v = p.VroErrDeg; else { v = 0; has = false; } }
                    else v = p.BackErrDeg;
                    float x = pts.Count == 1 ? plot.Left + plot.Width / 2f : plot.Left + (float)i * plot.Width / (pts.Count - 1);
                    float y = (float)(plot.Top + plot.Height / 2.0 - (v / yMax) * (plot.Height / 2.0));
                    var cur = new PointF(x, y);
                    if (has)
                    {
                        if (prev.HasValue) g.DrawLine(penLine, prev.Value, cur);
                        prev = cur;
                        bool bad = (!p.Completed) || (useVro && p.OutOfTol);
                        g.FillEllipse(bad ? red : blue, x - 2.5f, y - 2.5f, 5f, 5f);
                    }
                    else prev = null;
                }
                string cap = (useVro ? "VRO 偏差" : "回读偏差") + "  点数 " + pts.Count + "  最大|偏差| " + maxAbs.ToString("0.###", CultureInfo.InvariantCulture) + "°";
                g.DrawString(cap, f, Brushes.Black, plot.Left, plot.Bottom + 6);
                g.DrawString(useVro ? "绿虚线=允许±" + tol.ToString("0.##", CultureInfo.InvariantCulture) + "°" : "未接 VRO", f, Brushes.DimGray, plot.Left, plot.Bottom + 20);
            }
        }

        // ============================ 报告 ============================

        private void RefreshRuns()
        {
            lstRuns.Items.Clear();
            try
            {
                string dir = ReportWriter.RunsDir;
                var files = Directory.GetFiles(dir, "*.html").OrderByDescending(f => f).ToList();
                foreach (var f in files) lstRuns.Items.Add(Path.GetFileNameWithoutExtension(f));
            }
            catch { }
            if (lstRuns.Items.Count > 0)
            {
                lstRuns.SelectedIndex = 0;
            }
            else
            {
                txtRunInfo.Text = "还没有测试记录。完成一次稳定性测试后自动生成。";
            }
        }

        private string SelectedRunBase()
        {
            if (lstRuns.SelectedIndex < 0) return "";
            object o = lstRuns.SelectedItem;
            return o == null ? "" : o.ToString();
        }

        private static string HtmlDecode(string s)
        {
            if (s == null) return "";
            return s.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&").Replace("&#39;", "'").Replace("&quot;", "\"");
        }

        private void lstRuns_SelectedIndexChanged(object sender, EventArgs e)
        {
            string b = SelectedRunBase();
            if (b.Length == 0) return;
            string html = Path.Combine(ReportWriter.RunsDir, b + ".html");
            string csv = Path.ChangeExtension(html, ".csv");
            var sb = new StringBuilder();
            sb.AppendLine("记录：" + b);
            if (File.Exists(html))
            {
                try
                {
                    string t = File.ReadAllText(html);
                    var mv = Regex.Match(t, @"<td>结论</td><td class='(?:pass|fail)'>(.*?)</td>");
                    var md = Regex.Match(t, @"<tr><td>说明</td><td>(.*?)</td></tr>");
                    var mt = Regex.Match(t, @"总定位次数 / 成功 / 超时 / 其它失败</td><td>(.*?)</td>");
                    var ma = Regex.Match(t, @"到位时间 平均 / 最大 \(ms\)</td><td>(.*?)</td>");
                    var mvr = Regex.Match(t, @"VRO 实际角度 平均\|偏差\| / 最大\|偏差\| \(°\)</td><td>(.*?)</td>");
                    if (mv.Success) sb.AppendLine("结论：" + HtmlDecode(mv.Groups[1].Value));
                    if (md.Success) sb.AppendLine("说明：" + HtmlDecode(md.Groups[1].Value));
                    if (mt.Success) sb.AppendLine("总/成功/超时/其它失败：" + HtmlDecode(mt.Groups[1].Value));
                    if (ma.Success) sb.AppendLine("到位时间 平均/最大 (ms)：" + HtmlDecode(ma.Groups[1].Value));
                    if (mvr.Success) sb.AppendLine("VRO 平均|偏差|/最大|偏差| (°)：" + HtmlDecode(mvr.Groups[1].Value));
                }
                catch (Exception ex) { sb.AppendLine("读取失败：" + ex.Message); }
            }
            if (File.Exists(csv))
            {
                try
                {
                    var fi = new FileInfo(csv);
                    sb.AppendLine("CSV：" + fi.Name + "（" + fi.Length + " 字节）");
                }
                catch { }
            }
            sb.AppendLine();
            sb.AppendLine("HTML：" + html);
            sb.AppendLine("CSV：" + csv);
            txtRunInfo.Text = sb.ToString();
        }

        private void btnRefreshRuns_Click(object sender, EventArgs e)
        {
            RefreshRuns();
        }

        private static void OpenFileExternal(string path)
        {
            if (!File.Exists(path)) return;
            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); } catch { }
        }

        private void btnOpenReport_Click(object sender, EventArgs e)
        {
            string b = SelectedRunBase();
            if (b.Length == 0) { MessageBox.Show(this, "先选一条记录。", "报告", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            OpenFileExternal(Path.Combine(ReportWriter.RunsDir, b + ".html"));
        }

        private void btnOpenCsv_Click(object sender, EventArgs e)
        {
            string b = SelectedRunBase();
            if (b.Length == 0) { MessageBox.Show(this, "先选一条记录。", "明细", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            OpenFileExternal(Path.Combine(ReportWriter.RunsDir, b + ".csv"));
        }

        private void btnOpenRunsFolder_Click(object sender, EventArgs e)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", "\"" + ReportWriter.RunsDir + "\"") { UseShellExecute = true }); } catch { }
        }

        // ============================ 配置读取页 ============================

        private void btnSgBrowse_Click(object sender, EventArgs e)
        {
            using (var d = new OpenFileDialog())
            {
                d.Title = "选择 StationGlobals.ini";
                d.Filter = "TestStand 全局(*.ini)|*.ini|所有文件|*.*";
                try { string cur = (txtSgPath.Text ?? "").Trim(); if (cur.Length > 0 && Directory.Exists(Path.GetDirectoryName(cur))) d.InitialDirectory = Path.GetDirectoryName(cur); } catch { }
                if (d.ShowDialog(this) == DialogResult.OK) txtSgPath.Text = d.FileName;
            }
        }

        private void btnXmlBrowse_Click(object sender, EventArgs e)
        {
            using (var d = new OpenFileDialog())
            {
                d.Title = "选择 StationSettings.xml";
                d.Filter = "站点设置(*.xml)|*.xml|所有文件|*.*";
                try { string cur = (txtXmlPath.Text ?? "").Trim(); if (cur.Length > 0 && Directory.Exists(Path.GetDirectoryName(cur))) d.InitialDirectory = Path.GetDirectoryName(cur); } catch { }
                if (d.ShowDialog(this) == DialogResult.OK) txtXmlPath.Text = d.FileName;
            }
        }

        private void btnAutoFind_Click(object sender, EventArgs e)
        {
            string sg = TestStandConfigReader.FindFirstExisting(TestStandConfigReader.StationGlobalsCandidates);
            string xml = TestStandConfigReader.FindFirstExisting(TestStandConfigReader.SettingsXmlCandidates);
            if (sg.Length > 0) txtSgPath.Text = sg;
            if (xml.Length > 0) txtXmlPath.Text = xml;
            Log.Info("CFG", "自动查找站配置文件：StationGlobals.ini=" + (sg.Length > 0 ? sg : "未找到") + "，StationSettings.xml=" + (xml.Length > 0 ? xml : "未找到"));
            lblImportState.Text = "状态：自动查找完成（StationGlobals.ini " + (sg.Length > 0 ? "找到" : "未找到") + "，StationSettings.xml " + (xml.Length > 0 ? "找到" : "未找到") + "）";
        }

        private static void SelectOrAdd(ComboBox cb, string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            if (!cb.Items.Contains(value)) cb.Items.Add(value);
            cb.SelectedItem = value;
        }

        private void btnImportRead_Click(object sender, EventArgs e)
        {
            string sgPath = (txtSgPath.Text ?? "").Trim();
            string xmlPath = (txtXmlPath.Text ?? "").Trim();
            Log.Info("CFG", "读取站配置：StationGlobals.ini=" + sgPath + "，StationSettings.xml=" + xmlPath);
            ImportedSettings sg = TestStandConfigReader.ReadStationGlobals(sgPath);
            ImportedSettings xml = TestStandConfigReader.ReadSettingsXml(xmlPath);
            var sb = new StringBuilder();
            sb.AppendLine("======== StationGlobals.ini ========");
            sb.Append(sg.Describe());
            sb.AppendLine();
            sb.AppendLine("======== StationSettings.xml ========");
            sb.Append(xml.Describe());
            sb.AppendLine();
            sb.AppendLine("======== 填入结果 ========");

            // VXM 串口
            if (!string.IsNullOrEmpty(xml.VmxPort))
            {
                SelectOrAdd(cmbPort, xml.VmxPort);
                sb.AppendLine("VXM 串口 ← " + xml.VmxPort);
            }
            // 电机参数
            if (xml.MotorType.HasValue) { SetNud(nudMotorType, xml.MotorType.Value); sb.AppendLine("MotorType ← " + xml.MotorType.Value); }
            if (xml.Acceleration.HasValue) { SetNud(nudAccel, xml.Acceleration.Value); SetNud(nudDynAccel, xml.Acceleration.Value); sb.AppendLine("加速度 ← " + xml.Acceleration.Value); }
            if (xml.Speed.HasValue) { SetNud(nudSpeed, xml.Speed.Value); SetNud(nudDynSpeed, xml.Speed.Value); sb.AppendLine("运行速度 ← " + xml.Speed.Value); }
            if (xml.HomeSpeed.HasValue) { SetNud(nudHomeSpeed, xml.HomeSpeed.Value); sb.AppendLine("回零速度 ← " + xml.HomeSpeed.Value); }
            if (xml.HomeSteps.HasValue) { SetNud(nudHomeSteps, xml.HomeSteps.Value); sb.AppendLine("Home 步数 ← " + xml.HomeSteps.Value); }
            if (xml.IncrementalForHome.HasValue) { SetNud(nudIncr, xml.IncrementalForHome.Value); sb.AppendLine("回零中间步数 ← " + xml.IncrementalForHome.Value); }
            if (xml.LimitSwitch.HasValue) { int[] lims = new int[] { -2, 2, -1, 1, 0 }; int li = Array.IndexOf(lims, xml.LimitSwitch.Value); if (li >= 0) { cmbLimit.SelectedIndex = li; sb.AppendLine("限位模式 ← " + xml.LimitSwitch.Value); } }
            if (!string.IsNullOrEmpty(xml.Unit) && !xml.Unit.Equals("Steps", StringComparison.OrdinalIgnoreCase))
                sb.AppendLine("注意：Unit=" + xml.Unit + "，本工具按原站程序口径仍用「步/度」换算");

            // VRO：优先 StationGlobals（原站 iVROComPort=13），其次 xml 的 VROSetup
            string vroPort = !string.IsNullOrEmpty(sg.VroPort) ? sg.VroPort : xml.VroPort;
            if (!string.IsNullOrEmpty(vroPort))
            {
                SelectOrAdd(cmbVroPort, vroPort);
                sb.AppendLine("VRO 串口 ← " + vroPort);
                bool en = sg.HasVelmexEncoder == true || xml.UseVro == true || !string.IsNullOrEmpty(sg.VroPort);
                chkVro.Checked = en;
                if (en) ApplyVroControls();
                sb.AppendLine("VRO 对照 ← " + (en ? "已启用" : "未启用"));
            }
            if (sg.VroBaud.HasValue)
            {
                string b = sg.VroBaud.Value.ToString(CultureInfo.InvariantCulture);
                if (!cmbVroBaud.Items.Contains(b)) cmbVroBaud.Items.Add(b);
                cmbVroBaud.Text = b;
                sb.AppendLine("VRO 波特率 ← " + b);
            }
            sb.AppendLine();
            sb.AppendLine("已填入界面。请到「连接与参数」页核对后点「保存参数」写盘。");
            txtImportResult.Text = sb.ToString();
            Log.Info("CFG", "站配置读取结果：VXM=" + cmbPort.Text + "，VRO=" + cmbVroPort.Text + "（" + (chkVro.Checked ? "启用" : "未启用") + "），MotorType=" + nudMotorType.Value
                + "，加速度=" + nudAccel.Value + "，速度=" + nudSpeed.Value + "，回零速度=" + nudHomeSpeed.Value + "，Home=" + nudHomeSteps.Value + "，中间=" + nudIncr.Value
                + "，限位=" + (cmbLimit.SelectedItem == null ? "" : cmbLimit.SelectedItem.ToString()));
            Log.Info("CFG", "站配置读取明细：" + sb.ToString().Replace("========", "").Trim());
            lblImportState.Text = "状态：已读取并填入（记得在「连接与参数」页点「保存参数」）";
            lblImportState.ForeColor = Color.ForestGreen;
        }

        // ============================ 日志页 ============================

        private string SelectedLogFile()
        {
            object o = lstLogFiles.SelectedItem;
            return o == null ? "" : o.ToString();
        }

        private void RefreshLogFiles(bool forceReload)
        {
            string keep = SelectedLogFile();
            lstLogFiles.BeginUpdate();
            lstLogFiles.Items.Clear();
            string[] files = Log.ListFiles();
            foreach (var f in files) lstLogFiles.Items.Add(Path.GetFileName(f));
            lstLogFiles.EndUpdate();
            if (lstLogFiles.Items.Count == 0)
            {
                rtbLogView.Text = "还没有日志文件。日志目录：" + Log.Dir;
                _logViewFile = ""; _logViewLen = -1;
                return;
            }
            int idx = 0;
            if (!string.IsNullOrEmpty(keep))
            {
                int k = lstLogFiles.Items.IndexOf(keep);
                if (k >= 0) idx = k;
            }
            lstLogFiles.SelectedIndex = idx;
            LoadSelectedLog(forceReload);
        }

        private void LoadSelectedLog(bool force)
        {
            string name = SelectedLogFile();
            if (name.Length == 0) return;
            string path = Path.Combine(Log.Dir, name);
            long len = -1;
            try { var fi = new FileInfo(path); if (fi.Exists) len = fi.Length; } catch { }
            if (!force && path == _logViewFile && len == _logViewLen) return;
            bool trunc;
            string text = Log.ReadTail(path, 300000, out trunc);
            rtbLogView.Text = (trunc ? "（文件较大，仅显示最后部分；完整文件：" + path + "）" + Environment.NewLine + Environment.NewLine : "") + text;
            rtbLogView.SelectionStart = rtbLogView.TextLength;
            rtbLogView.ScrollToCaret();
            _logViewFile = path;
            _logViewLen = len;
        }

        private void lstLogFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedLog(true);
        }

        private void btnLogRefresh_Click(object sender, EventArgs e)
        {
            RefreshLogFiles(true);
        }

        private void btnOpenLogFolder_Click(object sender, EventArgs e)
        {
            try
            {
                string d = Log.EnsureDir();
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + d + "\"") { UseShellExecute = true });
            }
            catch (Exception ex) { Log.Warn("APP", "打开日志目录失败：" + ex.Message); }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool onLog = tabMain.SelectedTab == tabLog;
            if (timerLog != null) timerLog.Enabled = onLog;
            if (onLog) RefreshLogFiles(false);
        }

        private void timerLog_Tick(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab != tabLog) { if (timerLog != null) timerLog.Enabled = false; return; }
            string name = SelectedLogFile();
            string cur = Path.GetFileName(Log.CurrentFile);
            if (name.Length > 0 && string.Equals(name, cur, StringComparison.OrdinalIgnoreCase))
                LoadSelectedLog(false);
        }

        // ============================ 自检（--smoke 用） ============================

        /// <summary>几何自检：所有可见子控件不得越出父容器，同父可见兄弟不得重叠。</summary>
        public List<string> GeometryCheck()
        {
            var issues = new List<string>();
            CheckGeometryRecursive(this, issues);
            return issues;
        }

        private static void CheckGeometryRecursive(Control parent, List<string> issues)
        {
            var kids = new List<Control>();
            foreach (Control c in parent.Controls)
            {
                if (c.Visible && c.Width > 0 && c.Height > 0) kids.Add(c);
            }
            foreach (var c in kids)
            {
                if (c.Left < 0 || c.Top < 0 || c.Right > parent.ClientSize.Width || c.Bottom > parent.ClientSize.Height)
                {
                    issues.Add("越界: " + parent.Name + " / " + c.Name + " bounds=" + c.Bounds + " parentSize=" + parent.ClientSize);
                }
            }
            for (int i = 0; i < kids.Count; i++)
            {
                for (int j = i + 1; j < kids.Count; j++)
                {
                    if (kids[i].Bounds.IntersectsWith(kids[j].Bounds))
                    {
                        issues.Add("重叠: " + parent.Name + " / " + kids[i].Name + kids[i].Bounds + " vs " + kids[j].Name + kids[j].Bounds);
                    }
                }
            }
            foreach (var c in kids)
            {
                if (c.HasChildren) CheckGeometryRecursive(c, issues);
            }
        }

        public void SelectTabIndex(int idx)
        {
            if (idx >= 0 && idx < tabMain.TabPages.Count)
            {
                tabMain.SelectedIndex = idx;
                tabMain.TabPages[idx].PerformLayout();
            }
        }

        public int TabCount { get { return tabMain.TabPages.Count; } }

        public void SmokeImport(string sgPath, string xmlPath)
        {
            txtSgPath.Text = sgPath;
            txtXmlPath.Text = xmlPath;
            btnImportRead_Click(this, EventArgs.Empty);
        }

        public void SmokeStationPreset()
        {
            btnStation_Click(this, EventArgs.Empty);
        }

        public string SmokeStateSummary()
        {
            return "VXM=" + cmbPort.Text + " VRO=" + cmbVroPort.Text + " VROen=" + chkVro.Checked
                + " MotorType=" + nudMotorType.Value + " Accel=" + nudAccel.Value + " Speed=" + nudSpeed.Value
                + " HomeSpeed=" + nudHomeSpeed.Value + " HomeSteps=" + nudHomeSteps.Value + " Incr=" + nudIncr.Value
                + " VroBaud=" + cmbVroBaud.Text + " ImportState=" + lblImportState.Text;
        }

        public void PopulateDemoForShot()
        {
            // 让稳定性页/报告页截图时有真实感的数据（只在 --smoke 使用）
            var pts = new List<MoveResult>();
            double[] angs = new double[] { 0, -65, 90, 0 };
            var rnd = new Random(7);
            for (int r = 1; r <= 3; r++)
            {
                for (int i = 0; i < angs.Length; i++)
                {
                    double ang = angs[i];
                    var p = new MoveResult();
                    p.Round = r; p.Index = i + 1; p.TargetDeg = ang; p.TargetSteps = _cfg.DegToSteps(ang);
                    p.Completed = true; p.ElapsedMs = 480 + rnd.Next(0, 160);
                    p.BackSteps = p.TargetSteps; p.BackDeg = ang; p.BackErrDeg = 0;
                    p.HasVro = true; p.VroDeg = ang + (rnd.NextDouble() - 0.5) * 0.6; p.VroErrDeg = p.VroDeg - ang; p.VroCounts = (int)Math.Round(p.VroDeg * 40);
                    p.OutOfTol = Math.Abs(p.VroErrDeg) > 2.0;
                    pts.Add(p);
                }
            }
            lock (_ptsLock) { _lastPoints = pts; }
            var st = RunStats.Compute(pts, true, 2.0);
            lblStats.Text = BuildStatsText(st, true, 2.0);
            lblVerdict.Text = st.VerdictText;
            lblVerdict.ForeColor = st.Pass ? Color.ForestGreen : Color.Firebrick;
            lblProgress.Text = "第 3 / 3 轮 · 第 4 / 4 点";
            progressBar1.Maximum = pts.Count; progressBar1.Value = pts.Count;
            pnlChart.Invalidate();
        }
    }
}
