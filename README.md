# DS3 LAN

[English](README.en.md) · [安装与排错](docs/SETUP.md) · [测试记录](docs/TESTS.md) · [手机和电脑联机请用 GameHub 版](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop)

给两台 Windows 电脑用的《黑暗之魂 3》无缝联机安装器。两人各装一份，房主发一个 `Invite.ds3lan` 文件，队友拖进窗口即可配对。

**[下载 DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe)**　[下载无缝联机 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files)　[SHA-256](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS)

游戏启动时仍需要登录 Steam 验证所有权。两台电脑通过局域网找房，异地可以用 Tailscale。适配 Steam 版 **1.15.2**，规则 **1.35**。

## 第一次安装

两人各准备一个空文件夹，放入 `DS3LAN.exe` 和无缝联机的原始 ZIP。每台电脑建议预留 28 GB。打开工具，确认识别到的游戏路径正确。

1. **房主 A**　同一局域网直接点「安装联机版」。两人都有两部 DLC 才勾选。安装完成后点「定位邀请文件」，把 `Invite.ds3lan` 私发给队友。
2. **队友 B**　把邀请拖进工具，确认 DLC 与房主一致，点「安装联机版」。
3. **两人**　游戏关闭时同时点「测试连接」。成功后各自点「启动游戏」，核对标题上的 `Seamless Co-op v0.1.1`。

<img src="docs/assets/host-zh.png" width="580" alt="房主界面，使用同一局域网，已识别游戏和无缝 ZIP">

新角色先在灰烬墓地的第一个篝火休息。房主用**紫色结晶吊坠**开房，队友用**灰色石质吊坠**加入。下次打开同一份工具，直接启动。

## 已有角色

保留原来的 `Lan-A` 或 `Lan-B` 目录和各自的存档。A 使用 `.p1a`，B 使用 `.p2b`。重新安装到空目录可能让你看不到旧角色。邀请文件含房间密码，只发给这位队友。

[异地联机](docs/SETUP.md#tailscale) · [离线安装](docs/SETUP.md#offline) · [本机自测](docs/SETUP.md#local) · [故障排查](docs/SETUP.md#fix) · [恢复原版](docs/SETUP.md#restore)

## 验证范围

已在一台 Windows 电脑上安装两份独立副本，验证测试房间的创建、搜索、加入和双向消息。游戏角色同场和两台实体电脑跨网联机仍待验证。程序未签名。

[编译与验证](https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/main/CONTRIBUTING.md) · [更新记录](CHANGELOG.md) · [组件来源](THIRD_PARTY.md) · [MIT](LICENSE)
