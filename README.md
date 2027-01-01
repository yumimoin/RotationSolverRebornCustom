# RotationSolverRebornCustom
基于 Rotation Solver Reborn 的个人修改版，上传此版本仅方便个人更新使用，正常情况下请勿使用此版本（除非你真的很需要这版本里某个功能）。

## 橙月订阅

将下面的地址添加到自定义插件仓库，刷新后选择作者含 yumimoin 的 Rotation Solver Reborn。

```text
https://raw.githubusercontent.com/yumimoin/RotationSolverRebornCustom/main/pluginmaster.json
```

为兼容原版 AutoDuty，本项目沿用内部名 `RotationSolver`。安装前请先停用同名开发插件并移除其加载路径，避免与其他来源的 RSR 同时加载。使用 `/rsr` 或 `/rotation` 打开设置。

## 为什么有两个版本号？

GitHub 和插件界面显示 **`7.5.8.13c`**。数字部分沿用上游 RSR 的版本号 `7.5.8.13`，方便对照原版源码和更新记录。小写 `c` 取自 Custom，表示这是基于该版本的个人修改版。

橙月安装器显示 **`7.5.8.15`**。橙月用 `System.Version` 解析和比较版本号，无法识别末尾的字母 `c`。由于本仓库上一版已使用 `7.5.8.14`，本次将内部版本号递增到 `7.5.8.15`，让已安装上一版的用户也能收到更新。

这两个编号对应同一个安装包。查看更新记录时请以 GitHub 标签 `7.5.8.13c` 为准。

## 修改内容

2027-01-01，yumimoin 基于 [上游 7.5.8.13](https://github.com/FFXIV-CombatReborn/RotationSolverReborn/tree/7.5.8.13) 发布 7.5.8.13c 个人修改版。感谢 The Combat Reborn Team 和原项目贡献者。修改由本仓库维护，请将相关反馈提交至本仓库。

- 增加武士彼岸花白名单和可编辑的持续伤害限制名单。
- 增加按职业设置的战斗中自动进食功能。食物效果不足 5 分钟时尝试续食。
- 补充中文界面、聊天提示和模式通知，兼容性页面改用本地链接图标。
- 沿用 RotationSolverCustom 配置。首次运行会将两份默认名单复制到橙月的 pluginConfigs/RotationSolverCustom 目录，更新时保留已存在的名单。旧安装目录中自行修改的名单请先备份并迁移到此目录。

## 从源码构建

Windows x64、.NET 10 SDK、Dalamud API 15。将 DALAMUD_HOME 指向含 Dalamud.dll 的开发依赖目录。在仓库根目录使用 PowerShell 7 执行以下命令。

```powershell
dotnet restore RotationSolver/RotationSolver.csproj --locked-mode
dotnet build RotationSolver/RotationSolver.csproj -c Release --no-restore
./package.ps1 7.5.8.13c
```

发布新版本时递增项目中的 Version，将 InformationalVersion 设为发布标签，并同步更新插件简介。工作流校验 API 与版本后发布安装包，并更新 main 分支的订阅清单。首次发布使用本地 API 15 构建的安装包。

## 许可

保留原项目的 [COPYING](COPYING) 和 [COPYING.LESSER](COPYING.LESSER)。另见 [第三方组件](THIRD-PARTY.md) 和 [上游说明](UPSTREAM.md)。
