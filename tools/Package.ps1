[CmdletBinding()]
param([string]$OutDir)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
if(!$OutDir){$OutDir=Join-Path $root 'dist'}
$null=[IO.Directory]::CreateDirectory($OutDir)
if(Get-ChildItem -LiteralPath $OutDir -Force){throw 'Use an empty folder for the release.'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive=Join-Path $OutDir 'DS3LAN-win-x64.zip'
$items=@('DS3LAN.exe','README.md','README.en.md','CHANGELOG.md','LICENSE','THIRD_PARTY.md',
    'parts.csv','templates/game-1.15.2.csv',
    'docs/SETUP.md','docs/SETUP.en.md','docs/TESTS.md','docs/assets/host-zh.png','docs/assets/host-en.png',
    'docs/assets/remote-zh.png','docs/assets/remote-en.png','docs/assets/local-zh.png','docs/assets/local-en.png',
    'docs/assets/guest-zh.png','docs/assets/guest-en.png',
    'docs/assets/ready-zh.png','docs/assets/ready-en.png','docs/assets/transfer.svg',
    'docs/index.html','docs/site.css','docs/site.js')
Copy-Item -LiteralPath "$root\build\DS3LAN.exe" -Destination $OutDir
$zip=[IO.Compression.ZipFile]::Open($archive,'Create')
try {
    foreach($f in $items){
        $src=if($f -eq 'DS3LAN.exe'){Get-Item "$OutDir\DS3LAN.exe"}else{Get-Item (Join-Path $root $f)}
        if($src.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Link in release: $f"}
        $null=[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$src.FullName,$f)
    }
} finally {$zip.Dispose()}
$zip=[IO.Compression.ZipFile]::OpenRead($archive)
try {
    if ($zip.Entries.Count -ne $items.Count -or (Compare-Object $items $zip.Entries.FullName -CaseSensitive)){throw 'Unexpected package contents'}
    foreach($e in $zip.Entries){
        $stream=$e.Open()
        try{$actual=(Get-FileHash -InputStream $stream -Algorithm SHA256).Hash}finally{$stream.Dispose()}
        if($e.FullName.EndsWith('.md')){
            $reader=[IO.StreamReader]::new($e.Open())
            try{$doc=$reader.ReadToEnd()}finally{$reader.Dispose()}
            $base=[Uri]("https://archive.invalid/" + $e.FullName)
            foreach($m in [regex]::Matches($doc,'(?:\]\(|src=")([^)"]+)[)"]')){
                $url=$m.Groups[1].Value
                if($url.StartsWith('https://') -or $url.StartsWith('#')){continue}
                $target=[Uri]::new($base,$url).AbsolutePath.TrimStart('/')
                if($items -cnotcontains $target){throw "Broken link in $($e.FullName): $url"}
            }
        }
        $path=if($e.FullName -eq 'DS3LAN.exe'){"$root\build\DS3LAN.exe"}else{Join-Path $root $e.FullName}
        if($actual -ne (Get-FileHash -LiteralPath $path).Hash){throw "Bad file in package: $($e.FullName)"}
    }
} finally {$zip.Dispose()}
$hashes=foreach ($file in 'DS3LAN.exe','DS3LAN-win-x64.zip') {
    "$( (Get-FileHash -LiteralPath (Join-Path $OutDir $file)).Hash )  $file"
}
$hashes|Set-Content -Encoding ascii -LiteralPath "$OutDir\SHA256SUMS"
$hashes
