using System;
using System.IO;
using System.Text.Json;

namespace VelmexTableTester
{
    /// <summary>工具配置（config.json，程序目录）。所有换算/速度/超时参数都可改。</summary>
    public class AppConfig
    {
        // --- 串口 ---
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;

        // --- 转台/电机 ---
        public double StepsPerDeg { get; set; } = 40.0;     // 原站：-40 步/度（0.025°/步）
        public int DirSign { get; set; } = -1;              // -40×角度 → DirSign=-1
        public int MotorId { get; set; } = 1;
        public int MotorType { get; set; } = 4;             // 原站 Motor1 = 4 (B4836TS)
        public int Acceleration { get; set; } = 40;
        public int Speed { get; set; } = 6000;
        public int HomeSpeed { get; set; } = 800;
        public int HomeSteps { get; set; } = 3309;          // 现场两份配置 3309 / 3350
        public int IncrementalForHome { get; set; } = 1200;
        public int LimitMode { get; set; } = -2;            // DisabledNO = -2
        public int MoveTimeoutSec { get; set; } = 30;
        public int HomeTimeoutSec { get; set; } = 60;
        /// <summary>回零完成后自动恢复运行速度/加速度（原站 InitTestBox→SetSpeed(6000) 的做法）。</summary>
        public bool RestoreAfterHome { get; set; } = true;

        // --- 稳定性测试默认方案 ---
        public string Angles { get; set; } = "0,-65,90,0";
        public int Rounds { get; set; } = 50;
        public int DwellMs { get; set; } = 300;

        // --- VRO（可选）---
        public bool VroEnabled { get; set; } = false;
        public string VroPort { get; set; } = "";
        public int VroBaudRate { get; set; } = 9600;
        public double VroCountsPerDeg { get; set; } = 40.0; // 原站：40 counts/度
        public double VroTolDeg { get; set; } = 2.0;        // 原站 ±2°

        public static string ConfigPath
        {
            get { return Path.Combine(AppContext.BaseDirectory, "config.json"); }
        }

        public static AppConfig Load()
        {
            return LoadFrom(ConfigPath);
        }

        public static AppConfig LoadFrom(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var cfg = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(path));
                    if (cfg != null)
                    {
                        if (cfg.BaudRate <= 0) cfg.BaudRate = 9600;
                        if (cfg.StepsPerDeg <= 0) cfg.StepsPerDeg = 40.0;
                        if (cfg.DirSign != 1) cfg.DirSign = -1;
                        if (cfg.MotorId < 1 || cfg.MotorId > 4) cfg.MotorId = 1;
                        return cfg;
                    }
                }
            }
            catch { }
            return new AppConfig();
        }

        public void Save()
        {
            SaveTo(ConfigPath);
        }

        public void SaveTo(string path)
        {
            File.WriteAllText(path, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }

        /// <summary>原测试站实测设置：VXM COM1、VRO COM13/9600、MotorType 4、A40、S6000/800、Home 3309、中间 1200。</summary>
        public static AppConfig StationPreset()
        {
            var c = new AppConfig();
            c.PortName = "COM1";
            c.BaudRate = 9600;
            c.VroEnabled = true;
            c.VroPort = "COM13";
            c.VroBaudRate = 9600;
            c.VroCountsPerDeg = 40.0;
            c.VroTolDeg = 2.0;
            return c;
        }

        /// <summary>角度 → 步数（四舍五入）。默认 DirSign=-1, StepsPerDeg=40 → -40×deg。</summary>
        public int DegToSteps(double deg)
        {
            return (int)Math.Round(DirSign * StepsPerDeg * deg);
        }

        /// <summary>步数 → 角度。</summary>
        public double StepsToDeg(int steps)
        {
            return steps / (DirSign * StepsPerDeg);
        }

        public bool Validate(out string err)
        {
            err = "";
            if (StepsPerDeg <= 0) { err = "步/度 必须大于 0"; return false; }
            if (Speed < 1 || Speed > 6000) { err = "运行速度必须在 1~6000 步/秒"; return false; }
            if (HomeSpeed < 1 || HomeSpeed > 6000) { err = "回零速度必须在 1~6000 步/秒"; return false; }
            if (Acceleration < 1 || Acceleration > 127) { err = "加速度必须在 1~127"; return false; }
            if (MotorType < 0 || MotorType > 6) { err = "MotorType 必须在 0~6"; return false; }
            if (Math.Abs(HomeSteps) > 8388607) { err = "Home 步数超范围（±8388607）"; return false; }
            return true;
        }
    }
}
