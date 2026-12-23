# 蒜头头头 FOV 解锁器 V1.0.0

[English](README.md) · [ODDBA 原帖](https://sns.oddba.cn/article/3xyvFbX6ssQ) · [下载页面](https://github.com/suantoutoutou/dasuantou-FOVUnlocker/releases)

![封面](assets/cover.png)

适用于 SPT 5.0.0 IL2CPP 的非官方客户端 Mod，将原生垂直 FOV 滑块范围从 50～75 扩展至 50～150，支持战局内实时调整。插件不主动修改 ADS、瞄具、灵敏度或相机方法，不修改服务端数据库或存档，无额外联网或遥测逻辑。

## 安装与卸载
退出游戏，备份 Game.ini 与旧插件。下载 Releases 中的玩家 ZIP（不是自动生成的源码包），将 BepInEx 文件夹解压至 SPT 游戏根目录，启动游戏后在原生设置中调整视野。卸载前将 FOV 调回 75 并保存，退出后仅删除 `BepInEx/plugins/Dasuantou.FOVUnlocker` 文件夹（大小写可能不同）。如已生成配置文件，可修改 `BepInEx/config/com.dasuantou.fovunlocker.cfg` 中 `[Test]` 的 EnableV2、MaximumFov（75～150），修改后重启。

## 测试与限制
v0.2.1 开发版在 SPT 5.0.0 (6f2bdd)、EFT 1.3.5.1.48982、已安装 Fika 3.0.0 的单人战局中验证了 50、95、150。v1.0.0 发布 DLL 仅更新版本信息，未重新编译；此处尚无最终版实机复测确认。多人联机、Headless、未安装 Fika 的纯净 SPT、全部瞄具、重启后设置保存及其他版本均未完整验证。高 FOV 会造成明显透视拉伸，请勿同时使用冲突的 FOV Mod。仅用于独立 SPT 离线或经同伴同意的私人 PvE，勿用于官方线上客户端。

## 源码编译
需要 .NET 10 SDK 和本地兼容 SPT 安装生成的 interop 程序集。运行 Build.bat 并输入自己的游戏根目录，或参考英文 README 中的 dotnet 命令。源码不包含游戏 DLL。此次整理未修改 Plugin.cs 功能代码，仅清理编译路径默认值；重新编译不保证与发布 DLL 字节完全一致。

## 安全与反馈
[最终发布 ZIP 的 VirusTotal 报告（提交时 0/67）](https://www.virustotal.com/gui/file/b0cd47b1bb0516f3d320df5cc8b9c8c36af1da7a19d00e374b43357a1924bf84)。零检出并非绝对安全保证。

DLL SHA256: `3cecf3bd4b3184d873891d177e24c6b48d15bd5b13e5eb41f174ab5ec4213105`

欢迎在 Issues 反馈问题，附游戏版本、Mod 列表及 FOVTEST 日志（请先删除个人信息）。

开发及实机测试：蒜头头头（suantoutoutou）。代码辅助：ChatGPT。
