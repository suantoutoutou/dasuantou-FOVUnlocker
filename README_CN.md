# 蒜头 FOV 解锁器 1.0.1

适用于 Windows 版 SPT 5.0.0。原生垂直视野滑块可调至 50–150，战局内也可调整。建议先试 85 或 95。过大的视野会拉伸画面边缘，并让远处目标看起来更小。

## 安装

1. 退出游戏，备份 Game.ini 和旧版插件，移走 plugins 中旧版 FOV 解锁器。
2. 将玩家包内的 BepInEx 文件夹解压至包含 EscapeFromTarkov.exe 的 SPT 根目录，检查 BepInEx/plugins/Dasuantou.FOVUnlocker/Dasuantou.FOVUnlocker.dll。
3. 启动 SPT，在设置的游戏选项中调整视野。仅客户端安装，不要装入官方在线客户端。避免同时启用其他修改视野上限的插件。
4. 如需降低上限，首次启动后退出游戏，打开 BepInEx/config/com.dasuantou.fovunlocker.cfg，将 [Test] 下的 MaximumFov 改为 75 至 150 的整数，重启生效。

卸载时先将视野改回 75 并保存，退出游戏后仅删除插件目录。反馈问题时提供已去除个人信息的 FOVTEST 日志、游戏版本和模组列表。

## 版本说明

1.0.1 按 Forge 命名规范调整 BepInEx 显示名，保留原 GUID、配置路径、视野逻辑和 MIT 许可。初版在装有 Fika 3.0.0 的单人战局中验证了 50、95 和 150。多人联机和各类瞄具兼容性尚未完整验证。

开发者为蒜头头头（suantoutoutou），ChatGPT 提供代码辅助。编译步骤见 README.md。
