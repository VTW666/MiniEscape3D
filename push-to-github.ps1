# One-click script to publish MiniEscape3D to GitHub.
# Usage:
#   1. Make sure you have internet access (test: ping github.com)
#   2. Right-click this file -> "Run with PowerShell", or run in PowerShell:
#        powershell -ExecutionPolicy Bypass -File .\push-to-github.ps1
#   3. Follow the prompts. When asked, log in via browser or paste a PAT.

$ErrorActionPreference = "Stop"
$repoDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoName = "MiniEscape3D"

Write-Host "=== MiniEscape3D -> GitHub ===" -ForegroundColor Cyan
Set-Location $repoDir

# 1. Network check
Write-Host "[1/5] Checking network..." -ForegroundColor Yellow
try {
    $null = Resolve-DnsName github.com -ErrorAction Stop
    Write-Host "      DNS OK" -ForegroundColor Green
} catch {
    Write-Host "      DNS FAILED - check your network/VPN, then retry." -ForegroundColor Red
    Write-Host "      If you use a VPN/proxy, enable it before running this script." -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

# 2. GitHub login via Git Credential Manager
Write-Host "[2/5] GitHub login (a browser window will open)..." -ForegroundColor Yellow
Write-Host "      If the browser does not open, choose PAT mode below."
$choice = Read-Host "      Login mode: [1] browser  [2] PAT token  (default 1)"
if ([string]::IsNullOrWhiteSpace($choice)) { $choice = "1" }

if ($choice -eq "2") {
    $pat = Read-Host "      Paste your GitHub Personal Access Token (repo scope)" -AsSecureString
    $patPlain = [System.Net.NetworkCredential]::new("", $pat).Password
    & git credential-manager github login --pat $patPlain
} else {
    $env:GIT_TERMINAL_PROMPT = "1"
    & git credential-manager github login --browser
}

# 3. Verify login
Write-Host "[3/5] Verifying GitHub account..." -ForegroundColor Yellow
$accounts = & git credential-manager github list 2>&1
Write-Host $accounts
$user = $accounts | Select-String -Pattern '^\s*[A-Za-z0-9_-]+\s*$' | Select-Object -First 1
if (-not $user) {
    Write-Host "      Login not confirmed. Try again." -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}
$username = $user.ToString().Trim()

# 4. Create remote repo via GitHub API (using stored GCM token is not direct, so use gh if available)
Write-Host "[4/5] Creating remote repository '$repoName'..." -ForegroundColor Yellow
$gh = Get-Command gh -ErrorAction SilentlyContinue
if ($gh) {
    & gh repo create $repoName --public --source=. --remote=origin --push 2>&1
    Write-Host "      Created and pushed via gh CLI." -ForegroundColor Green
} else {
    Write-Host "      GitHub CLI (gh) not found. Creating repo manually via API..." -ForegroundColor Yellow
    Write-Host "      -> Opening https://github.com/new in browser."
    Start-Process "https://github.com/new"
    Write-Host "      Please create an EMPTY public repo named '$repoName'."
    $repoUrl = Read-Host "      Paste the repo HTTPS URL (e.g. https://github.com/$username/$repoName.git)"
    git remote remove origin 2>$null
    git remote add origin $repoUrl
}

# 5. Push
Write-Host "[5/5] Pushing..." -ForegroundColor Yellow
& git branch -M main
& git push -u origin main
if ($LASTEXITCODE -eq 0) {
    Write-Host "DONE! Pushed to: $repoUrl" -ForegroundColor Green
} else {
    Write-Host "Push failed. Check the URL/credentials and retry." -ForegroundColor Red
}
Read-Host "Press Enter to exit"
