# Starts OpenCode in the FateInUSA project, so project instructions are loaded.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

if (-not (Get-Command opencode -ErrorAction SilentlyContinue)) {
    throw 'OpenCode is not available in PATH. Reopen PowerShell after installing it.'
}

if (-not $env:OPENAI_API_KEY) {
    Write-Host 'OPENAI_API_KEY is not set for this terminal. Run /connect in OpenCode or set it only in your local environment.' -ForegroundColor Yellow
}

opencode
