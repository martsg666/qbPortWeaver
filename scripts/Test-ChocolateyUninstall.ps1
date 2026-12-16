<#
.SYNOPSIS
    Uninstalls the locally installed qbPortWeaver Chocolatey package.

.DESCRIPTION
    Companion to Test-ChocolateyInstall.ps1. Run this after testing the install
    to cleanly remove the package via Chocolatey.

    Run this script from an elevated PowerShell window: the install is machine-wide.

.EXAMPLE
    .\scripts\Test-ChocolateyUninstall.ps1
#>

#Requires -RunAsAdministrator

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

choco uninstall qbportweaver -y
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
