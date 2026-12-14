# Installs only the eight audited generic pedal PNGs selected by StudioViewViewModel.
# Source archives and all non-selected entries remain untouched.
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$ColoredArchive,

    [Parameter(Mandatory = $true)]
    [string]$NeutralArchive,

    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..\")).Path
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

function Assert-ArchiveHash {
    param([string]$ArchivePath, [string]$ManifestName)

    $record = $manifest.source.archives | Where-Object { $_.name -eq $ManifestName } | Select-Object -First 1
    if ($null -eq $record) {
        throw "Hash de origem ausente no manifesto: $ManifestName"
    }

    $actual = (Get-FileHash -LiteralPath $ArchivePath -Algorithm SHA256).Hash.ToLowerInvariant()
    $expected = ([string]$record.sha256).ToLowerInvariant()
    if ($actual -ne $expected) {
        throw "SHA-256 divergente para '$ManifestName'. Esperado: $expected; obtido: $actual."
    }
}

Assert-ArchiveHash -ArchivePath $ColoredArchive -ManifestName "boss color.zip"
Assert-ArchiveHash -ArchivePath $NeutralArchive -ManifestName "boss generico"

$coloredAllowList = @(
    "colored/boss black.png",
    "colored/boss blue.png",
    "colored/boss orange.png",
    "colored/boss pink.png",
    "colored/boss purple.png",
    "colored/boss yellow.png"
)
$neutralAllowList = @(
    "neutral/BackgroundEraser_20261207_073512031.png",
    "neutral/BackgroundEraser_20261207_073945313.png"
)

$coloredAssets = @($manifest.coloredAssets | Where-Object {
    $_.status -eq "audited" -and $coloredAllowList -contains [string]$_.relativePath
})
$neutralAssets = @($manifest.neutralAssets | Where-Object {
    $_.status -eq "audited" -and $neutralAllowList -contains [string]$_.relativePath
})

if ($coloredAssets.Count -ne 6 -or $neutralAssets.Count -ne 2) {
    throw "Manifesto não corresponde à seleção aprovada: esperados 6 coloridos e 2 neutros; encontrados $($coloredAssets.Count) e $($neutralAssets.Count)."
}

$destinationRoot = Join-Path $RepositoryRoot "data\assets\pedals"
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("GT1-PedalAssets-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null
$stagedFiles = [System.Collections.Generic.List[object]]::new()

function Stage-ArchiveAssets {
    param(
        [System.IO.Compression.ZipArchive]$Archive,
        [object[]]$Assets,
        [string]$GroupName
    )

    foreach ($asset in $Assets) {
        $entry = $Archive.GetEntry([string]$asset.fileName)
        if ($null -eq $entry) {
            throw "Imagem '$($asset.fileName)' não encontrada no arquivo $GroupName."
        }

        $relativePath = [string]$asset.relativePath
        if ([System.IO.Path]::IsPathRooted($relativePath) -or $relativePath -match '(^|[\\/])\.\.([\\/]|$)') {
            throw "Caminho inseguro no manifesto: $relativePath"
        }

        $staged = Join-Path $tempRoot ([guid]::NewGuid().ToString("N") + ".png")
        $inputStream = $entry.Open()
        try {
            $outputStream = [System.IO.File]::Create($staged)
            try { $inputStream.CopyTo($outputStream) }
            finally { $outputStream.Dispose() }
        }
        finally { $inputStream.Dispose() }

        $actualHash = (Get-FileHash -LiteralPath $staged -Algorithm SHA256).Hash.ToLowerInvariant()
        $expectedHash = ([string]$asset.sha256).ToLowerInvariant()
        if ($actualHash -ne $expectedHash) {
            throw "SHA-256 divergente para '$($asset.fileName)'. Esperado: $expectedHash; obtido: $actualHash."
        }

        $target = Join-Path $destinationRoot ($relativePath -replace '/', '\')
        $stagedFiles.Add([pscustomobject]@{
            Staged = $staged
            Target = $target
            RelativePath = $relativePath
            Sha256 = $expectedHash
        })
    }
}

try {
    $colored = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $ColoredArchive).Path)
    try { Stage-ArchiveAssets -Archive $colored -Assets $coloredAssets -GroupName "colorido" }
    finally { $colored.Dispose() }

    $neutral = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $NeutralArchive).Path)
    try { Stage-ArchiveAssets -Archive $neutral -Assets $neutralAssets -GroupName "neutro" }
    finally { $neutral.Dispose() }

    # Validate every existing destination before copying any staged file.
    foreach ($file in $stagedFiles) {
        if (Test-Path -LiteralPath $file.Target -PathType Leaf) {
            $existingHash = (Get-FileHash -LiteralPath $file.Target -Algorithm SHA256).Hash.ToLowerInvariant()
            if ($existingHash -ne $file.Sha256) {
                throw "O destino já existe com conteúdo diferente; nenhum arquivo foi sobrescrito: $($file.Target)"
            }
        }
    }

    foreach ($file in $stagedFiles) {
        if (Test-Path -LiteralPath $file.Target -PathType Leaf) {
            Write-Host "Já instalado e validado: $($file.RelativePath)"
            continue
        }

        $targetDirectory = Split-Path -Parent $file.Target
        New-Item -ItemType Directory -Force -Path $targetDirectory | Out-Null
        Move-Item -LiteralPath $file.Staged -Destination $file.Target
        Write-Host "Instalado e validado: $($file.RelativePath)"
    }

    Write-Host ""
    Write-Host "Concluído: oito PNGs selecionados e validados por SHA-256 (seis coloridos e dois neutros)."
    Write-Host "A variante verde em quarentena e os quatro neutros reservados não foram instalados."
    Write-Host "Os arquivos ZIP de origem não foram alterados."
}
finally {
    if (Test-Path -LiteralPath $tempRoot) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force
    }
}
