using System;
using System.Collections.Generic;
using System.Linq;

namespace VelmexTableTester
{
    public class MoveResult
    {
        public int Round;
        public int Index;
        public double TargetDeg;
        public int TargetSteps;
        public bool Completed;      // 收到 '^'
        public bool Timeout;        // 等 '^' 超时
        public long ElapsedMs;
        public int BackSteps;
        public double BackDeg;
        public double BackErrDeg;   // 回读角度 - 目标角度
        public bool HasVro;
        public int VroCounts;
        public double VroDeg;
        public double VroErrDeg;    // VRO 角度 - 目标角度
        public bool OutOfTol;       // VRO 偏差超允许范围
        public string Note = "";
    }

    public class RunStats
    {
        public int Total;
        public int Completed;
        public int Timeouts;
        public int Failed;
        public double AvgMs;
        public long MaxMs;
        public double MaxAbsBackErrDeg;
        public bool UseVro;
        public int VroPoints;
        public int VroOutOfTol;
        public double VroAvgAbsErrDeg;
        public double VroMaxAbsErrDeg;
        public bool Pass;
        public string VerdictText = "";
        public string VerdictDetail = "";

        public static RunStats Compute(List<MoveResult> pts, bool useVro, double vroTolDeg)
        {
            var s = new RunStats();
            s.UseVro = useVro;
            s.Total = pts.Count;
            s.Completed = pts.Count(p => p.Completed);
            s.Timeouts = pts.Count(p => !p.Completed && p.Timeout);
            s.Failed = s.Total - s.Completed - s.Timeouts;
            if (s.Failed < 0) s.Failed = 0;
            var done = pts.Where(p => p.Completed).ToList();
            if (done.Count > 0)
            {
                s.AvgMs = done.Average(p => (double)p.ElapsedMs);
                s.MaxMs = done.Max(p => p.ElapsedMs);
                s.MaxAbsBackErrDeg = done.Max(p => Math.Abs(p.BackErrDeg));
            }
            var vro = pts.Where(p => p.HasVro).ToList();
            s.VroPoints = vro.Count;
            s.VroOutOfTol = vro.Count(p => p.OutOfTol);
            if (vro.Count > 0)
            {
                s.VroAvgAbsErrDeg = vro.Average(p => Math.Abs(p.VroErrDeg));
                s.VroMaxAbsErrDeg = vro.Max(p => Math.Abs(p.VroErrDeg));
            }
            bool pass = s.Total > 0 && s.Failed == 0 && s.Timeouts == 0;
            if (useVro && vro.Count > 0) pass = pass && s.VroOutOfTol == 0;
            s.Pass = pass;
            if (s.Total == 0)
            {
                s.VerdictText = "未开始";
                s.VerdictDetail = "";
            }
            else if (pass)
            {
                s.VerdictText = "通过";
                if (useVro && vro.Count > 0)
                    s.VerdictDetail = "全部定位完成；VRO 实际角度偏差未超 ±" + vroTolDeg.ToString("0.##") + "°";
                else
                    s.VerdictDetail = "全部定位完成；未接 VRO（未验证实际位移，仅验证指令响应/超时/回读一致）";
            }
            else
            {
                s.VerdictText = "不通过";
                var reasons = new List<string>();
                if (s.Timeouts > 0) reasons.Add("超时 " + s.Timeouts + " 次");
                if (s.Failed > 0) reasons.Add("失败 " + s.Failed + " 次");
                if (useVro && vro.Count > 0 && s.VroOutOfTol > 0) reasons.Add("VRO 偏差超限 " + s.VroOutOfTol + " 次");
                s.VerdictDetail = string.Join("；", reasons);
            }
            return s;
        }
    }
}
