param()

$ErrorActionPreference = 'Stop'
$previewRoot = $PSScriptRoot
$repoRoot = Split-Path -Parent $previewRoot
$bootstrap = Join-Path $previewRoot 'Bootstrap.ps1'
$heroRoot = Join-Path $repoRoot 'Dependencies\hero-studio'
$packagesRoot = Join-Path $heroRoot 'src\client\unity\Packages'
$resolver = Join-Path $heroRoot 'tools\hero-studio-capability-packages.ps1'
$hostRoot = Join-Path $previewRoot 'Unity\Packages'

. $resolver

$script:passed = 0
function Assert-True([bool]$condition, [string]$message) {
    if (-not $condition) { throw "ASSERT: $message" }
    $script:passed++
}
function Assert-JunctionTarget([string]$name, [string]$expected) {
    $path = Join-Path $hostRoot $name
    Assert-True (Test-Path -LiteralPath $path) "$name junction exists"
    $item = Get-Item -LiteralPath $path -Force
    Assert-True (($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0) "$name is a junction/reparse point"
    $target = [IO.Path]::GetFullPath([string](@($item.Target) | Select-Object -First 1))
    Assert-True ([string]::Equals($target, [IO.Path]::GetFullPath($expected), [StringComparison]::OrdinalIgnoreCase)) "$name targets provider package"
}

$expected = @(Resolve-HeroStudioCapabilityClosure -PackagesRoot $packagesRoot -RootPackages @('hero.studio'))
Assert-True ($expected.Count -gt 1) 'compatibility aggregate resolves sibling capability packages'
Assert-True ($expected -contains 'hero.studio.voxel') 'compatibility closure contains Hero.Voxel capability'

& $bootstrap | Out-Null
foreach ($name in $expected) {
    Assert-JunctionTarget $name (Join-Path $packagesRoot $name)
}

& $bootstrap | Out-Null
& $bootstrap -VerifyOnly | Out-Null
$script:passed += 2

$repairName = 'hero.studio.camera'
$repairPath = Join-Path $hostRoot $repairName
Remove-Item -LiteralPath $repairPath -Force
New-Item -ItemType Junction -Path $repairPath -Target (Join-Path $packagesRoot 'hero.studio.core') | Out-Null
& $bootstrap | Out-Null
Assert-JunctionTarget $repairName (Join-Path $packagesRoot $repairName)

$staleName = 'hero.studio.bootstrap-stale-test'
$stalePath = Join-Path $hostRoot $staleName
if (Test-Path -LiteralPath $stalePath) { Remove-Item -LiteralPath $stalePath -Force -Recurse }
New-Item -ItemType Junction -Path $stalePath -Target (Join-Path $packagesRoot 'hero.studio.core') | Out-Null
$verifyFailed = $false
try { & $bootstrap -VerifyOnly | Out-Null } catch { $verifyFailed = $true }
Assert-True $verifyFailed 'verify-only rejects stale generated Hero Studio junction'
& $bootstrap | Out-Null
Assert-True (-not (Test-Path -LiteralPath $stalePath)) 'normal bootstrap removes stale generated Hero Studio junction'

$nonLinkName = 'hero.studio.bootstrap-nonlink-test'
$nonLinkPath = Join-Path $hostRoot $nonLinkName
if (Test-Path -LiteralPath $nonLinkPath) { Remove-Item -LiteralPath $nonLinkPath -Force -Recurse }
New-Item -ItemType Directory -Path $nonLinkPath | Out-Null
$sentinel = Join-Path $nonLinkPath 'sentinel.txt'
Set-Content -LiteralPath $sentinel -Value 'keep'
$nonLinkFailed = $false
try { & $bootstrap | Out-Null } catch { $nonLinkFailed = $true }
Assert-True $nonLinkFailed 'bootstrap rejects a non-link Hero Studio package path'
Assert-True (Test-Path -LiteralPath $sentinel -PathType Leaf) 'bootstrap preserves non-link package contents'
Remove-Item -LiteralPath $nonLinkPath -Force -Recurse

& $bootstrap | Out-Null
& $bootstrap -VerifyOnly | Out-Null
$script:passed += 2

Write-Output "PASS Preview bootstrap tests: $script:passed assertions"
