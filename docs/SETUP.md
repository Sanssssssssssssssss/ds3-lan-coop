[首页](../README.md) · [English](SETUP.en.md) · [测试记录](TESTS.md)

# 两台电脑玩《黑暗之魂 3》

[准备文件](#files) · [房主](#host) · [队友](#guest) · [首次联机](#play) · [排错](#fix) · [卸载](#restore)

<a id="files"></a>
## 两台电脑都要准备

各自用拥有游戏的 Steam 账号启动一次原版。标题画面应显示应用版本 **1.15.2**，规则 **1.35**。退出后备份各自的存档。使用 Windows x64 和 .NET Framework 4.8。

1. 下载 [DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe)，放进游戏目录以外的新文件夹，例如 `D:\DS3LAN`。装齐两部 DLC 的副本约占 26.7 GB，建议预留 28 GB。推荐用 NTFS 或 exFAT。
2. 到 [Nexus Mods](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) 手动下载《黑暗之魂 3》无缝联机 0.1.1。保留原始 ZIP，和工具放在一起。原包可能需要登录 Nexus Mods 下载。
3. 打开工具。游戏栏显示的路径太长时，鼠标停在上面可以看到全文。没找到游戏就点「选择游戏」。在 Steam 库右键游戏，选「管理 → 浏览本地文件」，打开 `Game`，选 `DarkSoulsIII.exe`。
4. 核对无缝 ZIP。工具自动选择同目录中唯一一个文件名含 `Seamless` 的 ZIP。若有多个候选，直接把要用的 ZIP 拖进去。手动选择的文件会优先校验。

程序未签名。在下载目录打开 PowerShell，运行 `Get-FileHash .\DS3LAN.exe -Algorithm SHA256`，结果应和该版本的 [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS) 对应。完整工具包另附中英文说明，任选一种下载即可。

<a id="host"></a>
## 房主 A

同一局域网，保留「同一局域网」。住在不同地方，请先按下面的[异地步骤](#tailscale)填地址。只有两个人都拥有并装好两部 DLC 时才勾选。其余情况都留空，使用基础版。

点「安装联机版」。工具先校验联机组件，再复制游戏，复制时逐个比对文件内容。安装成功后会出现「定位邀请文件」。**只把 `Invite.ds3lan` 私发给这位队友。** 里面有房间密码、玩家编号、测试标识和选填的网络地址，无需分享整个目录。

<img src="assets/host-zh.png" width="580" alt="房主选择同一局域网">

<a id="guest"></a>
## 队友 B

把 `Invite.ds3lan` 拖进自己的 DS3 LAN 窗口。工具会切到「队友 B」，从邀请读取连接方式和房间密码。按提示核对 DLC，确认自己的游戏路径和无缝 ZIP，点「安装联机版」。

<img src="assets/guest-zh.png" width="580" alt="拖入邀请后会显示房主的 DLC 选择">

一份邀请对应两位玩家。不要把 B 的邀请或整个游戏副本交给第三个人，重复的身份可能导致房间异常。

<a id="play"></a>
## 第一次联机

1. **先测连接。** 两人都退出游戏，约好一起点「测试连接」。测试程序会在独立的测试房里等约 45 秒。两端都显示双向确认后再开游戏。测试只验证当前的房间发现和消息传递。
2. **看标题。** 两人各自登录 Steam，点「启动游戏」。标题画面要有 `Seamless Co-op v0.1.1`。只有原版「登录」时先[检查入口](#fix)。
3. **拿吊坠。** 分别载入各自角色。新角色先在灰烬墓地的第一个篝火休息，再打开背包。
4. **进同一个世界。** A 用紫色「结晶吊坠」（Crystalline Pendant），B 等几秒再用灰色「石质吊坠」（Stone Pendant）。到同一篝火旁，两人轮流移动，看对方画面是否同步。
5. **离开。** 用锈蚀吊坠断开，再从游戏菜单保存退出。默认关闭入侵、开启客机进度同步。下次打开原来的 DS3 LAN，点「启动游戏」即可。

<a id="tailscale"></a>
## 异地联机和指定地址

两台电脑都装好 [Tailscale](https://tailscale.com/download)，确认双方设备在各自的客户端中互相可见。房主选「指定 IPv4 地址 / Tailscale」。左边填 A 的 Tailscale IPv4，右边填 B 的。只填四段数字。两人无需交换 Steam 登录信息或 Tailscale 登录凭据。

同一局域网内广播不可达时，也可以在这个模式里填写两台电脑的局域网地址。不要混填 Tailscale 与 Wi-Fi 地址。局域网库使用 A 的 `47584` 和 B 的 `47585` 端口。无需把这些端口映射到公网。

如果选了指定地址，请保持地址稳定。当前版本会比对邀请和地址文件，手工改一边会导致校验失败。地址变化时先尝试恢复原来的网络。若必须另建队伍，请先保留旧目录和存档。新队伍不保证能读到旧角色。

<a id="local"></a>
## 一台电脑自测

房主选「本机双开测试」，安装 A。切换到「队友 B」，工具会填入 A 的本机邀请。按相同的 DLC 选择安装 B。建议为两个副本预留 56 GB。两套文件用回环地址和不同的身份、端口、存档后缀。

点一次「测试连接」会启动两个短时测试进程。成功表示本机能通过这组联机组件创建房间、确认对方身份并交换消息。这个模式不提供分屏、独立手柄映射或跨设备验证。游戏本身是否允许两个窗口同时运行仍需实测。

<a id="offline"></a>
## 离线准备组件

默认从 GitHub 和 GitLab 获取缺少的组件，合计约 20 MB。如果下载失败，点「离线目录」，按下表放文件。放齐后取消勾选「下载缺少的联机组件」。

| 来源 | 相对 DS3LAN.exe 的位置 |
| --- | --- |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | `parts\Seamless.zip` |
| [Bridge · steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) | `parts\Bridge\steam_api64.dll` |
| [Bridge · steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | `parts\Bridge\steamclient64.dll` |
| [Goldberg · build 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | `parts\Goldberg.zip` |

工具按 [SHA-256 清单](../parts.csv)识别文件。Goldberg 的原始 ZIP 里也有同名 DLL，保留压缩包即可。无缝简体中文文本缺失时使用英文。离线准备指的是安装阶段，原版游戏启动仍需要 Steam。

<a id="fix"></a>
## 常见问题

| 现象 | 检查顺序 |
| --- | --- |
| 找不到游戏或校验不符 | 选原版的 Game 目录。检查报错中的文件和 DLC。若原版改过，先备份，再使用 Steam 的「验证游戏文件的完整性」。本工具只识别[已测的文件版本](../templates/game-1.15.2.csv) |
| 组件缺失或版本不符 | 无缝 ZIP 应为 0.1.1 完整包。重新选择正确文件，移走 `parts` 中损坏的 ZIP。其他组件见[离线准备](#offline) |
| 安装取消或磁盘空间不足 | 关闭游戏，检查工具所在盘可用空间。取消时会清理本次临时目录。如果上次断电留下 `Stage-…`，先确认程序已退出，再核对该目录是否为未完成副本 |
| 看不到「安装联机版」 | 已经有对应的 `Lan-A` 或 `Lan-B`。先点「检查文件」。准备加入其他队伍时把工具放进新文件夹 |
| 测试连接时找不到对方 | 确认一个选 A，另一个选 B，而且 B 收到的是这次的邀请。两人都退出游戏，重新同时点测试。检查访客 Wi-Fi 隔离和防火墙的专用网络权限 |
| 测试通过，游戏里只有普通标题 | 使用 DS3 LAN 的「启动游戏」，或副本中的 `ds3sc_launcher.exe`。检查电脑已登录 Steam，确认两边无缝版本一致 |
| 两人都有无缝标记，却搜不到房 | 点「检查文件」。确认房主用了结晶吊坠，队友用了石质吊坠。测试房和游戏房各自独立。重新进入游戏后仍需开房 |
| 看不到原角色 | 使用原来的 A 或 B 目录，核对档案和备份。重建队伍、交换角色、覆盖 `LANProfile` 都可能使游戏读取其他身份 |

反馈时请写工具版本、连接模式、在哪一步停下以及完整报错。请遮住实际路径、地址和账号。不要上传邀请、存档或整个配置目录。

<a id="restore"></a>
## 备份、升级与卸载

游戏目录和存档分开保存。联机档位于 Windows 的 `%APPDATA%\DarkSoulsIII` 账号子目录，A 的后缀是 `.p1a`，B 是 `.p2b`。首次进游戏前和切换队伍前都应备份。请勿改名成 `.sl2` 带回官方联机。

```text
DS3LAN.exe
Lan-A/
  Invite.ds3lan       房主私发给队友
  Profile.ds3lan      本机配对记录
  Game/
    ds3sc_launcher.exe
    LANProfile/
    SeamlessCoop/
    steam_settings/
Lan-B/                队友使用的目录
  Profile.ds3lan
  Game/
```

工具始终建立独立副本。正常取消或校验失败时，安装到一半的文件只在本次临时目录内。原版目录可直接从 Steam 启动。升级时先备份 DS3LAN.exe 及原来的角色目录，再把工具放回同一位置。卸载前先退出游戏、备份存档和完整角色目录，确认备份可用再移走工具和对应副本。
