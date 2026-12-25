$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$checks=0
foreach($doc in Get-ChildItem "$root\*.md","$root\docs\*.md" -File) {
    $content=[IO.File]::ReadAllText($doc.FullName)
    if ($content -match '@@[A-Z]+@@'){throw "Unresolved placeholder in $doc"}
    foreach($m in [regex]::Matches($content,'(?:\]\(|src=")([^)"]+)[)"]')){
        $url=$m.Groups[1].Value
        if ($url.StartsWith("https://")) {continue}
        $path,$id=$url -split '#',2
        $target=if($path){Join-Path $doc.DirectoryName $path}else{$doc.FullName}
        if(!(Test-Path -LiteralPath $target)){throw "$doc points to missing $url"}
        if($id -and ![IO.File]::ReadAllText($target).Contains('id="'+$id+'"')) {throw "Missing $id in $target"}
        $checks++
    }
}
"Checked $checks local links."
