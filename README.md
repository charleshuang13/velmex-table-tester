# Velmex 转台测试工具（VelmexTableTester）

面向 Velmex VXM 步进控制器 + 旋转台（B4836 系列，Motor 1）的独立调试 / 稳定性测试 / 报告工具。
WinForms（.NET 8，Windows x64），零第三方库（仅 `System.IO.Ports`），可直接用 Visual Studio 打开 `.sln` 拖控件。

## 界面截图

| 连接与参数 | 调试 |
|---|---|
| ![连接与参数](docs/screenshots/01-connect.png) | ![调试](docs/screenshots/02-debug.png) |

| 稳定性测试（演示数据） | 测试报告 |
|---|---|
| ![稳定性测试](docs/screenshots/03-stability.png) | ![报告](docs/screenshots/04-report.png) |

| 配置读取（TestStand 站配置） |
|---|
| ![配置读取](docs/screenshots/05-import.png) |

## 功能

六个页面：

1. **连接与参数**：串口下拉（自动枚举）+ 波特率（默认 9600 8N1）、打开/关闭并握手（`Q` → `F` → `K,C` → `V` 读控制器状态，不动电机）；
   转台参数（步/度、方向、MotorType、加速度、运行速度、回零速度、Home 步数、中间步数、限位模式、超时）保存到 `config.json`；
   「原站设置」一键填入实测参数、「恢复默认」；「通信日志」框实时显示。
2. **调试**：读位置（`X`）、回零、转绝对角度 / 相对角度、设置速度/加速度、立即停止 `K`、减速停止 `D`、原始命令；
   可选「回零完成后恢复运行速度/加速度」。
3. **稳定性测试**：角度序列（默认 `0,-65,90,0`）、轮数、每点停留、定位超时；可选 VRO 角度数显表交叉校验（允许偏差默认 ±2°）；
   进度条、实时统计、偏差曲线（自绘）、可中途停止；结束后自动在 `runs\` 生成 HTML 报告 + CSV 明细。
4. **报告**：历史测试记录列表、摘要、打开 HTML / CSV、打开 `runs` 目录。
5. **配置读取**：从 TestStand 站配置读取串口与电机参数并填入界面 ——
   `StationGlobals.ini`（VRO 串口 / 波特率 / HasVelmexEncoder）与 `StationSettings.xml`（VXM 串口、Motor1 参数），支持自动查找或手动选择。
6. **日志**：按天日志文件列表 + 只读查看（当天日志每秒自动刷新）+ 打开 `logs` 目录。

## 运行日志

所有关键动作落盘到程序目录 `logs\velmex_yyyyMMdd.log`（UTF-8，保留 30 天，启动自动清理旧文件），
同时镜像到界面「通信日志」框：

- `SYS` 启停、环境信息、未捕获异常
- `CFG` 配置加载/保存/校验、原站设置、站配置读取与导入
- `VXM` 串口全部收发（`→ 指令` / `← 返回`）、握手、超时
- `VRO` 串口打开（`@`）、清零（`<`）、读计数（`1`）
- `OP` 调试页每个动作（目标、耗时、回读、偏差、错误）
- `TEST` 测试方案、逐点一行结果、停止/异常、结束汇总
- `RPT` 报告生成路径 / 失败

格式：`yyyy-MM-dd HH:mm:ss.fff [级别] [类别] 内容`。

## 下载

- [Releases](https://github.com/charleshuang13/velmex-table-tester/releases/latest)：`VelmexTableTester_v1.1.0_win-x64.zip`（Win x64 自包含解压版，免装 .NET；解压后整个文件夹一起拷，双击 `VelmexTableTester.exe`）。

## 构建 / 发布

需要 .NET 8 SDK（Windows x64）。

```bash
# 编译（VS 打开 VelmexTableTester.sln 亦可）
dotnet build VelmexTableTester/VelmexTableTester.csproj -c Debug

# 自包含解压版（不要单文件；目标机无需装 .NET）
dotnet publish VelmexTableTester/VelmexTableTester.csproj -c Release -r win-x64 --self-contained true \
  -p:DebugType=None -p:DebugSymbols=false -o dist/VelmexTableTester
```

## 自检

```bash
VelmexTableTester.exe --self-test out.txt   # 假串口自检：换算/指令序列/报告/配置/站配置/日志，26 项
VelmexTableTester.exe --smoke <目录>         # 无头界面：6 页截图 + 几何自检（重叠/越界）
```

## 配置

程序目录下 `config.json`（首次运行自动生成，或在界面点「保存参数」写入）。
仓库里 `config.json` 不入库，字段示例见 [config.example.json](config.example.json)。
`runs\`（报告）、`logs\`（日志）也不入库。

## 协议口径

- VXM：9600 8N1；指令以逗号结尾；`R` 运行，控制器回 `^` 表示完成（超时 30 s 可配）；`X` 读 Motor1 位置（8 字符，滤 `^`）。
- 角度换算：`步数 = -40 × 角度`（40 步/度 = 0.025°/步）；0° Home、-65° 测试位、+90° 上料位。
- 回零：`C ` → `setM1M4,` → `setL1M-2,` → `A1M40,` → `S1M800,` → `I1M-0,` → `I1M1200,` → `I1M-0,` → `I1M3309,` → `IA1M-0,` → `IA1M0,` → `R`
- 转角度：`C ` → `IA1M{步数},` → `R`
- VRO（可选）：`@` 初始化、`<` 清零、`1` 读计数（到 CR）；40 计数/度；允许偏差 ±2°。
- 不接 VRO 时只能验证指令响应 / 超时 / 回读一致（VXM 的 `X` 是控制器内部计数，开环）；报告会注明「未验证实际位移」。

## 目录

```
VelmexTableTester.sln
VelmexTableTester/
  AppConfig.cs             配置模型（config.json）
  SerialLink.cs            串口封装 + 接口（便于假串口自检）
  VxmController.cs         VXM 协议（握手/回零/定位/速度/加速/读位置/停止）
  VroReader.cs             VRO 角度数显表协议
  TestStandConfigReader.cs 读 StationGlobals.ini / StationSettings.xml
  Logging.cs               全局日志（按天落盘 + 界面镜像）
  ReportWriter.cs          HTML/CSV 测试报告
  MainForm.cs / Designer.cs 主窗体（6 页）
  SelfTest.cs              --self-test 假串口自检
  Program.cs               入口（--self-test / --smoke / 正常启动）
config.example.json        配置字段示例（复制为 config.json 使用）
docs/screenshots/          README 界面截图
使用说明.md                使用说明与版本记录
```

## 说明

- 本仓库为脱敏后的公开发布版本：不含任何客户 / 产线 / 内部程序名称与现场路径，测试串口均为虚拟数据。
- 发布包一律用自包含目录（`VelmexTableTester.exe` + 依赖 dll 整目录拷贝），不要单文件 exe。
