[Home](../README.en.md) · [简体中文](SETUP.md) · [Test results](TESTS.md#english)

# Dark Souls III on two Windows PCs

[Prepare](#files) · [Host](#host) · [Guest](#guest) · [Play](#play) · [Troubleshooting](#fix) · [Backups](#restore)

<a id="files"></a>
## On both PCs

Start the original game once on each licensed Steam account. Check the title screen for **App Ver. 1.15.2** and **Regulation Ver. 1.35**. Quit the game and back up your saves. Use Windows x64 and .NET Framework 4.8.

1. Put [DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe) in a new folder outside the game, for example `D:\DS3LAN`. A copy with both DLCs takes about 26.7 GB. Set aside 28 GB. Use NTFS or exFAT.
2. Download [Dark Souls III Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) manually. You may need a Nexus Mods account. Keep the original ZIP next to the app.
3. Open the app. Hover over a shortened game path to see the full path. If the field is empty, click **Select game**. In Steam, right-click the game, choose **Manage → Browse local files**, open `Game` and choose `DarkSoulsIII.exe`.
4. The app picks up a ZIP with “Seamless” in the name if there is exactly one beside the app. Drag in the correct ZIP if there are several candidates. The selected ZIP must pass verification on its own.

The executable is unsigned. Run `Get-FileHash .\DS3LAN.exe -Algorithm SHA256` in PowerShell from the download folder. Compare it with [SHA256SUMS](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS) for your release. The optional ZIP includes the same application and the manuals.

<a id="host"></a>
## Host A

Choose **Same LAN** if both PCs are on the same network. Otherwise, [enter both addresses](#tailscale) before installing. Only enable DLC if both players own and have installed both expansions. For other combinations use the base game.

Click **Install**. The app checks the components, then copies and verifies the game files. Click **Show invite**. Send only `Invite.ds3lan` to the guest in private. It contains a password, player IDs, a test identifier and any addresses you entered.

<img src="assets/host-en.png" width="580" alt="Host on the same LAN">

<a id="guest"></a>
## Guest B

Drop `Invite.ds3lan` into DS3 LAN. The app selects **Guest B** and reads the connection settings from the invite. Match the host's DLC setting, check the game path and ZIP, then click **Install**.

<img src="assets/guest-en.png" width="580" alt="Guest after importing an invite that uses both DLCs">

Keep the invitation between two players. A third player using the same invitation would reuse the guest's identity.

<a id="play"></a>
## First session

1. **Test the link.** Close the game. Click **Test link** on both PCs at about the same time. The temporary test room waits about 45 seconds. Look for a successful exchange on both PCs.
2. **Check the title.** Sign in to Steam and click **Play**. Look for `Seamless Co-op v0.1.1` on both title screens. Check the [launcher](#fix) if you only see the regular login prompt.
3. **Get the pendants.** Load your own character. Rest at the first bonfire in the Cemetery of Ash with a new character.
4. **Meet in game.** A uses the purple **Crystalline Pendant**. B waits a few seconds, then uses the grey **Stone Pendant**. Meet at a bonfire and check that both players see the other move.
5. **Leave.** Use the Rusted Pendant to disconnect and save and quit from the game menu. Invasions are off and guest progress sync is on by default. Next time, open the same app and click **Play**.

<a id="tailscale"></a>
## Remote play and manual addresses

Install [Tailscale](https://tailscale.com/download) on both computers and confirm that each device can see the other. On the host select **Manual IPv4 addresses / Tailscale**. Put the host’s Tailscale IPv4 on the left and the guest’s on the right. Omit ports. Keep your Steam and Tailscale sign-in details private.

If discovery fails on a LAN, try both LAN IPv4 addresses in this mode. A mix of LAN and Tailscale addresses will fail validation. A uses port `47584` and B uses `47585`. Do not forward them to the public internet.

Keep the addresses stable. The app compares the deployed address against the invite. Editing one file will cause verification to fail. If your address changed, try restoring the original network. Back up both profiles and saves before setting up a new team. A new team may not find your old characters.

<a id="local"></a>
## Test on one PC

Choose **Two instances on this PC** and install A. Select **Guest B**. The app picks up the local invitation from A. Install B with the same DLC selection. Set aside 56 GB for the two copies. Both use loopback and have distinct profiles, ports and save extensions.

Click **Test link** once to run two short tests together. Success confirms that the LAN components can find a test room, identify the guest and exchange messages on one machine. The test does not verify remote play or two simultaneous game windows. The app does not include split-screen or controller routing.

<a id="offline"></a>
## Supply files offline

The app fetches missing components from GitHub and GitLab, about 20 MB total. Click **Offline files** to open the `parts` folder. Put the files here and uncheck downloads once all four are present.

| Source | Location relative to DS3LAN.exe |
| --- | --- |
| [Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) | `parts\Seamless.zip` |
| [Bridge · steam_api64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steam_api64.dll) | `parts\Bridge\steam_api64.dll` |
| [Bridge · steamclient64.dll](https://raw.githubusercontent.com/DaughterOfMars/ds3-seamless-splitscreen/b24e372922edc747074d087a8b555425104060bc/prebuilt/steamclient64.dll) | `parts\Bridge\steamclient64.dll` |
| [Goldberg · build 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) | `parts\Goldberg.zip` |

The app uses [SHA-256 values](../parts.csv) to identify components. Keep the Goldberg ZIP intact to avoid mixing its DLL with the bridge DLL of the same name. The mod falls back to English if the optional Chinese text is missing. Steam is still required to start the game.

<a id="fix"></a>
## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Game missing or version mismatch | Select the clean Game folder. Check the reported file and DLC setting. For a modified installation, back up changes before asking Steam to verify the game. See the [tested manifest](../templates/game-1.15.2.csv). |
| Component missing or wrong version | Select the complete 0.1.1 ZIP. Move broken ZIPs out of `parts`. See [offline files](#offline). |
| Cancelled or out of space | Close the game and check space on the drive containing the app. Setup cleans up cancelled copies. If power was lost, inspect leftover `Stage-…` folders after closing the app. |
| Install button missing | The selected role already has a `Lan-A` or `Lan-B` folder. Click **Check files**. Use a fresh app folder to join another team. |
| No match in the test | Use A on one PC and B on the other. Confirm the invite. Quit the game and run both tests together. Check guest Wi-Fi isolation and firewall rules for private networks. |
| Test passed but the regular title appears | Click **Play** or use `ds3sc_launcher.exe` in the separate copy. Sign in to Steam and check the mod version on both PCs. |
| Both titles show the mod but no session appears | Check files. A must host with the Crystalline Pendant before B uses the Stone Pendant. The test lobby closes when the test ends. |
| Characters missing | Restore the original role, folder and saves. Replacing `LANProfile` or switching roles can change which characters appear. |

When reporting a problem, include the version, connection mode, last successful step and error text. Redact addresses, account details and paths. Keep invites, saves and profile directories private.

<a id="restore"></a>
## Backups, upgrades and removal

The game saves separately under a player subfolder in `%APPDATA%\DarkSoulsIII`. A uses `.p1a` and B uses `.p2b`. Back up this folder before playing and switching teams. Never rename these saves to `.sl2` for official multiplayer.

```text
DS3LAN.exe
Lan-A/
  Invite.ds3lan       Send privately to B
  Profile.ds3lan      Keep with A
  Game/
    ds3sc_launcher.exe
    LANProfile/
    SeamlessCoop/
    steam_settings/
Lan-B/                Guest installation
  Profile.ds3lan
  Game/
```

To play the original, use Steam's original installation. To update the utility, back up the app and player directories and place the new executable in the same folder. To uninstall, quit the game, back up your saves and player folders and check the backups before removing the standalone installation.
