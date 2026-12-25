# Build DS3 LAN

Use a Visual Studio x64 Developer PowerShell on 64-bit Windows. Install Desktop development with C++, a Windows SDK and .NET Framework 4.8. The offline suite needs no game, Steam account, mod ZIP or network.

在 Windows x64 上安装 Visual Studio 的「使用 C++ 的桌面开发」、Windows SDK 和 .NET Framework 4.8。从仓库根目录打开 x64 开发者 PowerShell。自动化测试使用合成数据。

```powershell
.\tools\Build.ps1
powershell.exe -NoProfile -Sta -File .\tests\Offline.ps1
.\tests\Docs.ps1
.\tools\Package.ps1
```

The build produces `build\DS3LAN.exe`. The native room test and the manifests are embedded resources. Packaging checks each archive entry against the source file. To use another empty output folder, pass `-OutDir` to the packaging script.

| File | Responsibility |
| --- | --- |
| [App.cs](src/App.cs) | WPF window, role selection, launching and cancellation |
| [GameCopy.cs](src/GameCopy.cs) | Steam library lookup, input manifest and checked copy |
| [Components.cs](src/Components.cs) | Bounded ZIP import and downloads with pinned hashes |
| [Session.cs](src/Session.cs) | Invitation format, separate identities and staging |
| [LinkTest.cs](src/LinkTest.cs) and [RoomCheck.cpp](src/RoomCheck.cpp) | Short test using a separate application ID and the expected peer's ID |

Keep games, invites, personal addresses, profiles and third-party binaries out of commits. A manifest change needs a new test report for the specific versions. Use [the manual checks](docs/TESTS.md#english) before claiming in-game compatibility.
