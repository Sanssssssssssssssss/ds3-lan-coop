[首页](../README.md) · [English](#english)

# 验证记录

| 项目 | 0.1.0 的实际结果 |
| --- | --- |
| 找游戏 | 在 Windows 上从 Steam 库定位到 1.15.2，校验所选版本的文件名、大小和 SHA-256 |
| 安装 | 使用完整的双 DLC 游戏副本。通过窗口按钮分别生成中文 A 与英文 B，B 导入 A 的 118 字节本机邀请。重开程序后文件检查通过 |
| 联机组件 | 本机两份独立配置通过局域网桥接组件创建测试房。一次记录中，B 在 5.734 秒时成功加入，A 和 B 均读到两名成员，分别在 6.719 秒和 6.812 秒确认消息 |
| 工具里的「测试连接」 | 双端测试在独立的测试应用编号下运行，成功收到两人的确认消息。测试结束后离开测试房 |
| 下载版默认局域网 | 从发布页取回 0.1.0，A 和 B 使用同一份邀请，未填指定地址。在同一台电脑上重复两次，四个进程均返回 0，耗时 8.96 至 9.28 秒 |
| 异常输入 | 合成文件测试覆盖错选 ZIP、游戏文件同长度篡改、中途取消、重复安装、DLC 清单不一致、错误地址和无效邀请 |

**实际游戏验证仍待完成。** 连接测试调用局域网库的房间接口，不载入角色，也不控制游戏输入。两台实体电脑上的联机、跨网延迟、连续游玩和存档同步均需单独验证。手机适配器的结果不计入本项目。

## 在两台电脑验收

1. 双方记录相同的游戏、规则和无缝版本。确认一个是 A，另一个是 B。
2. 退出游戏，双方同时测试连接。记录哪端超时或收到确认。
3. 启动后记录两端标题是否均有无缝标记。A 开房，B 加入，双方在同一篝火附近分别移动。
4. 断开后正常保存退出，重启同一份工具，各自确认角色和进度。另行记录长时间游戏中是否掉线。

<a id="english"></a>
# Test results

| Check | Observed in 0.1.0 |
| --- | --- |
| Detection | Found the 1.15.2 Steam game on Windows. Checked the selected file list, sizes and SHA-256 values. |
| Installation | Used a full game copy with both DLCs. Activated the UI buttons to install A in Chinese and B in English using a 118-byte local invite. Reopened the app and checked both profiles. |
| Lobby test | Two local profiles used the LAN bridge with a separate test app ID. In one run B joined at 5.734 s. Both counted two members and confirmed the exchange at 6.719 s and 6.812 s. |
| Test link | Ran the app's two-process test, confirmed the exchange and left the test lobby. |
| Default LAN, published app | Downloaded 0.1.0 and used a single invitation with no explicit IPs. In two runs on one PC, both processes returned 0 each time, taking 8.96 to 9.28 seconds. |
| Failure cases | Synthetic inputs cover a wrong ZIP, same-size file corruption, cancellation, repeat setup, mismatched DLC, bad addresses and invalid invites. |

**Live gameplay is pending.** The test calls the LAN lobby interface. It does not load characters or send input to the game. Two physical PCs, remote latency, sustained play and save sync still need separate checks. Results from the mobile adapter are outside the scope of this project.

## Two-PC acceptance check

1. Record game, regulation and mod versions on both sides. Confirm different roles.
2. Close the game. Run both link tests at the same time and note the outcome on each PC.
3. Check both title screens for the mod version. Host with A, join with B, meet at a bonfire and verify movement in both directions.
4. Disconnect, save and quit, start the same copies and check the two characters and progress. Record any disconnects separately.
