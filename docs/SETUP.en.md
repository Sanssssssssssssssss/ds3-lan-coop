[DS3 LAN](../README.en.md) · [简体中文](SETUP.md) · [Test results](TESTS.md#english)

# Play Dark Souls III on two Windows PCs

Install one copy on each PC. **Host A installs first. Guest B waits for `Invite.ds3lan` before clicking Install.** Both players sign in to their own Steam accounts to launch the game. Room discovery runs on the LAN. For different networks, use Tailscale.

| Where are you starting? | Go to |
| --- | --- |
| First session | [Get the files](#files) → [Host A](#host) → [Guest B](#guest) |
| Both copies installed | [Test the link](#test) → [Meet at a bonfire](#play) |
| Same teammate as last time | [Resume a session](#returning) |
| One PC available | [Local test](#local) |
| Setup or connection failed | [Troubleshooting](#fix) · [Backup and recovery](#restore) |

<a id="files"></a>
## Both players need two files

Start the original game once from a Steam account that owns it. Check the title screen for **App Ver. 1.15.2** and **Regulation Ver. 1.35**. Quit and [back up your saves](#restore). The app needs 64-bit Windows and .NET Framework 4.8.

Create a folder outside the game directory, such as `D:\DS3LAN`. The app installs a separate copy there. With both expansions, that copy takes about 26.7 GB. Allow **28 GB per PC** on an NTFS or exFAT drive.

| Download | Where to put it |
| --- | --- |
| [DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe) | Put the app in your new folder. If you chose the [bundle with manuals](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest), extract it first. |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | Use the manual download for Dark Souls III on Nexus Mods. Leave the ZIP intact beside the app. |

The app is unsigned. In PowerShell, run `Get-FileHash .\DS3LAN.exe -Algorithm SHA256` from this folder. Compare the result with the `DS3LAN.exe` entry in [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS) for the same release.

Open the app and check both fields. Hover over any shortened path to see it in full.

1. **Original game** should point to `Game\DarkSoulsIII.exe` in your Steam library. If the app missed it, right-click the game in Steam, choose **Manage → Browse local files** and drag the `Game` folder into DS3 LAN.
2. **Seamless Co-op 0.1.1** should show the ZIP you downloaded. The app picks it up when exactly one ZIP beside the app has “Seamless” in its name. If several match, click **Select ZIP…**.

**Agree on DLC before installing.** Check the box only if both players own and have installed both expansions. Otherwise both players leave it clear for the base game. The screenshots show two players using the base game on the same LAN.

<a id="host"></a>
## Host A chooses the network

Select **Host A**. Choose a connection **before installing**. The invitation stores this setting and the installed profile has no network selector.

| Where are the PCs? | Connection |
| --- | --- |
| On the same LAN | Keep **Same LAN**. Skip the IP addresses and [send the invite](#invite). |
| On different networks | Choose **Manual IPv4 addresses / Tailscale** and follow the steps below. |
| On the same LAN but discovery fails | Manual mode also accepts two LAN IPv4 addresses. If already paired, [check the current setup](#fix) first. |

<a id="tailscale"></a>
### Play across networks

1. Connect both PCs to [Tailscale](https://tailscale.com/download). Check that each device can see the other online. Each player can run `tailscale ip -4` in PowerShell to find their own address. B sends their address privately to A.
2. On A, run `tailscale ping PEER_IP`, replacing `PEER_IP` with B’s address. On B, repeat with A’s address. If either gets no `pong`, [check Tailscale connectivity](https://tailscale.com/docs/reference/troubleshooting/connectivity/connect-device-failure) before proceeding. Once both copies are installed, run the [lobby test](#test).
3. A enters the host’s Tailscale IPv4 on the left and the guest’s on the right. Use two distinct IPv4 addresses without ports. Mixing a Tailscale address with a Wi-Fi address fails validation. Keep Tailscale connected while playing.

<a id="invite"></a>
### Install and send the invitation

Confirm the DLC setting and click **Install**. The app checks the components, then copies and verifies the game files. Click **Show invite** when it finishes. Send the selected file **`Lan-A\Invite.ds3lan` privately to B**.

<img src="assets/host-en.png" width="580" alt="Host A on the same LAN with DLC unchecked, installing to Lan-A\Game">

The invitation contains the room password, both player IDs, a test identifier and any addresses you entered. Share it with one teammate only. Keep `Profile.ds3lan` and the `Game` folder on your PC.

<a id="guest"></a>
## Guest B accepts the invitation

1. [Prepare the app, game and mod ZIP](#files) on your PC. Drop the host’s `Invite.ds3lan` into the window or choose **Guest B → Select invite…**.
2. Check that **Guest B** is selected and that the invitation filename appears at the top. The invitation supplies the network settings and password. **You set the DLC checkbox yourself.** Follow the prompt below the mod ZIP.
3. Confirm the destination ends in `Lan-B\Game`. Click **Install**. Once the button changes to **Play**, tell A you’re ready to test.

<img src="assets/guest-en.png" width="580" alt="Guest B after importing a base game invitation, installing to Lan-B\Game with DLC unchecked">

<a id="test"></a>
## Test the link together

Quit Dark Souls III completely. Open DS3 LAN on each PC, select your respective roles and click **Test link** at about the same time. The temporary lobby waits about 45 seconds.

Look for **“Two players exchanged test messages” on both PCs**. The test lobby closes when the test ends. Use the pendants in game to start your session. If only one player sees success, [check the invitation and network](#fix).

<img src="assets/ready-en.png" width="580" alt="After installation, Host A can show the invite, test the link or play.">

<a id="play"></a>
## Meet at a bonfire

1. Both players sign in to Steam and click **Play** in DS3 LAN. Look for **`Seamless Co-op v0.1.1`** on both title screens before loading your characters.
2. With a new character, rest at the first bonfire in the Cemetery of Ash. [Resting gives you the multiplayer items](https://www.nexusmods.com/darksouls3/mods/1895?tab=description).

| When | Item | Action |
| --- | --- | --- |
| A goes first | Purple **Crystalline Pendant** | Open the world and tell B it’s ready. |
| B goes next | Grey **Stone Pendant** | Join A’s world. |
| Leaving | **Rusted Pendant** | Disconnect, then save and quit from the game menu. |

Take turns moving near the bonfire. Check that each player sees the other move. Default settings disable invasions and enable guest progress sync. [Tests so far](TESTS.md#english) cover lobby discovery and messages between two processes on one PC. Character sync across two physical PCs and sustained play still need testing.

<a id="returning"></a>
## Resume with the same teammate

Open the original `DS3LAN.exe` beside `Lan-A` or `Lan-B`. Select your previous role, sign in to Steam and click **Play**. Use the [pendants](#play) again.

To check an old invitation, A clicks **Show invite** and resends the file. B drops it into the installed app. **“Already installed with this invite”** confirms a match. If B sees **“B has a different invite”**, look for the original app folder first. A new team gets new IDs and may not see the old characters.

<a id="local"></a>
## Test on one PC

[Prepare the files](#files) in a fresh folder and allow **56 GB** for two copies.

1. Select **Host A → Two instances on this PC** and click **Install**.
2. Switch to **Guest B** in the same window. The app should pick up A’s local invitation. If needed, select `Lan-A\Invite.ds3lan` manually. Match A’s DLC setting and click **Install** again.
3. With the game closed, click **Test link** once. The app starts two test processes on the loopback address using separate ports. Look for the message confirming the exchange.

This invitation works only on this PC. The test runs without opening game windows. Split screen and controller assignment are outside the app’s scope. To play with a second PC, [set up a new team](#host) in a fresh folder.

<a id="offline"></a>
## Supply components offline

By default, DS3 LAN downloads about 20 MB from GitHub and GitLab. If the Bridge or Goldberg download fails, click **Offline files** to open `parts`. Put these four files in place and uncheck **Download missing LAN components**.

| Source | Path from `DS3LAN.exe` |
| --- | --- |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | `parts\Seamless.zip` |
| [Bridge · steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) | `parts\Bridge\steam_api64.dll` |
| [Bridge · steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | `parts\Bridge\steamclient64.dll` |
| [Goldberg · build 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | `parts\Goldberg.zip` |

Keep the ZIPs intact to avoid mixing DLLs with the same name. If you moved the mod ZIP into `parts`, click **Select ZIP…** again to update the path. The selected ZIP must pass the [file checks](../parts.csv) on its own. The mod uses English if the optional Chinese text is missing. Launching the game still requires Steam.

<a id="fix"></a>
## Troubleshooting

### Installation and startup

| Message or symptom | Next step |
| --- | --- |
| “Select a clean source” or “Version mismatch” | Select the original Steam `Game` folder. Check the named file and DLC setting. The installer rejects a source containing `ds3sc_launcher.exe`. Back up and move the extra launcher and other mod files out of the folder before verifying the original files through Steam. See the [game manifest](../templates/game-1.15.2.csv). |
| “Missing or wrong version” | Select a complete Seamless 0.1.1 ZIP and move broken archives out of `parts`. See [offline files](#offline) for other components. |
| “The DLC setting must match the host” | Follow the prompt on B. If a player lacks an expansion, [back up existing profiles and saves](#restore) and set up a new base game team. |
| Out of space or interrupted install | Check the drive containing the app. Cancelling attempts to clean up staged files. If a power loss leaves a `Stage-…` folder, quit the app and confirm its contents before removing the incomplete copy. |
| Only **Play** appears | The selected role already has a folder. Click **Check files**. The initial copy verifies every file. Later checks use size alone for game files of 100 MB or larger. |
| “Missing or changed file” | Restore the named file from a backup of this pair. Manual changes to the password, save extension or address file can fail verification. |
| Original title or no pendants | Check that the launcher is `Game\ds3sc_launcher.exe` in your role folder. Once both titles show the mod, rest at a bonfire again. |

### Lobby or game connection

To check the addresses saved during installation, open `Game\steam_settings\custom_broadcasts.txt` inside your `Lan-A` or `Lan-B` folder. For **Same LAN**, the file should be empty. In manual mode A’s file should contain B’s IPv4 address and B’s file should contain A’s. Editing the address will cause verification to fail.

| Message or symptom | Next step |
| --- | --- |
| “No match” | [Check the invitation](#returning). Use A on one PC and B on the other. Retry together. Check guest Wi-Fi isolation. In manual mode check both current addresses. |
| “The test room did not receive a peer confirmation” | A may have opened a room that B never joined. Check the other player’s result first, then check the test app’s firewall permissions on private networks. A uses port `47584` and B uses `47585`. No public port forwarding is needed. |
| Link test passes but B cannot join in game | Check both mod versions. A must use the Crystalline Pendant first. The test runs `RoomCheck.exe`. Check that private network rules also cover the game process, `DarkSoulsIII.exe`. |
| A manual address changed | Try restoring the old network first. Version 0.1.0 has no option to change addresses while preserving IDs. Back up both profiles and saves before switching modes or setting up a new team in another folder. |

<a id="codes"></a>
### Numeric “Link test error” codes

| Code | What failed |
| --- | --- |
| `1` | The test process could not use its arguments or local files. Check that the app folder is writable. |
| `2`, `3` | The test could not load a DLL or find an entry point. Click **Check files** to verify the components. |
| `4`, `5` | Initialization failed or the test environment differs from what the app expects. Quit the game, check files and try again. |
| `8` | The test process exceeded 62 seconds. Wait for both sides to finish before retrying together. |

For a bug report, include the app version, connection mode, affected role and exact error. Redact paths, account details and addresses. Keep invitations, settings and saves private.

<a id="restore"></a>
## Backup, recovery and removal

**Quit the game first.** Before your first installation, back up any existing saves. If you’ve already installed DS3 LAN, also back up your role folder.

1. Press `Win + R` and enter `%APPDATA%\DarkSoulsIII`. Copy the entire folder to your backup location. The app configures `.p1a` saves for A and `.p2b` for B. Never rename them to `.sl2` for official multiplayer.
2. Copy the app and your complete role folder. Each PC has its own side. The local test uses both.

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

**If a character is missing**, check that the selected role, `Profile.ds3lan` and `Game\LANProfile` belong to the original team. Preserve your latest progress separately before restoring the matching player folder and saves.

**To update the app**, place the new executable beside `Lan-A` or `Lan-B`. **To play the original**, launch it from your Steam library. To uninstall DS3 LAN, verify your backups first, then remove the app and its separate game copy. Keep your save folder.
