[CmdletBinding()]
param(
    [string]$OutputPath = ".\RefAnalysis_Context.md",
    [int]$MaxFileSizeMB = 2,
    [int]$MaxTotalSizeMB = 30
)
$ErrorActionPreference = "Stop"
$root = (& git rev-parse --show-toplevel).Trim()
if ($LASTEXITCODE -ne 0 -or -not $root) { throw "Ejecuta el script desde el repositorio Git." }
Set-Location $root
$out = [IO.Path]::GetFullPath($OutputPath)
$excludeDirs = @(".git/", ".vs/", "bin/", "obj/", "packages/", "node_modules/", ".idea/", "TestResults/", "publish/", "artifacts/", "coverage/")
$excludeExt = @(".exe",".dll",".pdb",".so",".dylib",".bin",".db",".sqlite",".sqlite3",".mp4",".mov",".avi",".mkv",".wmv",".mp3",".wav",".jpg",".jpeg",".png",".gif",".webp",".ico",".pdf",".zip",".7z",".rar",".docx",".xlsx",".pptx",".ttf",".otf",".woff",".woff2",".cache",".pyc")
$allowExt = @(".cs",".xaml",".csproj",".sln",".slnx",".props",".targets",".json",".xml",".config",".md",".txt",".yml",".yaml",".ps1",".psm1",".psd1",".sql",".gitignore",".editorconfig",".resx",".manifest",".iss",".bat",".cmd")
$allowNames = @("README","README.md","LICENSE","LICENSE.md",".gitignore",".gitattributes",".editorconfig","global.json","NuGet.Config")
$sensitive = @('(^|/)\.env($|\.)','(^|/)(secrets?|credentials?)(/|\.|$)','(^|/)appsettings(\.[^/]+)?\.json$','\.(pfx|p12|pem|key|cer|crt)$','(^|/)id_(rsa|ed25519)$')
$paths = @((& git ls-files --cached --others --exclude-standard) | Sort-Object -Unique)
$chosen = New-Object System.Collections.Generic.List[object]
$skipped = New-Object System.Collections.Generic.List[string]
$total = 0L
foreach ($rel in $paths) {
    $n = $rel.Replace('\','/')
    if ($n -eq "RefAnalysis_Context.md" -or $n -like "RefAnalysis_Context_*.md") { continue }
    if ($excludeDirs | Where-Object { $n.StartsWith($_,[StringComparison]::OrdinalIgnoreCase) -or $n.Contains("/$_") }) { continue }
    $name = [IO.Path]::GetFileName($rel); $ext = [IO.Path]::GetExtension($name).ToLowerInvariant()
    if (($allowExt -notcontains $ext) -and ($allowNames -notcontains $name)) { continue }
    if ($sensitive | Where-Object { $n -match $_ }) { $skipped.Add("$rel (posible archivo sensible)"); continue }
    $full = Join-Path $root $rel
    if (-not (Test-Path -LiteralPath $full -PathType Leaf)) { continue }
    $f = Get-Item -LiteralPath $full
    if ($f.Length -gt ($MaxFileSizeMB * 1MB)) { $skipped.Add("$rel (supera límite por archivo)"); continue }
    if (($total + $f.Length) -gt ($MaxTotalSizeMB * 1MB)) { $skipped.Add("$rel (supera límite total)"); continue }
    $s = [IO.File]::OpenRead($full)
    try {
        $b = New-Object byte[] ([Math]::Min(4096,[Math]::Max(1,[int]$f.Length)))
        $r = $s.Read($b,0,$b.Length); $binary = $false
        for ($i=0; $i -lt $r; $i++) { if ($b[$i] -eq 0) { $binary=$true; break } }
    } finally { $s.Dispose() }
    if ($binary -or $excludeExt -contains $ext) { $skipped.Add("$rel (binario o formato excluido)"); continue }
    $chosen.Add([pscustomobject]@{ Relative=$n; Full=$full; Bytes=[long]$f.Length })
    $total += $f.Length
}
$branch = (& git branch --show-current) -join "`n"
$head = (& git log -1 --format="%h %s") -join "`n"
$status = (& git status --short --branch) -join "`n"
$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine("# Contexto del repositorio - Ref Analysis")
[void]$sb.AppendLine()
[void]$sb.AppendLine("> Generado automáticamente. Vuelve a ejecutar ExportarContexto.ps1 para actualizarlo.")
[void]$sb.AppendLine()
[void]$sb.AppendLine("- Fecha: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss zzz')")
[void]$sb.AppendLine("- Rama: $branch")
[void]$sb.AppendLine("- Último commit: $head")
[void]$sb.AppendLine("- Archivos incluidos: $($chosen.Count)")
[void]$sb.AppendLine("- Tamaño incluido: $([Math]::Round($total/1MB,2)) MB")
[void]$sb.AppendLine()
[void]$sb.AppendLine("## Estado Git")
[void]$sb.AppendLine()
[void]$sb.AppendLine('```text')
[void]$sb.AppendLine($status)
[void]$sb.AppendLine('```')
[void]$sb.AppendLine()
[void]$sb.AppendLine("## Índice de archivos")
[void]$sb.AppendLine()
[void]$sb.AppendLine('```text')
foreach ($x in $chosen) { [void]$sb.AppendLine($x.Relative) }
[void]$sb.AppendLine('```')
foreach ($x in $chosen) {
    $ext = [IO.Path]::GetExtension($x.Relative).TrimStart('.').ToLowerInvariant()
    $lang = switch ($ext) { "cs" {"csharp"} "xaml" {"xml"} "csproj" {"xml"} "props" {"xml"} "targets" {"xml"} "json" {"json"} "ps1" {"powershell"} "md" {"markdown"} "yml" {"yaml"} "yaml" {"yaml"} "sql" {"sql"} default {"text"} }
    [void]$sb.AppendLine()
    [void]$sb.AppendLine("---")
    [void]$sb.AppendLine()
    [void]$sb.AppendLine("## Archivo: ``$($x.Relative)``")
    [void]$sb.AppendLine()
    [void]$sb.AppendLine("````$lang")
    try { [void]$sb.AppendLine(([IO.File]::ReadAllText($x.Full,[Text.Encoding]::UTF8)).TrimEnd()) }
    catch { [void]$sb.AppendLine("[Error al leer: $($_.Exception.Message)]") }
    [void]$sb.AppendLine('````')
}
[void]$sb.AppendLine()
[void]$sb.AppendLine("## Archivos omitidos")
foreach ($x in $skipped) { [void]$sb.AppendLine("- $x") }
[void]$sb.AppendLine()
[void]$sb.AppendLine("> Revisa el documento antes de compartirlo. Los archivos potencialmente sensibles se filtran por nombre/ruta, pero la revisión manual sigue siendo necesaria.")
$dir = Split-Path -Parent $out
if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
[IO.File]::WriteAllText($out,$sb.ToString(),(New-Object Text.UTF8Encoding($false)))
Write-Host "Contexto generado: $out" -ForegroundColor Green
Write-Host "Archivos: $($chosen.Count) | Tamaño: $([Math]::Round($total/1MB,2)) MB | Omitidos: $($skipped.Count)"
Write-Host "Revisa el contenido antes de enviarlo a una IA."
