# DS3 LAN

[English](README.en.md)　[完整手册](docs/SETUP.md)　[图文指南](https://sanssssssssssssssss.github.io/ds3-lan-coop/)　[排查问题](docs/SETUP.md#fix)　[手机和电脑联机](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop)

两台 Windows 电脑玩《黑暗之魂 3》无缝联机。各自登录 Steam 启动游戏，房间通过局域网或 Tailscale 查找。两人都需要游戏 **1.15.2**，规则 **1.35**。

**[下载 DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe)**　[无缝 0.1.1 ZIP](https://www.nexusmods.com/darksouls3/mods/1895?tab=files)　[校验值](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS)

<img src="docs/assets/transfer.svg" width="100%" alt="房主 A 安装后，把 Invite.ds3lan 私发给队友 B。">

**收到邀请了？** 直接看[队友 B 的步骤](https://sanssssssssssssssss.github.io/ds3-lan-coop/?role=guest#play)。**之前一起玩过？** 打开原来的工具，选原来的 A 或 B，点「启动游戏」。[找回角色](docs/SETUP.md#returning)

## 安装前选好网络

每人把上面两个下载文件放在游戏目录外的新文件夹里，保留无缝 ZIP。工具会查找 Steam 里的游戏。每台建议预留 **28 GB**，首次运行还会下载约 20 MB 的组件。

**同一局域网**　房主 A 保留默认选项，不用填地址。

**异地**　[两人先连 Tailscale](docs/SETUP.md#tailscale)。A 选「指定 IPv4 地址 / Tailscale」，左边填 A 的地址，右边填 B 的地址。

**只有一台电脑**　[本机双开测试](docs/SETUP.md#local)需要两份副本。测试邀请只供本机使用。

## 第一次组队

1. **房主 A** 先核对 DLC。两人都已购买并装好两部 DLC 才勾选。再点「安装联机版」。安装完成后点「定位邀请文件」，只把 `Invite.ds3lan` 私发给 B。文件里有房间密码。
2. **队友 B** 把邀请拖进工具窗口。看到「队友 B」后，按提示核对 DLC，点「安装联机版」。
3. **两人** 先退出游戏，约好同时点「测试连接」。看到双向确认后，各自点「启动游戏」，检查标题上有没有 `Seamless Co-op v0.1.1`。

<details>
<summary>对照安装画面 · 同一局域网，双方都用基础版</summary>

**房主 A**

<img src="docs/assets/host-zh.png" width="560" alt="房主选择同一局域网，DLC 留空。">

**队友 B**

<img src="docs/assets/guest-zh.png" width="560" alt="邀请已读入，提示房主使用基础版。">

</details>

## 在篝火会合

新角色先在灰烬墓地的第一个篝火休息。**A** 用紫色「结晶吊坠」`Crystalline Pendant` 开房，**B** 用灰色「石质吊坠」`Stone Pendant` 加入。两人到同一处篝火，确认能看到彼此移动。

本机两个独立进程已能发现并加入测试房，双向消息通过。两台实体电脑上的角色同场和长时间游玩仍待验证。[测试记录](docs/TESTS.md)

Windows x64 · .NET Framework 4.8 · 程序未签名　[离线安装](docs/SETUP.md#offline) · [备份与卸载](docs/SETUP.md#restore) · [组件来源](THIRD_PARTY.md) · [构建](https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/main/CONTRIBUTING.md) · [更新记录](CHANGELOG.md) · [MIT](LICENSE)
