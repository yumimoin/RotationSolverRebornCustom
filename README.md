# RotationSolverRebornCustom
基于 Rotation Solver Reborn 的个人修改版，完全根据个人喜好开发，上传此版本仅方便个人更新使用，正常情况下请勿使用此版本（除非你真的很需要这版本里某个功能）。

## 橙月订阅

将下面的地址添加到自定义插件仓库，刷新后选择作者含 yumimoin 的 Rotation Solver Reborn。

```text
https://raw.githubusercontent.com/yumimoin/RotationSolverRebornCustom/main/pluginmaster.json
```

为兼容其他部分引用原版RSR的产检，该版本沿用内部名 `RotationSolver`。安装前请先在卫月内关闭同名插件，避免与其他来源的 RSR 同时加载。检测到原版RSR启用时，插件主界面会显示警告并无法开启循环功能。

使用 `/rsr` 或 `/rotation` 打开设置（参见原版RSR）。

## 为什么有两个版本号？

GitHub 和插件界面显示 **`7.5.8.13c`**。数字部分沿用上游 RSR 的版本号 `7.5.8.13`，方便对照原版源码和更新记录。小写 `c` 取自 Custom，表示这是基于该版本的个人修改版。

只有跟进上游 RSR 新版本时才会改变显示版本。日常更新沿用相同的显示版本，只递增橙月识别的纯数字安装版本。当前安装版本为 **`7.5.8.24`**。请通过 [GitHub Releases](https://github.com/yumimoin/RotationSolverRebornCustom/releases) 区分同一显示版本的不同安装包。

## 修改内容

2027-01-01
基于 [上游 7.5.8.13](https://github.com/FFXIV-CombatReborn/RotationSolverReborn/tree/7.5.8.13) 发布 7.5.8.13c 个人修改版，感谢 The Combat Reborn Team 和原项目贡献者。

- 增加武士彼岸花白名单和可编辑的持续伤害限制名单。
- 增加按职业设置的战斗中自动进食功能。食物效果不足 5 分钟时尝试续食。
- 补充中文界面、聊天提示和模式通知，兼容性页面改用本地链接图标。
- 沿用 RotationSolverCustom 配置。首次运行会将两份默认名单复制到橙月的 pluginConfigs/RotationSolverCustom 目录，更新时保留已存在的名单。旧安装目录中自行修改的名单请先备份并迁移到此目录。

## 许可

保留原项目的 [COPYING](COPYING) 和 [COPYING.LESSER](COPYING.LESSER)。另见 [第三方组件](THIRD-PARTY.md) 和 [上游说明](UPSTREAM.md)。
