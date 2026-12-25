# Components and licenses

Both players supply a licensed Steam copy of Dark Souls III and the original [Seamless Co-op 0.1.1 ZIP](https://www.nexusmods.com/darksouls3/mods/1895?tab=files) by LukeYui. [DS3 LAN](LICENSE) is an independent installer. It includes the setup tool, a connection test, the settings templates and file metadata. Third-party programs and game files are obtained separately. Each retains its own terms.

| Component | Role | Pinned source |
| --- | --- | --- |
| Seamless Co-op | Windows launcher, mod, crash handler, English and optional Simplified Chinese text | [Nexus Mods](https://www.nexusmods.com/darksouls3/mods/1895) |
| LAN bridge | Forwards multiplayer calls to the local LAN library | [DaughterOfMars, b24e372](https://github.com/DaughterOfMars/ds3-seamless-splitscreen/tree/b24e372922edc747074d087a8b555425104060bc) · [MIT notice](https://github.com/DaughterOfMars/ds3-seamless-splitscreen/blob/b24e372922edc747074d087a8b555425104060bc/LICENSE) |
| Goldberg | LAN lobby and local profile support | [Upstream project](https://gitlab.com/Mr_Goldberg/goldberg_emulator) · [build 475342f0](https://gitlab.com/Mr_Goldberg/goldberg_emulator/-/jobs/4247811310/artifacts/download) |
| Tailscale | Optional private network between sites | [Tailscale](https://tailscale.com/download) |

The [component manifest](parts.csv) pins file contents. The [game manifest](templates/game-1.15.2.csv) records paths, lengths and SHA-256 values for the tested PC installation. The installer and verifier build on [DS3 GameHub Co-op](https://github.com/Sanssssssssssssssss/ds3-gamehub-coop) under its MIT license. This project is unaffiliated with the game publisher, Valve and the authors of those components.
