# Publish MiniEscape3D to GitHub using a Personal Access Token (PAT).
# This script does NOT need gh CLI. It creates the repo via GitHub REST API and pushes.
#
# Run:
#   powershell -ExecutionPolicy Bypass -File .\push-with-pat.ps1
#
# You need a PAT with 'repo' scope. Create one at:
#   https://github.com/settings/tokens  (Settings -> Developer settings -> Tokens classic)

$ErrorActionPreference = "Stop"
$repoDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoName = "MiniEscape3D"
Set-Location $repoDir

Write-Host "=== MiniEscape3D -> GitHub (PAT mode) ===" -ForegroundColor Cyan

# 1. Network check
Write-Host "[1/5] Checking network..." -ForegroundColor Yellow
try {
    $null = Resolve-DnsName api.github.com -ErrorAction Stop
    Write-Host "      DNS OK" -ForegroundColor Green
} catch {
    Write-Host "      DNS FAILED - enable your network/VPN first." -ForegroundColor Red
    Read-Host "Press Enter to exit"; exit 1
}

# 2. PAT
$patSec = Read-Host "Paste your GitHub PAT (repo scope)" -AsSecureString
$pat = [System.Net.NetworkCredential]::new("", $patSec).Password

$headers = @{
    "Authorization" = "token $pat"
    "Accept"        = "application/vnd.github+json"
    "User-Agent"    = "MiniEscape3D-Publisher"
}

# 3. Identify user
Write-Host "[2/5] Identifying GitHub account..." -ForegroundColor Yellow
try {
    $me = Invoke-RestMethod -Uri "https://api.github.com/user" -Headers $headers -Method Get
    $username = $me.login
    Write-Host "      Logged in as: $username" -ForegroundColor Green
} catch {
    Write-Host "      Auth failed: $($_.Exception.Message)" -ForegroundColor Red
    Read-Host "Press Enter to exit"; exit 1
}

# 4. Create repo (idempotent: reuse if exists)
Write-Host "[3/5] Creating repo '$repoName'..." -ForegroundColor Yellow
try {
    $body = @{ name = $repoName; description = "A 3D mini escape room game made with Unity"; private = $false } | ConvertTo-Json
    $repo = Invoke-RestMethod -Uri "https://api.github.com/user/repos" -Headers $headers -Method Post -Body $body
    Write-Host "      Created: $($repo.html_url)" -ForegroundColor Green
} catch {
    if ($_.Exception.Response.StatusCode -eq 422) {
        Write-Host "      Repo already exists, reusing it." -ForegroundColor Yellow
    } else {
        Write-Host "      Create failed: $($_.Exception.Message)" -ForegroundColor Red
        Read-Host "Press Enter to exit"; exit 1
    }
}

# 5. Configure remote with token embedded (git can then push without extra login)
Write-Host "[4/5] Configuring remote..." -ForegroundColor Yellow
$remoteUrl = "https://$username`:$pat@github.com/$username/$repoName.git"
git remote remove origin 2>$null
git remote add origin $remoteUrl
git branch -M main

# 6. Push
Write-Host "[5/5] Pushing commit efde637..." -ForegroundColor Yellow
git push -u origin main
if ($LASTEXITCODE -eq 0) {
    # Remove token from remote config for safety
    git remote set-url origin "https://github.com/$username/$repoName.git"
    Write-Host ""
    Write-Host "SUCCESS!" -ForegroundColor Green
    Write-Host "Repo: https://github.com/$username/$repoName" -ForegroundColor Green
} else {
    Write-Host "Push failed. Check PAT scope includes 'repo'." -ForegroundColor Red
}
Read-Host "Press Enter to exit"
