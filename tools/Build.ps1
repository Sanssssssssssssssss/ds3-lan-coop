# Visual Studio x64 Developer PowerShell, Windows 10/11 with .NET Framework 4.8.
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$bin=Join-Path $root 'build'
$null=[IO.Directory]::CreateDirectory($bin)
if ((Get-Command cl.exe).Source -notmatch '\\x64\\cl\.exe$') {throw 'Select an x64 target compiler.'}
$fw = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319"
$refs='WPF\WindowsBase.dll','WPF\PresentationCore.dll','WPF\PresentationFramework.dll',
    'System.Xaml.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll','System.Net.Http.dll'
$opt=@('/nologo','/target:winexe','/platform:x64','/optimize+','/warnaserror+','/utf8output','/codepage:65001',"/out:$bin\DS3LAN.exe")
$opt+=$refs|ForEach-Object {"/reference:$fw\$_"}
$opt+=@('parts.csv','templates\settings.ini','templates\steam_interfaces.txt','templates\game-1.15.2.csv',
    'build\RoomCheck.exe','src\Main.xaml')|ForEach-Object {"/resource:$root\$_,$([IO.Path]::GetFileName($_))"}
$opt+=@('App.cs','Components.cs','GameCopy.cs','Session.cs','LinkTest.cs') | ForEach-Object {"$root\src\$_"}
Push-Location $bin
try {
    cl.exe /nologo /W4 /wd4191 /O2 /EHsc /MT /std:c++17 /utf-8 ..\src\RoomCheck.cpp /link /Brepro /SUBSYSTEM:WINDOWS /OUT:RoomCheck.exe
    if ($LASTEXITCODE) {throw 'Connection test build failed'}
    & "$fw\csc.exe" @opt
    if ($LASTEXITCODE) {throw 'App build failed'}
} finally {Pop-Location}
