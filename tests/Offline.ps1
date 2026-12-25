# Runs on Windows without Steam, the game or any downloaded mod binaries.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$lab = Join-Path ([IO.Path]::GetTempPath()) ('ds3 tests '+[guid]::NewGuid().ToString('N'))
$parts="$lab\parts"
$game="$lab\Clean\Game"
Add-Type -AssemblyName PresentationFramework,PresentationCore,WindowsBase,System.Xaml,System.IO.Compression.FileSystem
function Assert-Result($condition,$msg) {if(!$condition){throw $msg}}
function Write-Fixture($name,$data) {
    $null=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($name))
    [IO.File]::WriteAllText($name,$data)
}
function Assert-Failure([scriptblock]$action,[string]$pattern) {
    try {& $action} catch {
        if($_.Exception.GetBaseException().Message -match $pattern){return}
        throw
    }
    throw "Expected a failure matching $pattern"
}
$null=[IO.Directory]::CreateDirectory($parts)
foreach($dir in 'src','tools','templates') {Copy-Item -LiteralPath "$root\$dir" -Recurse -Destination $lab}
$rows=Import-Csv "$root\parts.csv"
foreach($row in $rows) {
    $name=Split-Path $row.target -Leaf
    if($row.source -eq 'Goldberg'){$name='steam_api64.dll'}
    $where="$parts\$($row.source)\$name"
    Write-Fixture $where ('inert '+$row.target)
    $row.sha256=(Get-FileHash $where).Hash
}
$rows | Export-Csv "$lab\parts.csv" -Encoding ASCII -NoTypeInformation
[IO.Compression.ZipFile]::CreateFromDirectory("$parts\Seamless","$lab\Seamless.zip")
[IO.Compression.ZipFile]::CreateFromDirectory("$parts\Bridge","$lab\wrong.zip")
$archive=[IO.Compression.ZipFile]::Open("$lab\Seamless.zip",'Update')
try { $null=$archive.CreateEntry('../unexpected.txt') } finally {$archive.Dispose()}
$manifest=foreach ($line in Get-Content "$root\templates\game-1.15.2.csv") {
    $key=($line -split ',')[0]
    Write-Fixture "$game\$key" ('inert data '+$key)
    "$key,$((Get-Item "$game\$key").Length),$((Get-FileHash "$game\$key").Hash)"
}
$manifest|Set-Content "$lab\templates\game-1.15.2.csv" -Encoding ascii
Write-Fixture "$game\private.sl2" 'private'
Write-Fixture "$game\old.asi" 'not a dependency'
$original=@(Get-ChildItem $game -File -Recurse|Get-FileHash|ForEach-Object Hash)
& "$lab\tools\Build.ps1"
$null=[Reflection.Assembly]::LoadFrom("$lab\build\DS3LAN.exe")
$machine=[Ds3Lan.Session]::Create("127.0.0.1","127.0.0.1",$true,$true)
$plan=[Ds3Lan.Installer]::new()
$plan.Source="$game\DarkSoulsIII.exe";$plan.Root=$lab
$plan.English=$true;$plan.Team=$machine
$plan.Archive="$lab\wrong.zip"
Assert-Failure { $null=$plan.Install().GetAwaiter().GetResult() } 'Seamless'
$plan.Archive="$lab\Seamless.zip"
$body=[IO.File]::ReadAllBytes("$game\Data5.bdt")
$body[0]=$body[0] -bxor 1
[IO.File]::WriteAllBytes("$game\Data5.bdt",$body)
Assert-Failure { $null=$plan.Install().GetAwaiter().GetResult() } 'Data5.bdt'
$body[0]=$body[0] -bxor 1
[IO.File]::WriteAllBytes("$game\Data5.bdt",$body)
$cancel=[Threading.CancellationTokenSource]::new()
$plan.Cancel=$cancel.Token
$plan.Status=[Action[string]]{param($msg) if($msg -match 'Copying'){$cancel.Cancel()}}
try { $null=$plan.Install().GetAwaiter().GetResult(); throw 'Cancellation failed' } catch {
    if ($_.Exception.GetBaseException() -isnot [OperationCanceledException]) {throw}
}
$cancel.Dispose()
$plan.Status=[Action[string]]{param($msg)}
$plan.Cancel=[Threading.CancellationToken]::None
Assert-Result (!(Test-Path "$lab\Lan-A") -and !(Get-ChildItem "$lab\Stage-*")) 'Partial output survived'
$null=$plan.Install().GetAwaiter().GetResult()
Assert-Failure { $null=$plan.Install().GetAwaiter().GetResult() } 'already has'
$invite="$lab\Lan-A\Invite.ds3lan"
Assert-Result ((Get-Item $invite).Length -le 512) 'Invite should only contain profile data'
$plan.Team=[Ds3Lan.Session]::Read($invite,$true)
$plan.Guest=$true
$plan.English=$false
$null=$plan.Install().GetAwaiter().GetResult()
$hostProfile=[Ds3Lan.Installer]::Verify("$lab\Lan-A",$false,$true)
$guestProfile=[Ds3Lan.Installer]::Verify("$lab\Lan-B",$true,$true)
Assert-Result ($hostProfile.Password -ceq $guestProfile.Password -and $hostProfile.Host -ne $guestProfile.Guest) 'Identity conflict'
foreach ($key in 'LANProfile/settings/user_steam_id.txt','LANProfile/settings/listen_port.txt') {
    Assert-Result ((Get-Content "$lab\Lan-A\Game\$key") -ne (Get-Content "$lab\Lan-B\Game\$key")) 'Duplicate player or port'
}
Assert-Result (!(Test-Path "$lab\Lan-A\Game\private.sl2") -and !(Test-Path "$lab\Lan-B\Game\old.asi")) 'Source extras copied'
Assert-Result (!(Test-Path "$lab\unexpected.txt") -and !(Test-Path "$lab\Lan-B\Invite.ds3lan")) 'Unexpected output'
Write-Fixture "$lab\Lan-B\Game\steam_settings\DLC.txt" ''
Assert-Failure { [Ds3Lan.Installer]::Verify("$lab\Lan-B",$true,$true) } 'DLC.txt'
Write-Fixture "$lab\bad.ds3lan" ((Get-Content $invite -Raw)+"extra data")
Assert-Failure { [Ds3Lan.Session]::Read("$lab\bad.ds3lan",$true) } 'Invalid player profile'
Assert-Failure { [Ds3Lan.Session]::Create("10.0.0.1","10.0.0.1",$false,$true) } 'different'
Assert-Failure { [Ds3Lan.Session]::Create("10.0.0.1","203.0.113.1",$false,$true) } 'different'
Assert-Failure { [Ds3Lan.Session]::Create("10.0.0.1",("100."+"64.0.1"),$false,$true) } 'different'
$alt="$lab\second"
$null=[IO.Directory]::CreateDirectory($alt)
Copy-Item "$lab\parts" -Recurse -Destination $alt
$plan.Root=$alt;$plan.Guest=$false;$plan.English=$true
$plan.Team=[Ds3Lan.Session]::Create('10.0.0.1','10.0.0.2',$false,$true)
$null=$plan.Install().GetAwaiter().GetResult()
Assert-Result (!(Test-Path "$alt\Lan-A\Game\DLC1.bdt")) 'Base profile unexpectedly received DLC'
Assert-Result ((Get-Content "$alt\Lan-A\Game\steam_settings\custom_broadcasts.txt") -eq '10.0.0.2') 'Wrong peer'
Assert-Result (!(Compare-Object $original @(Get-ChildItem $game -File -Recurse|Get-FileHash|ForEach-Object Hash))) 'Original files changed'
$ui=[Ds3Lan.App]::new($true,$false)
$ui.SelectFile($invite)
Assert-Result ($ui.View.FindName('PlayerB').IsChecked -and $ui.View.FindName('Network').Visibility -eq 'Collapsed') 'Invite did not activate guest mode'
$ui.View.Close()
Write-Host 'PASS: installs, isolation, rollback, invite validation, DLC, roles and routing.'
