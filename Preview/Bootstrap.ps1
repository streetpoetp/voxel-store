param(
    [switch]$VerifyOnly
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$heroRoot = Join-Path $repoRoot 'Dependencies\hero-studio'
$lockPath = Join-Path $repoRoot 'toolchain\hero-voxel.lock.yaml'

function Read-LockScalar([string]$name) {
    $line = Get-Content $lockPath |
        Where-Object { $_ -match ("^" + [regex]::Escape($name) + ":\s*(.+)$") } |
        Select-Object -First 1
    if (-not $line) {
        throw "Missing '$name' in $lockPath"
    }
    return ($line -replace ("^" + [regex]::Escape($name) + ":\s*"), '').Trim()
}

function Get-SemanticWorkflowHash([string]$path) {
    $text = [IO.File]::ReadAllText($path)
    $normalized = $text.Replace(
        'Packages/hero.studio.voxel/hero.voxel',
        'Packages/hero.studio/hero.voxel').Replace(
        'Packages/hero.studio.voxel',
        'Packages/hero.studio/hero.voxel')
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        $bytes = [Text.Encoding]::UTF8.GetBytes($normalized)
        return -join ($sha.ComputeHash($bytes) | ForEach-Object { $_.ToString('x2') })
    }
    finally {
        $sha.Dispose()
    }
}

function Get-JunctionTarget([IO.FileSystemInfo]$item) {
    $target = @($item.Target) | Select-Object -First 1
    if ([string]::IsNullOrWhiteSpace([string]$target)) {
        throw "Package junction has no target: $($item.FullName)"
    }
    return [IO.Path]::GetFullPath([string]$target)
}

function Ensure-PackageJunction(
    [string]$packageName,
    [string]$sourcePath,
    [string]$hostRoot,
    [switch]$VerifyOnlyMode) {

    $linkPath = Join-Path $hostRoot $packageName
    $expectedTarget = [IO.Path]::GetFullPath($sourcePath)

    if (Test-Path -LiteralPath $linkPath) {
        $item = Get-Item -LiteralPath $linkPath -Force
        if (($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -eq 0) {
            throw "Refusing to replace non-link Unity package path: $linkPath"
        }

        $actualTarget = Get-JunctionTarget $item
        if ([string]::Equals(
            $actualTarget,
            $expectedTarget,
            [StringComparison]::OrdinalIgnoreCase)) {
            return
        }

        if ($VerifyOnlyMode) {
            throw "Hero Studio package junction target mismatch for '$packageName'. expected=$expectedTarget actual=$actualTarget"
        }

        Remove-Item -LiteralPath $linkPath -Force
    }

    if ($VerifyOnlyMode) {
        throw "Hero Studio embedded package junction is missing: $linkPath"
    }

    New-Item -ItemType Junction -Path $linkPath -Target $expectedTarget | Out-Null
}

if (-not (Test-Path $lockPath)) {
    throw "Hero.Voxel lock not found: $lockPath"
}

$providerIdentity = Read-LockScalar 'heroStudioRevision'
$expectedWorkflowHash = Read-LockScalar 'workflowSha256'
$workflowRelative = Read-LockScalar 'workflow'

if (-not (Test-Path $heroRoot)) {
    throw 'Hero Studio provider is missing at Dependencies/hero-studio.'
}

$workflowPath = Join-Path $heroRoot (
    $workflowRelative.Replace('/', [IO.Path]::DirectorySeparatorChar))
if (-not (Test-Path $workflowPath)) {
    throw "Pinned Hero.Voxel workflow is missing: $workflowPath"
}
$actualWorkflowHash = Get-SemanticWorkflowHash $workflowPath
if (-not [string]::Equals(
    $actualWorkflowHash,
    $expectedWorkflowHash,
    [StringComparison]::OrdinalIgnoreCase)) {
    throw "Hero.Voxel workflow fingerprint mismatch. expected=$expectedWorkflowHash actual=$actualWorkflowHash"
}

$packagesSourceRoot = Join-Path $heroRoot 'src\client\unity\Packages'
$resolverPath = Join-Path $heroRoot 'tools\hero-studio-capability-packages.ps1'
if (-not (Test-Path -LiteralPath $resolverPath -PathType Leaf)) {
    throw "Hero Studio capability package resolver is missing: $resolverPath"
}
. $resolverPath

$capabilityRoots = @(
    'hero.studio.build',
    'hero.studio.camera',
    'hero.studio.voxel.game',
    'hero.studio.voxel.workbench'
)
$packageNames = @(
    Resolve-HeroStudioCapabilityClosure `
        -PackagesRoot $packagesSourceRoot `
        -RootPackages $capabilityRoots)
foreach ($capabilityRoot in $capabilityRoots) {
    if ($packageNames -notcontains $capabilityRoot) {
        throw "Hero Studio capability closure did not contain '$capabilityRoot'."
    }
}

$packageHostRoot = Join-Path $PSScriptRoot 'Unity\Packages'
$expectedNames = [Collections.Generic.HashSet[string]]::new(
    [StringComparer]::OrdinalIgnoreCase)

foreach ($packageName in $packageNames) {
    [void]$expectedNames.Add([string]$packageName)
    $packageSource = Join-Path $packagesSourceRoot ([string]$packageName)
    $packageJson = Join-Path $packageSource 'package.json'
    if (-not (Test-Path -LiteralPath $packageJson -PathType Leaf)) {
        throw "Pinned Hero Studio Unity package is missing: $packageJson"
    }

    Ensure-PackageJunction -packageName ([string]$packageName) -sourcePath $packageSource -hostRoot $packageHostRoot -VerifyOnlyMode:$VerifyOnly
}

foreach ($item in @(Get-ChildItem -LiteralPath $packageHostRoot -Force -Directory |
        Where-Object { $_.Name.StartsWith('hero.studio', [StringComparison]::OrdinalIgnoreCase) })) {
    if ($expectedNames.Contains($item.Name)) {
        continue
    }
    if (($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -eq 0) {
        throw "Refusing to remove non-link Hero Studio package path outside the resolved closure: $($item.FullName)"
    }
    if ($VerifyOnly) {
        throw "Unexpected stale Hero Studio package junction outside the resolved closure: $($item.FullName)"
    }
    Remove-Item -LiteralPath $item.FullName -Force
}

Write-Output "verified Hero Studio provider contract $providerIdentity"
Write-Output "embedded Hero Studio compatibility closure ($($packageNames.Count) packages) from $packagesSourceRoot"
