<#
.SYNOPSIS
    Builds qbPortWeaver from source and produces a Chocolatey .nupkg ready for publishing.

.DESCRIPTION
    This script mirrors the CI build-release.yml pipeline locally:
      1. Resolves the version from qbPortWeaver.csproj (or -Version parameter)
      2. Publishes both projects and builds the MSI installer (Build-LocalMsi.ps1)
      3. Computes the SHA256 checksum of the local MSI
      4. Stamps the version, expected GitHub download URL, and checksum into a
         temporary copy of the choco/ package source files
      5. Installs the community validation extension (idempotent) and runs
         `choco pack` - the extension hooks in and validates automatically

    The choco/ source files are NOT permanently modified - all edits are written
    to a temp staging directory that is cleaned up after packing.

    To push the resulting .nupkg to the Chocolatey Community Repository, run:
      choco push <path-to.nupkg> --source https://push.chocolatey.org/ --api-key <key>

.PARAMETER Version
    The version string to stamp into the build.
    Defaults to the version defined in qbPortWeaver.csproj.

.PARAMETER OutputDirectory
    Where to write the .nupkg file. Defaults to the choco/ folder, where .nupkg files are gitignored.

.EXAMPLE
    # Build and pack using the version from qbPortWeaver.csproj
    .\scripts\Build-ChocolateyPackage.ps1

.EXAMPLE
    # Build and pack with an explicit version override
    .\scripts\Build-ChocolateyPackage.ps1 -Version <version>
#>

[CmdletBinding()]
param(
    [string] $Version         = '',
    [string] $OutputDirectory = ''
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repoRoot   = Split-Path -Parent $PSScriptRoot
$chocoSrc   = Join-Path $repoRoot 'choco'
$outputDir  = if ($OutputDirectory) { $OutputDirectory } else { $chocoSrc }
$stagingDir = Join-Path ([System.IO.Path]::GetTempPath()) "qbPortWeaver-choco-$([System.Guid]::NewGuid().ToString('N'))"

function Show-Step([string]$msg) { Write-Host "`n==> $msg" -ForegroundColor Cyan }
function Show-Ok([string]$msg)   { Write-Host "    $msg"   -ForegroundColor Green }

# ---------------------------------------------------------------------------
# Step 1: Resolve version from csproj if not provided
# ---------------------------------------------------------------------------
Show-Step 'Resolving version...'

if (-not $Version) {
    $csprojPath = Join-Path $repoRoot 'qbPortWeaver\qbPortWeaver.csproj'
    $match = Select-String -Path $csprojPath -Pattern '<Version>([^<]+)</Version>'
    if (-not $match) {
        throw "Could not find <Version> in qbPortWeaver.csproj. Pass -Version explicitly."
    }
    $Version = $match.Matches[0].Groups[1].Value
}

$tag         = "v$Version"
$assetName   = "qbPortWeaver_${Version}_Setup.msi"
$downloadUrl = "https://github.com/martsg666/qbPortWeaver/releases/download/$tag/$assetName"

Show-Ok "Version : $Version"
Show-Ok "Tag     : $tag"

# ---------------------------------------------------------------------------
# Step 2: Publish both projects and build the MSI installer
#         Delegated to Build-LocalMsi.ps1, which throws if any part of it fails.
#         Output: installer\qbPortWeaver_{version}_Setup.msi
# ---------------------------------------------------------------------------
& (Join-Path $PSScriptRoot 'Build-LocalMsi.ps1') -Version $Version

$setupMsi = Join-Path $repoRoot "installer\$assetName"
if (-not (Test-Path $setupMsi)) { throw "Expected installer not found: $setupMsi" }

# ---------------------------------------------------------------------------
# Step 3: Compute SHA256 checksum of the local MSI
# ---------------------------------------------------------------------------
Show-Step 'Computing installer checksum...'

$checksum = (Get-FileHash -Path $setupMsi -Algorithm SHA256).Hash.ToUpper()

Show-Ok "SHA256    : $checksum"
Show-Ok "URL       : $downloadUrl"

# ---------------------------------------------------------------------------
# Step 4: Stage package source and stamp placeholders
# ---------------------------------------------------------------------------
Show-Step 'Staging and stamping Chocolatey package source...'

Copy-Item -Recurse -Path $chocoSrc -Destination $stagingDir
try {
    $nuspecPath  = Join-Path $stagingDir 'qbPortWeaver.nuspec'
    $installPath = Join-Path $stagingDir 'tools\chocolateyInstall.ps1'

    (Get-Content $nuspecPath  -Encoding utf8) -replace 'TEMPLATE_VERSION',  $Version      | Set-Content $nuspecPath  -Encoding utf8
    (Get-Content $installPath -Encoding utf8) -replace 'TEMPLATE_URL',      $downloadUrl `
                               -replace 'TEMPLATE_CHECKSUM', $checksum      | Set-Content $installPath -Encoding utf8

    Show-Ok "Placeholders stamped"

    # Verify no TEMPLATE_ placeholders survived the substitution
    $unreplaced = $false
    foreach ($f in @($nuspecPath, $installPath)) {
        if (Select-String -Path $f -Pattern 'TEMPLATE_' -Quiet) {
            Write-Host "    Unreplaced TEMPLATE_ placeholder in: $f" -ForegroundColor Red
            $unreplaced = $true
        }
    }
    if ($unreplaced) { throw 'Unreplaced TEMPLATE_ placeholders found - stamping failed.' }

    # ---------------------------------------------------------------------------
    # Step 5: Install community validation extension + pack
    #         The extension hooks into choco pack and runs validation rules
    #         automatically - no separate validate command needed in v2.x.
    # ---------------------------------------------------------------------------
    Show-Step 'Installing community validation extension and packing...'

    # Install the community validation extension if not already present (idempotent).
    # When installed, it automatically validates the package during choco pack.
    choco install chocolatey-community-validation.extension --version 0.2.0 -y --no-progress
    if ($LASTEXITCODE -ne 0) { throw 'Failed to install chocolatey-community-validation.extension.' }

    choco pack $nuspecPath --output-directory $outputDir
    if ($LASTEXITCODE -ne 0) { throw 'choco pack failed.' }
} finally {
    Remove-Item -Recurse -Force $stagingDir -ErrorAction SilentlyContinue
}

$nupkg = Get-Item (Join-Path $outputDir "qbportweaver.$Version.nupkg")
Show-Ok "Package   : $($nupkg.FullName)"

Write-Host "`nTo push to the Chocolatey Community Repository, run:" -ForegroundColor Yellow
Write-Host "  choco push '$($nupkg.FullName)' --source https://push.chocolatey.org/ --api-key <key>" -ForegroundColor Yellow
Write-Host "`nDone." -ForegroundColor Green
