[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('setup', 'start', 'stop')]
    [string]$Action
)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$uiPath = Join-Path (Split-Path $root -Parent) 'BusinessOS_UI'
$scripts = Join-Path $root 'deploy\scripts'

function Assert-Command {
    param([string]$Name, [string]$Hint)
    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "$Name was not found. $Hint"
    }
}
function Invoke-ProjectScript {
    param([string]$Path, [string[]]$Arguments)
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $Path @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw ('Command failed with exit code {0}: {1} {2}' -f $LASTEXITCODE, $Path, ($Arguments -join ' '))
    }
}

switch ($Action) {
    'setup' {
        Assert-Command -Name 'git' -Hint 'Install Git for Windows.'
        Assert-Command -Name 'dotnet' -Hint 'Install the .NET 10 SDK.'
        Assert-Command -Name 'docker' -Hint 'Install Docker Desktop and start it.'
        $sdk = (& dotnet --list-sdks | Out-String)
        if ($sdk -notmatch '(?m)^10\.') {
            throw 'The .NET 10 SDK is required. Install it from https://dotnet.microsoft.com/download/dotnet/10.0.'
        }
        if (-not (Test-Path (Join-Path $root 'BusinessOS.slnx'))) {
            throw 'Run this script from a valid BusinessOS repository checkout.'
        }
        if (-not (Test-Path $uiPath)) {
            throw "The Angular repository must be cloned beside BusinessOS at $uiPath. Clone https://github.com/aliahsan9/BusinessOS_UI.git there."
        }
        Write-Host 'Creating ignored local environment files and localhost certificate...'
        Invoke-ProjectScript -Path (Join-Path $scripts 'setup-local.ps1') -Arguments @()
        Write-Host ''
        Write-Host 'Setup complete. Start Docker Desktop, then run: .\dev.ps1 start'
        Write-Host 'The default workflow uses Docker for the API, Angular, Qdrant, and an isolated SQL Server database.'
        Write-Host 'An OpenAI API key is optional; AI-backed features that require paid API calls will remain unavailable without one.'
    }
    'start' {
        Assert-Command -Name 'docker' -Hint 'Install Docker Desktop and start it.'
        if (-not (Test-Path (Join-Path $root 'deploy\env\.env.dev'))) {
            throw 'Local configuration is missing. Run .\dev.ps1 setup first.'
        }
        if (-not (Test-Path $uiPath)) {
            throw "The Angular repository is missing. Clone it beside BusinessOS at $uiPath."
        }
        & docker info *> $null
        if ($LASTEXITCODE -ne 0) {
            throw 'Docker is not running. Start Docker Desktop, wait until its engine is ready, and try again.'
        }
        Write-Host 'Starting development dependencies and checking database migrations...'
        & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $scripts 'start-env.ps1') -Environment dev
        $startCode = $LASTEXITCODE
        if ($startCode -eq 2) {
            Write-Host ''
            Write-Host 'Applying migrations to the isolated BusinessOS_DockerDev database...'
            Invoke-ProjectScript -Path (Join-Path $scripts 'migrate-db.ps1') -Arguments @('-Environment', 'dev', '-Action', 'update')
            Write-Host ''
            Write-Host 'Starting the API and Angular containers...'
            Invoke-ProjectScript -Path (Join-Path $scripts 'start-env.ps1') -Arguments @('-Environment', 'dev')
        }
        elseif ($startCode -ne 0) {
            throw "The development environment did not start (exit code $startCode). Review the output and docs/DEVELOPER_ONBOARDING.md."
        }
        Write-Host ''
        Write-Host 'BusinessOS development environment is ready:'
        Write-Host '  Frontend: http://127.0.0.1:4200'
        Write-Host '  API:      http://127.0.0.1:5162'
        Write-Host '  Scalar:   http://127.0.0.1:5162/scalar'
        Write-Host '  Qdrant:   http://127.0.0.1:6333/dashboard'
        Write-Host 'Stop it with: .\dev.ps1 stop'
    }
    'stop' {
        Assert-Command -Name 'docker' -Hint 'Install Docker Desktop and start it.'
        if (-not (Test-Path (Join-Path $root 'deploy\env\.env.dev'))) {
            Write-Host 'No local dev environment file found; nothing to stop.'
            exit 0
        }
        Invoke-ProjectScript -Path (Join-Path $scripts 'stop-env.ps1') -Arguments @('-Environment', 'dev')
        Write-Host 'Development containers stopped. Named volumes and local database/vector data were preserved.'
    }
}
