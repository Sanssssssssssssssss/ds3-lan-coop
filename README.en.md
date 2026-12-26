# DS3 LAN

[简体中文](README.md) · [Manual](docs/SETUP.en.md) · [Illustrated guide](https://sanssssssssssssssss.github.io/ds3-lan-coop/?lang=en) · [Troubleshooting](docs/SETUP.en.md#fix) · [Android and Windows](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/blob/main/README.en.md)

Play Dark Souls III with a friend on two Windows PCs. Both players sign in to Steam to start the game. Rooms use your LAN or Tailscale. Check for **App Ver. 1.15.2** and **Regulation Ver. 1.35** on both title screens.

**[Download DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe)** · [Get Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) · [Checksums](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS)

<img src="docs/assets/transfer.svg" width="100%" alt="Host A installs first and sends Invite.ds3lan privately to guest B.">

**Have an invite?** [Start as guest B](https://sanssssssssssssssss.github.io/ds3-lan-coop/?lang=en&role=guest#play). **Played together before?** Open the original app, select your usual role and click **Play**. [Find an existing character](docs/SETUP.en.md#returning)

## Choose a network before installing

On each PC, place both downloads in a new folder outside the game. Keep the mod ZIP intact. The app looks for the Steam installation. Allow **28 GB** per PC and about 20 MB of component downloads.

**Same LAN**　A keeps **Same LAN**. Leave the addresses blank.

**Different networks**　[Connect both PCs to Tailscale](docs/SETUP.en.md#tailscale). A chooses **Manual IPv4 addresses / Tailscale** and enters A on the left, B on the right.

**One PC**　[Run the local test](docs/SETUP.en.md#local) with two copies. The invitation only works on this machine.

## First session

1. **Host A** selects DLC only if both players own and installed both expansions. Click **Install**, then **Show invite**. Send only `Invite.ds3lan` privately to B. It contains the room password.
2. **Guest B** drops the invite into the app. Check that **Guest B** is selected, match the host’s DLC setting and click **Install**.
3. **Both players** quit the game and click **Test link** at the same time. Once both sides confirm the exchange, click **Play**. Look for `Seamless Co-op v0.1.1` on both title screens.

<details>
<summary>Compare the two windows · Same LAN, base game</summary>

**Host A**

<img src="docs/assets/host-en.png" width="560" alt="Host using Same LAN with DLC unchecked.">

**Guest B**

<img src="docs/assets/guest-en.png" width="560" alt="The invitation asks the guest to leave DLC unchecked.">

</details>

## Meet at a bonfire

With a new character, rest at the first bonfire in the Cemetery of Ash. **A** opens the world with the purple **Crystalline Pendant**. **B** joins with the grey **Stone Pendant**. Meet at the same bonfire and check that each of you can see the other move.

Two processes on one PC found a test room, joined it and exchanged messages. Live gameplay on two physical PCs and longer sessions still need testing. [Test results](docs/TESTS.md#english)

Windows x64 · .NET Framework 4.8 · Unsigned app · [Offline setup](docs/SETUP.en.md#offline) · [Backups and removal](docs/SETUP.en.md#restore) · [Dependencies](THIRD_PARTY.md) · [Build](https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/main/CONTRIBUTING.md) · [Changelog](CHANGELOG.md) · [MIT](LICENSE)
