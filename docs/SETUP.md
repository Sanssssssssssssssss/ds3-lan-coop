[DS3 LAN](../README.md) · [English](SETUP.en.md) · [测试记录](TESTS.md)

# 《黑暗之魂 3》双人联机指南

两台 Windows 电脑各装一份联机版。**房主 A 先安装，队友 B 收到 `Invite.ds3lan` 再安装。** 两人都需要登录各自的 Steam 账号启动游戏。找房走局域网，异地可用 Tailscale。

| 你现在要做什么 | 从这里开始 |
| --- | --- |
| 第一次和朋友玩 | [两人准备文件](#files) → [房主 A 发邀请](#host) → [队友 B 接受](#guest) |
| 已经装好 | [测试连接](#test) → [在篝火碰面](#play) |
| 和上次的队友继续玩 | [使用原来的配对](#returning) |
| 只有一台电脑 | [本机双开测试](#local) |
| 安装失败或找不到人 | [按报错排查](#fix) · [备份与恢复](#restore) |

<a id="files"></a>
## 两人先准备这两个文件

两人分别从自己的 Steam 库启动一次原版，确认标题画面显示 **应用版本 1.15.2、规则 1.35**。退出游戏，[备份存档](#restore)。工具需要 Windows x64 和 .NET Framework 4.8。

在游戏目录外新建一个文件夹，例如 `D:\DS3LAN`。联机副本会装在这个文件夹里。两部 DLC 都装时约占 26.7 GB，建议每台电脑在 NTFS 或 exFAT 盘上预留 **28 GB**。

| 下载 | 放在哪里 |
| --- | --- |
| [DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe) | 放进新文件夹。若下载了[带说明的工具包](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest)，先解压 |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | 在 Nexus Mods 手动下载《黑暗之魂 3》用的原始 ZIP，保留压缩包，放到 EXE 旁边 |

工具未签名。在这个文件夹打开 PowerShell，运行 `Get-FileHash .\DS3LAN.exe -Algorithm SHA256`，核对[同一版本的校验值](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS)中 `DS3LAN.exe` 那一行。

打开工具，核对两行。长路径可悬停查看。

1. **原版游戏** 应指向 Steam 库的 `Game\DarkSoulsIII.exe`。若没找到，在 Steam 库右键游戏，选「管理 → 浏览本地文件」，把 `Game` 文件夹拖入工具。
2. **Seamless Co-op 0.1.1** 应显示刚下载的 ZIP。工具会自动选择同目录中唯一一份文件名含 `Seamless` 的 ZIP。如果有多个候选，点「选择 ZIP…」手动选。

**两人先商量好 DLC。** 只有双方都拥有并安装了两部 DLC，才一起勾选。其余情况，两人都留空，安装基础版。下面两张图用的是同一局域网、基础版。

<a id="host"></a>
## 房主 A 先选网络

在「房主 A」下，**安装前**选好连接方式。邀请里会保存这次选择，安装后无法在原界面切换。

| 两台电脑的位置 | 「连接方式」怎么选 |
| --- | --- |
| 在同一局域网 | 保留「同一局域网」，不用填 IP，直接[安装并发出邀请](#invite) |
| 在不同地方 | 选「指定 IPv4 地址 / Tailscale」，按下方步骤填两端地址 |
| 同一局域网，自动搜不到房 | 也可选指定地址，填写两台电脑的局域网 IPv4。已有配对先看[排错](#fix) |

<a id="tailscale"></a>
### 异地联机

1. 两台电脑都连接 [Tailscale](https://tailscale.com/download)。确认彼此设备在线，分别在 PowerShell 运行 `tailscale ip -4` 查看本机地址。B 把自己的地址私发给 A。
2. 在 A 上运行 `tailscale ping 队友的IPv4`，将最后一项替换为 B 的实际地址。B 也用同样的方法测 A。没有收到 `pong` 时，先[排查 Tailscale 连接](https://tailscale.com/docs/reference/troubleshooting/connectivity/connect-device-failure)。收到回复后还要做下面的房间测试。
3. A 在左边填自己的 Tailscale IPv4，右边填 B 的。只填四段数字，省去端口。两端地址要不同，不能一边填 Tailscale，一边填 Wi-Fi 地址。联机期间保持 Tailscale 在线。

<a id="invite"></a>
### 安装并发出邀请

核对 DLC，点「安装联机版」。工具先检查组件，再从原版复制并校验游戏。完成后点「定位邀请文件」，把选中的 **`Lan-A\Invite.ds3lan` 私发给 B**。

<img src="assets/host-zh.png" width="580" alt="房主 A 使用同一局域网，DLC 留空，将安装到 Lan-A\Game">

邀请里有房间密码、两人的玩家编号、测试标识和选填的地址。只发给这一位队友。请把 `Profile.ds3lan` 和 `Game` 文件夹留在本机。

<a id="guest"></a>
## 队友 B 收到邀请后

1. 先在自己的电脑[准备工具、游戏和无缝 ZIP](#files)。把收到的 `Invite.ds3lan` 直接拖进 DS3 LAN 窗口。也可以选「队友 B → 选择邀请…」。
2. 窗口应切到「队友 B」，顶部显示邀请文件名。网络和密码从邀请读取。**DLC 需要自己确认**，读一下无缝 ZIP 下方的提示，按房主的选择勾选或留空。
3. 确认窗口底部显示 `Lan-B\Game`，点「安装联机版」。等按钮变为「启动游戏」，请 A 一起测试。

<img src="assets/guest-zh.png" width="580" alt="队友 B 已导入基础版邀请，DLC 留空，将安装到 Lan-B\Game">

<a id="test"></a>
## 两人一起测连接

先完全退出游戏。两人各自打开工具，确认一边选「房主 A」，另一边选「队友 B」，同时点「测试连接」。测试房间会等待约 45 秒。

**两边都看到「测试房间已有两人，已双向确认」**，说明两端已在测试房交换消息。测试结束会自动退房，进游戏后还要用吊坠开房。若只有一边成功，请[核对邀请和网络](#fix)。

<img src="assets/ready-zh.png" width="580" alt="安装完成后，房主 A 可以定位邀请文件、测试连接或启动游戏。">

<a id="play"></a>
## 在篝火碰面

1. 两人都登录 Steam，在 DS3 LAN 里点「启动游戏」。各自确认标题画面有 **`Seamless Co-op v0.1.1`**，再载入各自的角色。
2. 新角色先在灰烬墓地的第一个篝火坐下休息。[联机道具会在休息后发放](https://www.nexusmods.com/darksouls3/mods/1895?tab=description)。如果道具名是英文，按下表找。

| 谁操作 | 背包里用哪个道具 | 下一步 |
| --- | --- | --- |
| A 先用 | 紫色「结晶吊坠」Crystalline Pendant | 打开自己的世界，通知 B |
| B 再用 | 灰色「石质吊坠」Stone Pendant | 加入 A 的世界 |
| 离开时 | 「锈蚀吊坠」Rusted Pendant | 断开联机，再从游戏菜单保存退出 |

见面后，两人轮流在篝火旁走几步，确认彼此看得到对方移动。默认配置关闭入侵，开启队友进度同步。[已验证的范围](TESTS.md)包括同机两个进程发现房间和交换消息，两台实体电脑上的角色同步与长时间游玩仍待验证。

<a id="returning"></a>
## 下次继续玩

打开原来 `Lan-A` 或 `Lan-B` 旁的 `DS3LAN.exe`，选回上次的身份，登录 Steam，点「启动游戏」。同一队伍可以直接[用吊坠开房和加入](#play)。

**不确定是不是上次那份邀请时**，A 再点「定位邀请文件」，B 把收到的文件拖进已安装的工具。提示「已使用这份邀请安装」就能沿用。看到「B 已使用另一份邀请」时，先找回原来的工具目录。新配对会分配新身份，旧角色可能不出现。

<a id="local"></a>
## 一台电脑自测

在独立的新文件夹里[准备文件](#files)，为两份副本预留 **56 GB**。

1. 选「房主 A → 本机双开测试」，点「安装联机版」。
2. 在同一窗口切到「队友 B」。检查是否自动填入 A 的本机邀请。必要时手动选择 `Lan-A\Invite.ds3lan`。DLC 与 A 一致，再点「安装联机版」。
3. 退出游戏，点一次「测试连接」。工具会同时启动两个测试进程，分别使用本机回环地址和不同的端口。看到双向确认即可。

这份邀请只适用于本机。测试不会启动两个游戏窗口，也不提供分屏或手柄分配。要和另一台电脑玩，请在新目录按[房主步骤](#host)建立一组配对。

<a id="offline"></a>
## 下载失败时手动准备组件

默认会从 GitHub 和 GitLab 下载约 20 MB 的联机组件。若提示 Bridge 或 Goldberg 下载失败，点「离线目录」打开 `parts`。按下表放齐文件，取消勾选「下载缺少的联机组件」。

| 文件来源 | 相对 `DS3LAN.exe` 的位置 |
| --- | --- |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | `parts\Seamless.zip` |
| [Bridge · steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) | `parts\Bridge\steam_api64.dll` |
| [Bridge · steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | `parts\Bridge\steamclient64.dll` |
| [Goldberg · build 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | `parts\Goldberg.zip` |

保留两个 ZIP，避免解压时混用同名 DLL。若把原始无缝 ZIP 移进了 `parts`，请点「选择 ZIP…」重新指向它。窗口里已选的 ZIP 必须单独通过[文件校验](../parts.csv)。缺少简体中文文本时，联机道具使用英文。离线安装后，游戏启动仍需 Steam。

<a id="fix"></a>
## 按报错排查

### 安装与启动

| 看到的提示 | 接下来做什么 |
| --- | --- |
| 「请选择原版游戏」或「校验未通过」 | 选择干净的 Steam 版 `Game` 目录，检查报错文件和 DLC。原版目录里有 `ds3sc_launcher.exe` 时工具会拒绝复制。备份并移走额外的启动器和其他 Mod 文件，再用 Steam 验证游戏文件。可查[版本清单](../templates/game-1.15.2.csv) |
| 「缺失或版本不符」 | 选择完整的无缝 0.1.1 ZIP，移走 `parts` 中损坏的压缩包。其他组件见[离线准备](#offline) |
| 「DLC 选择需和房主一致」 | B 对照邀请提示重新勾选。如果任一方缺少 DLC，请按基础版重新配对，先[备份旧目录和存档](#restore) |
| 磁盘空间不足或安装中断 | 检查工具所在盘。取消后工具会尝试清理临时目录。断电留下 `Stage-…` 时，先退出工具并确认目录内容，再清理未完成的副本 |
| 只有「启动游戏」，找不到「安装联机版」 | 所选身份已有目录。点「检查文件」。安装时会逐个校验游戏文件，之后复查时，100 MB 及以上的游戏文件只核对大小 |
| 「文件缺失或被改动」 | 按提示从同一配对的备份恢复对应文件。改密码、存档后缀或单独修改地址文件都会导致校验失败 |
| 只有原版标题，或背包里没有吊坠 | 确认启动的是该身份目录下的 `Game\ds3sc_launcher.exe`。两端都有无缝标记后，再到篝火休息 |

### 测试连接与进房

要核对安装时填写的地址，打开各自的 `Lan-A` 或 `Lan-B`，查看 `Game\steam_settings\custom_broadcasts.txt`。同网自动发现时文件应为空。指定地址时，A 端应写着 B 的 IPv4，B 端应写着 A 的。手动改动地址会导致文件检查失败。

| 看到的提示 | 接下来做什么 |
| --- | --- |
| 「未找到匹配的房间」 | [核对邀请](#returning)。确认一台选 A、另一台选 B，同时重试。检查访客 Wi-Fi 的设备隔离设置。指定地址模式下核对两端当前地址 |
| 「已进测试房间，未收到对方确认」 | 可能只有房主开好了测试房。先看另一端是否找到房，再查防火墙在专用网络上是否允许测试程序通信。A 用端口 `47584`，B 用 `47585`，无需映射到公网 |
| 测试通过，游戏里仍搜不到房 | 两边核对无缝版本，确认 A 已使用结晶吊坠。测试用 `RoomCheck.exe`，实际联机用 `DarkSoulsIII.exe`。检查专用网络的防火墙规则是否适用于游戏进程 |
| 指定的地址变了 | 尝试恢复原来的网络。0.1.0 没有保留玩家身份更换地址的入口。要换模式或重建队伍，先备份旧目录与存档，另用空目录安装 |

<a id="codes"></a>
### 窗口只显示「联机组件未完成测试」和数字

| 代码 | 失败位置 |
| --- | --- |
| `1` | 测试进程无法读取启动参数或本地文件。检查工具目录是否可写 |
| `2`、`3` | 加载 DLL 或查找接口失败。点「检查文件」，核对联机组件 |
| `4`、`5` | 联机组件初始化失败，或测试环境与预期不符。退出运行中的游戏，检查副本后重试 |
| `8` | 测试进程超过 62 秒仍未退出。确认两边都已结束测试，再同步重试 |

反馈时写明工具版本、连接方式、哪一端失败和原始提示。遮住路径、账号和地址，保留邀请、配置与存档在本机。

<a id="restore"></a>
## 备份、恢复和卸载

**先退出游戏。** 首次安装前只需备份已有的存档。已经装过联机版的玩家还要保留对应的安装目录。

1. 按 `Win + R`，输入 `%APPDATA%\DarkSoulsIII`，复制整个目录到备份位置。工具给 A 配置的存档后缀是 `.p1a`，B 是 `.p2b`。不要改名为 `.sl2` 带回官方联机。
2. 复制工具和自己那一侧的完整目录。两台电脑各有一侧，本机自测才会同时有 A 和 B。

```text
DS3LAN.exe
Lan-A/
  Invite.ds3lan
  Profile.ds3lan
  Game/
    ds3sc_launcher.exe
    LANProfile/
    SeamlessCoop/
    steam_settings/
Lan-B/
  Profile.ds3lan
  Game/
```

**找不到角色**时，先核对身份、`Profile.ds3lan` 和 `Game\LANProfile` 是否属于原来的队伍。先另存当前进度，再从备份恢复匹配的玩家目录和存档，避免覆盖较新的角色。

**升级工具**时，把新版 EXE 放在 `Lan-A` 或 `Lan-B` 的上一级目录。**回原版**时，从 Steam 库启动原来的游戏。要卸载联机版，确认备份可用，再移走工具和联机副本，保留存档目录。
