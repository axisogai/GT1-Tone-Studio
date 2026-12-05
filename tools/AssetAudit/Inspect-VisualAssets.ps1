[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$AssetRoot,

    [string]$ManifestPath = (Join-Path $PSScriptRoot "..\..\data\assets\asset-manifest.v1.json"),

    [string]$OutputDirectory = (Join-Path $PSScriptRoot "output")
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $AssetRoot -PathType Container)) {
    throw "Pasta de assets não encontrada: $AssetRoot"
}
if (-not (Test-Path -LiteralPath $ManifestPath -PathType Leaf)) {
    throw "Manifesto não encontrado: $ManifestPath"
}

Add-Type -AssemblyName System.Drawing
$manifest = Get-Content -LiteralPath $ManifestPath -Raw -Encoding UTF8 | ConvertFrom-Json
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$files = @(Get-ChildItem -LiteralPath $AssetRoot -File -Recurse)
$results = New-Object System.Collections.Generic.List[object]

foreach ($asset in $manifest.assets) {
    $matches = @($files | Where-Object { $_.Name -ceq $asset.fileName })
    if ($matches.Count -eq 0) {
        $results.Add([pscustomobject]@{
            id = $asset.id; fileName = $asset.fileName; category = $asset.category
            status = "missing"; path = $null; bytes = $null; sha256 = $null
            width = $null; height = $null; aspectRatio = $null; pixelFormat = $null
            alphaChannel = $null; hasTransparentPixels = $null
            contentLeft = $null; contentTop = $null; contentRight = $null; contentBottom = $null
            marginLeftPx = $null; marginTopPx = $null; marginRightPx = $null; marginBottomPx = $null
            contentWidth = $null; contentHeight = $null; error = "Arquivo não encontrado"
        })
        continue
    }
    if ($matches.Count -gt 1) {
        $results.Add([pscustomobject]@{
            id = $asset.id; fileName = $asset.fileName; category = $asset.category
            status = "ambiguous"; path = ($matches.FullName -join " | "); bytes = $null; sha256 = $null
            width = $null; height = $null; aspectRatio = $null; pixelFormat = $null
            alphaChannel = $null; hasTransparentPixels = $null
            contentLeft = $null; contentTop = $null; contentRight = $null; contentBottom = $null
            marginLeftPx = $null; marginTopPx = $null; marginRightPx = $null; marginBottomPx = $null
            contentWidth = $null; contentHeight = $null; error = "Mais de um arquivo com o mesmo nome"
        })
        continue
    }

    $file = $matches[0]
    $bitmap = $null
    try {
        $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
        $bitmap = New-Object System.Drawing.Bitmap($file.FullName)
        $w = $bitmap.Width
        $h = $bitmap.Height
        $left = $w; $top = $h; $right = -1; $bottom = -1
        $hasTransparent = $false
        $hasAlphaChannel = (($bitmap.PixelFormat -band [System.Drawing.Imaging.PixelFormat]::Alpha) -ne 0) -or
                           (($bitmap.PixelFormat -band [System.Drawing.Imaging.PixelFormat]::PAlpha) -ne 0) -or
                           (($bitmap.PixelFormat -band [System.Drawing.Imaging.PixelFormat]::Format32bppArgb) -eq [System.Drawing.Imaging.PixelFormat]::Format32bppArgb) -or
                           (($bitmap.PixelFormat -band [System.Drawing.Imaging.PixelFormat]::Format32bppPArgb) -eq [System.Drawing.Imaging.PixelFormat]::Format32bppPArgb)

        for ($y = 0; $y -lt $h; $y++) {
            for ($x = 0; $x -lt $w; $x++) {
                $pixel = $bitmap.GetPixel($x, $y)
                if ($pixel.A -lt 255) { $hasTransparent = $true }
                if ($pixel.A -gt 0) {
                    if ($x -lt $left) { $left = $x }
                    if ($x -gt $right) { $right = $x }
                    if ($y -lt $top) { $top = $y }
                    if ($y -gt $bottom) { $bottom = $y }
                }
            }
        }

        if ($right -ge $left -and $bottom -ge $top) {
            $contentWidth = $right - $left + 1
            $contentHeight = $bottom - $top + 1
            $status = "audited"
        } else {
            $contentWidth = 0; $contentHeight = 0
            $left = $null; $top = $null; $right = $null; $bottom = $null
            $status = "empty-or-fully-transparent"
        }

        $results.Add([pscustomobject]@{
            id = $asset.id; fileName = $asset.fileName; category = $asset.category
            status = $status; path = $file.FullName; bytes = $file.Length; sha256 = $hash
            width = $w; height = $h; aspectRatio = [math]::Round(($w / [double]$h), 5)
            pixelFormat = $bitmap.PixelFormat.ToString()
            alphaChannel = [bool]$hasAlphaChannel; hasTransparentPixels = [bool]$hasTransparent
            contentLeft = $left; contentTop = $top; contentRight = $right; contentBottom = $bottom
            marginLeftPx = $(if ($null -ne $left) { $left } else { $null })
            marginTopPx = $(if ($null -ne $top) { $top } else { $null })
            marginRightPx = $(if ($null -ne $right) { $w - 1 - $right } else { $null })
            marginBottomPx = $(if ($null -ne $bottom) { $h - 1 - $bottom } else { $null })
            contentWidth = $contentWidth; contentHeight = $contentHeight; error = $null
        })
    }
    catch {
        $results.Add([pscustomobject]@{
            id = $asset.id; fileName = $asset.fileName; category = $asset.category
            status = "error"; path = $file.FullName; bytes = $file.Length; sha256 = $null
            width = $null; height = $null; aspectRatio = $null; pixelFormat = $null
            alphaChannel = $null; hasTransparentPixels = $null
            contentLeft = $null; contentTop = $null; contentRight = $null; contentBottom = $null
            marginLeftPx = $null; marginTopPx = $null; marginRightPx = $null; marginBottomPx = $null
            contentWidth = $null; contentHeight = $null; error = $_.Exception.Message
        })
    }
    finally {
        if ($null -ne $bitmap) { $bitmap.Dispose() }
    }
}

$csvPath = Join-Path $OutputDirectory "visual-asset-audit.csv"
$jsonPath = Join-Path $OutputDirectory "visual-asset-audit.json"
$results | Export-Csv -LiteralPath $csvPath -NoTypeInformation -Encoding UTF8
$report = [ordered]@{
    schemaVersion = "1.0.0"
    generatedAt = (Get-Date).ToString("o")
    assetRoot = (Resolve-Path -LiteralPath $AssetRoot).Path
    manifestPath = (Resolve-Path -LiteralPath $ManifestPath).Path
    totalManifestAssets = @($manifest.assets).Count
    audited = @($results | Where-Object status -eq "audited").Count
    missing = @($results | Where-Object status -eq "missing").Count
    ambiguous = @($results | Where-Object status -eq "ambiguous").Count
    errors = @($results | Where-Object status -eq "error").Count
    assets = @($results)
}
$report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $jsonPath -Encoding UTF8

Write-Host ""
Write-Host "Auditoria concluída (somente leitura)." -ForegroundColor Green
Write-Host ("Manifesto: {0}" -f $report.totalManifestAssets)
Write-Host ("Auditados: {0} | Ausentes: {1} | Ambíguos: {2} | Erros: {3}" -f $report.audited, $report.missing, $report.ambiguous, $report.errors)
Write-Host ("CSV:  {0}" -f (Resolve-Path -LiteralPath $csvPath).Path)
Write-Host ("JSON: {0}" -f (Resolve-Path -LiteralPath $jsonPath).Path)
Write-Host "Nenhum arquivo original foi alterado."
