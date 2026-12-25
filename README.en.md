# DS3 LAN

[简体中文](README.md) · [Setup and troubleshooting](docs/SETUP.en.md) · [Tests](docs/TESTS.md#english) · [Playing on Android? Use GameHub Co-op](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop/blob/main/README.en.md)

Install Dark Souls III Seamless Co-op on two Windows PCs. The host sends a small `Invite.ds3lan` file. The second player drops it into the app to use the same room settings.

**[Download DS3LAN.exe](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/DS3LAN.exe)** · [Get Seamless Co-op 0.1.1](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) · [SHA-256](https://github.com/Sanssssssssssssssss/ds3-lan-coop/releases/latest/download/SHA256SUMS)

Steam must be signed in for the game's ownership check. Room discovery uses the LAN. Use Tailscale to connect across networks. Requires the Steam release of Dark Souls III **1.15.2**, regulation **1.35**.

## First session

On each PC, put `DS3LAN.exe` and the original mod ZIP in a new folder. Set aside 28 GB per PC. Open the app and confirm the detected game path.

1. **Host A** — On the same LAN, click **Install**. Select both DLCs only if both players own and installed them. Click **Show invite** and send `Invite.ds3lan` privately to your teammate.
2. **Guest B** — Drop the invite into the app. Match the host’s DLC setting and click **Install**.
3. **Both** — With the game closed, click **Test link** at the same time. After the test, click **Play** and look for `Seamless Co-op v0.1.1` on the title screen.

<img src="docs/assets/host-en.png" width="580" alt="Host setup on the same LAN with the game and mod ZIP selected">

Rest at the first bonfire in the Cemetery of Ash if you just started. The host uses the **Crystalline Pendant** and the guest uses the **Stone Pendant**. Next time, open the same app and click **Play**.

## Existing characters

Keep your original `Lan-A` or `Lan-B` folder and your saves. A uses `.p1a` and B uses `.p2b`. Creating another team can hide your previous characters. Only send the invite to your teammate. It contains your room password.

[Different networks](docs/SETUP.en.md#tailscale) · [Offline files](docs/SETUP.en.md#offline) · [Local test](docs/SETUP.en.md#local) · [Troubleshooting](docs/SETUP.en.md#fix) · [Restore](docs/SETUP.en.md#restore)

## Test scope

Two independent installs on one Windows PC created, discovered and joined a test lobby, then exchanged messages. A live session between characters and remote play on two physical PCs are still unverified. The app is unsigned.

[Build and test](https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/main/CONTRIBUTING.md) · [Changes](CHANGELOG.md) · [Dependencies](THIRD_PARTY.md) · [MIT](LICENSE)
