<#
.SYNOPSIS
  Verifies local development environment for Order Management System.
.DESCRIPTION
  Checks versions (Node, npm, Angular CLI, dotnet), Docker containers (postgres, keycloak),
  Keycloak availability, backend API responsiveness, frontend dependencies, and database presence.
.NOTES
  Run from any location in an elevated PowerShell if Docker or Node need admin access.
#>

$ErrorActionPreference = 'SilentlyContinue'

function Write-Status($Label, $Value, [ConsoleColor]$Color = 'Gray') {
  $prev = $Host.UI.RawUI.ForegroundColor
  $Host.UI.RawUI.ForegroundColor = $Color
  Write-Host ("{0,-30} {1}" -f $Label, $Value)
  $Host.UI.RawUI.ForegroundColor = $prev
}

function Test-Command($Name) { Get-Command $Name -ErrorAction SilentlyContinue }
function Http-Get($Url) {
  try { Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 5 } catch { $null }
}

Write-Host "=== OMS Environment Verification ===" -ForegroundColor Cyan

# Paths
$root = Split-Path $PSScriptRoot -Parent
$frontend = Join-Path $root 'frontend'
$backend = Join-Path $root 'backend/OrderManagement.API'

## Node / npm
$nodeCmd = Test-Command node
if ($nodeCmd) {
  $nodeVersion = node -v 2>$null
  $nodeColor = 'Yellow'
  if ($nodeVersion -match '^v(\d+)') {
    try { $major = [int]$Matches[1]; if ($major -ge 18) { $nodeColor = 'Green' } } catch { }
  }
  Write-Status 'Node.js Version' ($nodeVersion) $nodeColor
} else {
  Write-Status 'Node.js Version' 'NOT INSTALLED' 'Red'
}

$npmCmd = Test-Command npm
if ($npmCmd) {
  $npmVersion = npm -v 2>$null
  Write-Status 'npm Version' $npmVersion 'Green'
} else {
  Write-Status 'npm Version' 'NOT INSTALLED' 'Red'
}

# Angular CLI
$ngCmd = Test-Command ng
if ($ngCmd) {
  $ngv = (ng version 2>$null | Select-String -Pattern 'Angular CLI').ToString()
  Write-Status 'Angular CLI' ($ngv -replace '\s+', ' ') 'Green'
} else {
  Write-Status 'Angular CLI' 'NOT INSTALLED (npm i -g @angular/cli)' 'Yellow'
}

## .NET SDK
$dotnetCmd = Test-Command dotnet
if ($dotnetCmd) {
  $dotnetVersion = dotnet --version 2>$null
  $dotnetColor = 'Yellow'
  try {
    if ([version]$dotnetVersion -ge [version]'8.0.0') { $dotnetColor = 'Green' }
  } catch { }
  Write-Status '.NET SDK Version' $dotnetVersion $dotnetColor
} else {
  Write-Status '.NET SDK Version' 'NOT INSTALLED' 'Red'
}

# Docker
$dockerCmd = Test-Command docker
if ($dockerCmd) {
  $dockerInfo = docker info 2>$null
  if ($dockerInfo) {
    Write-Status 'Docker Available' 'Yes' 'Green'
  } else {
    Write-Status 'Docker Available' 'No' 'Red'
  }
  $containers = docker ps --format '{{.Names}}:{{.Status}}'
  $pgRunning = ($containers | Select-String 'oms-postgres')
  $kcRunning = ($containers | Select-String 'oms-keycloak')
  if ($pgRunning) {
    Write-Status 'Container oms-postgres' 'Running' 'Green'
  } else {
    Write-Status 'Container oms-postgres' 'Missing' 'Red'
  }
  if ($kcRunning) {
    Write-Status 'Container oms-keycloak' 'Running' 'Green'
  } else {
    Write-Status 'Container oms-keycloak' 'Missing' 'Red'
  }
} else {
  Write-Status 'Docker' 'NOT INSTALLED' 'Red'
}

# Keycloak health (basic page fetch)
$keycloak = Http-Get 'http://localhost:8080'
if ($keycloak) {
  Write-Status 'Keycloak Reachable' 'Yes' 'Green'
} else {
  Write-Status 'Keycloak Reachable' 'No' 'Yellow'
}

# Backend build & basic endpoint test
if (Test-Path $backend) {
  Write-Host "Building backend..." -ForegroundColor DarkCyan
  $buildResult = dotnet build $backend -c Debug --nologo 2>$null
  $buildOk = $LASTEXITCODE -eq 0
  if ($buildOk) {
    Write-Status 'Backend Build' 'Succeeded' 'Green'
  } else {
    Write-Status 'Backend Build' 'Failed' 'Red'
  }

  $orders = Http-Get 'http://localhost:5000/api/orders'
  if ($orders) {
    $code = $orders.StatusCode
    $color = 'Yellow'
    if ($code -eq 401 -or $code -eq 200) { $color = 'Green' }
    Write-Status 'API /api/orders (unauth)' $code $color
  } else {
    Write-Status 'API /api/orders (unauth)' 'No Response' 'Yellow'
  }
} else {
  Write-Status 'Backend Path' 'Missing' 'Red'
}

# Frontend dependency check
if (Test-Path $frontend) {
  $nodeModules = Test-Path (Join-Path $frontend 'node_modules')
  if ($nodeModules) {
    Write-Status 'Frontend node_modules' 'Present' 'Green'
  } else {
    Write-Status 'Frontend node_modules' 'Missing (run npm install)' 'Yellow'
  }
  $envDev = Test-Path (Join-Path $frontend 'src/environments/environment.development.ts')
  if ($envDev) {
    Write-Status 'Env development file' 'Present' 'Green'
  } else {
    Write-Status 'Env development file' 'Missing' 'Yellow'
  }
} else {
  Write-Status 'Frontend Path' 'Missing' 'Red'
}

# Postgres database verification (requires running container)
if ($dockerCmd -and ($containers | Select-String 'oms-postgres')) {
  $dbList = docker exec oms-postgres psql -U postgres -lqt 2>$null
  $hasOM = $dbList -match 'ordermanagement'
  $hasKC = $dbList -match 'keycloak'
  if ($hasOM) { Write-Status 'DB ordermanagement' 'Present' 'Green' } else { Write-Status 'DB ordermanagement' 'Missing' 'Red' }
  if ($hasKC) { Write-Status 'DB keycloak' 'Present' 'Green' } else { Write-Status 'DB keycloak' 'Missing' 'Red' }
}

Write-Host "=========================================" -ForegroundColor Cyan
Write-Host "Legend: Green=OK, Yellow=Warning/Needs Attention, Red=Missing/Failure" -ForegroundColor Gray
Write-Host "Next: Upgrade Node if below 18.13, run 'npm install', start backend & frontend." -ForegroundColor Gray
