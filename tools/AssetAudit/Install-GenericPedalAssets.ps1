# Installs the user-supplied generic pedal PNGs without modifying source archives or overwriting existing assets.
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$ColoredArchive,

    [Parameter(Mandatory = $true)]
    [string]$NeutralArchive,

    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
)

$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$manifestPath = Join-Path $RepositoryRoot "data\assets\generic-pedal-assets.v1.json"
if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
    throw "Manifesto não encontrado: $manifestPath"
}
if (-not (Test-Path -LiteralPath $ColoredArchive -PathType Leaf)) {
    throw "Arquivo ZIP colorido não encontrado: $ColoredArchive"
}
if (-not (Test-Path -LiteralPath $NeutralArchive -PathType Leaf)) {
    throw "Arquivo ZIP neutro não encontrado: $NeutralArchive"
}

$manifest = Get-Content -LiteralPath $manifestPath -Raw -Encoding UTF8 | ConvertFrom-Json
$destinationRoot = Join-Path $RepositoryRoot "data\assets\pedals"
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("GT1-PedalAssets-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null

function Install-ArchiveAssets {
    param(
        [System.IO.Compression.ZipArchive]$Archive,
        [object[]]$Assets,
        [string]$GroupName
    )

    foreach ($asset in $Assets) {
        $entry = $Archive.GetEntry($asset.fileName)
        if ($null -eq $entry) {
            throw "Imagem '$($asset.fileName)' não encontrada no arquivo $GroupName."
        }

        $relativePath = [string]$asset.relativePath
        if ([System.IO.Path]::IsPathRooted($relativePath) -or $relativePath -match '(^|[\\/])\.\.([\\/]|$)') {
            throw "Caminho inseguro no manifesto: $relativePath"
        }

        $target = Join-Path $destinationRoot ($relativePath -replace '/', '\')
        $targetDirectory = Split-Path -Parent $target
        New-Item -ItemType Directory -Force -Path $targetDirectory | Out-Null

        $staged = Join-Path $tempRoot ([guid]::NewGuid().ToString("N") + ".png")
        $inputStream = $entry.Open()
        try {
            $outputStream = [System.IO.File]::Create($staged)
            try {
                $inputStream.CopyTo($outputStream)
            }
            finally {
                $outputStream.Dispose()
            }
        }
        finally {
            $inputStream.Dispose()
        }

        $actualHash = (Get-FileHash -LiteralPath $staged -Algorithm SHA256).Hash.ToLowerInvariant()
        $expectedHash = ([string]$asset.sha256).ToLowerInvariant()
        if ($actualHash -ne $expectedHash) {
            throw "SHA-256 divergente para '$($asset.fileName)'. Esperado: $expectedHash; obtido: $actualHash."
        }

        if (Test-Path -LiteralPath $target -PathType Leaf) {
            $existingHash = (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash.ToLowerInvariant()
            if ($existingHash -ne $expectedHash) {
                throw "O destino já existe com conteúdo diferente; nenhum arquivo foi sobrescrito: $target"
            }
            Write-Host "Já instalado e validado: $relativePath"
            Remove-Item -LiteralPath $staged -Force
            continue
        }

        Move-Item -LiteralPath $staged -Destination $target
        Write-Host "Instalado e validado: $relativePath"
    }
}

$colored = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $ColoredArchive).Path)
try {
    Install-ArchiveAssets -Archive $colored -Assets @($manifest.coloredAssets) -GroupName "colorido"
}
finally {
    $colored.Dispose()
}

$neutral = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $NeutralArchive).Path)
try {
    Install-ArchiveAssets -Archive $neutral -Assets @($manifest.neutralAssets) -GroupName "neutro"
}
finally {
    $neutral.Dispose()
}

Remove-Item -LiteralPath $tempRoot -Recurse -Force
Write-Host ""
Write-Host "Concluído. Os 13 PNGs foram copiados e validados por SHA-256."
Write-Host "Originais dos arquivos ZIP não foram alterados."
Write-Host "Observação: o pedal verde permanece identificado como pendente de revisão de transparência."
