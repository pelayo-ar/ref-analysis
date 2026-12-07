[CmdletBinding()]
param([string]$OutputPath = ".\Cambios_RefAnalysis.patch")
$ErrorActionPreference = "Stop"
$root = (& git rev-parse --show-toplevel).Trim()
if ($LASTEXITCODE -ne 0 -or -not $root) { throw "Ejecuta el script dentro del repositorio Git." }
Set-Location $root
$gitDir = (& git rev-parse --absolute-git-dir).Trim()
$index = Join-Path $gitDir "index"
if (-not (Test-Path $index)) { throw "No se encontró el índice Git. Comprueba que exista al menos un commit." }
$tempIndex = Join-Path $env:TEMP ("refanalysis-index-" + [guid]::NewGuid().ToString("N"))
$tempPatch = Join-Path $env:TEMP ("refanalysis-patch-" + [guid]::NewGuid().ToString("N") + ".patch")
$out = [IO.Path]::GetFullPath($OutputPath)
try {
    Copy-Item $index $tempIndex -Force
    $env:GIT_INDEX_FILE = $tempIndex
    # Excluimos los artefactos generados para no meter el contexto o un parche anterior dentro del nuevo parche.
    $pathspec = @(".", ":(exclude)RefAnalysis_Context.md", ":(exclude)Cambios_RefAnalysis.patch", ":(exclude)Cambios_Claude.patch")
    & git add -A -- @pathspec
    if ($LASTEXITCODE -ne 0) { throw "No se pudieron preparar los cambios en el índice temporal." }
    & git diff --cached --binary --full-index --no-ext-diff HEAD "--output=$tempPatch"
    if ($LASTEXITCODE -ne 0) { throw "No se pudo generar el parche." }
    if (-not (Test-Path $tempPatch) -or (Get-Item $tempPatch).Length -eq 0) {
        Write-Host "No hay cambios locales que incluir." -ForegroundColor Yellow
        return
    }
    $dir = Split-Path -Parent $out
    if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    Copy-Item $tempPatch $out -Force
    Write-Host "Parche generado: $out" -ForegroundColor Green
    Write-Host "El índice Git real no se ha modificado. Revisa el parche antes de compartirlo."
} finally {
    Remove-Item Env:\GIT_INDEX_FILE -ErrorAction SilentlyContinue
    Remove-Item $tempIndex,$tempPatch -Force -ErrorAction SilentlyContinue
}
