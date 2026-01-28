# Validation Script for GitHub Actions Setup
# This script checks if your setup is ready for CI/CD deployment

Write-Host "=" -ForegroundColor Cyan
Write-Host "GitHub Actions Setup Validation" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host ""

$allGood = $true

# Check 1: Project file has optional appsettings
Write-Host "[1/5] Checking TravelAgent.csproj..." -ForegroundColor Yellow
if (Test-Path "TravelAgent/TravelAgent.csproj") {
    $csprojContent = Get-Content "TravelAgent/TravelAgent.csproj" -Raw
    if ($csprojContent -match 'Condition="Exists\(''appsettings\.Development\.json''\)"') {
        Write-Host "  ? appsettings.Development.json is optional (Good!)" -ForegroundColor Green
    } else {
        Write-Host "  ? appsettings.Development.json is not marked as optional" -ForegroundColor Red
        Write-Host "     Run the fix: Update TravelAgent.csproj with Condition attribute" -ForegroundColor Yellow
        $allGood = $false
    }
} else {
    Write-Host "  ? TravelAgent.csproj not found" -ForegroundColor Red
    $allGood = $false
}
Write-Host ""

# Check 2: GitHub workflow exists
Write-Host "[2/5] Checking GitHub Actions workflow..." -ForegroundColor Yellow
if (Test-Path ".github/workflows/deploy-m365-agent.yml") {
    Write-Host "  ? Workflow file exists" -ForegroundColor Green
    
    $workflowContent = Get-Content ".github/workflows/deploy-m365-agent.yml" -Raw
    if ($workflowContent -match "appsettings\.Production\.json") {
        Write-Host "  ? Workflow creates production configuration" -ForegroundColor Green
    } else {
        Write-Host "  ??  Workflow doesn't create production configuration" -ForegroundColor Yellow
        Write-Host "     Consider updating the workflow file" -ForegroundColor Yellow
    }
} else {
    Write-Host "  ? Workflow file not found" -ForegroundColor Red
    $allGood = $false
}
Write-Host ""

# Check 3: .gitignore protection
Write-Host "[3/5] Checking .gitignore..." -ForegroundColor Yellow
$gitignoreFound = $false
$gitignorePath = $null

# Try to find .gitignore
if (Test-Path ".gitignore") {
    $gitignorePath = ".gitignore"
    $gitignoreFound = $true
}

if ($gitignoreFound) {
    $gitignoreContent = Get-Content $gitignorePath -Raw
    $protectedFiles = @(
        "**/appsettings.Development.json",
        "**/appsettings.Production.json",
        "**/env/.env.*.user"
    )
    
    $missingEntries = @()
    foreach ($pattern in $protectedFiles) {
        if ($gitignoreContent -notmatch [regex]::Escape($pattern)) {
            $missingEntries += $pattern
        }
    }
    
    if ($missingEntries.Count -eq 0) {
        Write-Host "  ? Sensitive files are protected in .gitignore" -ForegroundColor Green
    } else {
        Write-Host "  ??  Some sensitive files might not be protected:" -ForegroundColor Yellow
        foreach ($entry in $missingEntries) {
            Write-Host "     - $entry" -ForegroundColor Yellow
        }
        Write-Host "     See .github/gitignore-additions.txt for recommended entries" -ForegroundColor Cyan
    }
} else {
    Write-Host "  ??  .gitignore file not found" -ForegroundColor Yellow
    Write-Host "     Create one and add entries from .github/gitignore-additions.txt" -ForegroundColor Yellow
}
Write-Host ""

# Check 4: Local configuration setup
Write-Host "[4/5] Checking local development configuration..." -ForegroundColor Yellow
$localConfigExists = $false

if (Test-Path "TravelAgent/appsettings.Development.json") {
    Write-Host "  ? appsettings.Development.json exists (for local dev)" -ForegroundColor Green
    $localConfigExists = $true
} else {
    Write-Host "  ??  appsettings.Development.json not found" -ForegroundColor Cyan
}

# Check for user secrets
$csprojPath = "TravelAgent/TravelAgent.csproj"
if (Test-Path $csprojPath) {
    $csprojContent = Get-Content $csprojPath -Raw
    if ($csprojContent -match "<UserSecretsId>") {
        Write-Host "  ? User Secrets configured" -ForegroundColor Green
        $localConfigExists = $true
    } else {
        Write-Host "  ??  User Secrets not initialized" -ForegroundColor Cyan
    }
}

if (-not $localConfigExists) {
    Write-Host "  ??  No local configuration found" -ForegroundColor Yellow
    Write-Host "     For local development, choose one option:" -ForegroundColor Yellow
    Write-Host "     1. Create appsettings.Development.json" -ForegroundColor White
    Write-Host "     2. Use: dotnet user-secrets set 'Azure:OpenAIApiKey' 'your-key'" -ForegroundColor White
    Write-Host "     3. Set environment variables" -ForegroundColor White
    Write-Host "     See .github/CONFIGURATION.md for details" -ForegroundColor Cyan
}
Write-Host ""

# Check 5: Build test
Write-Host "[5/5] Testing build..." -ForegroundColor Yellow
try {
    Push-Location "TravelAgent"
    $buildResult = dotnet build --configuration Release --no-restore 2>&1
    $buildSuccess = $LASTEXITCODE -eq 0
    Pop-Location
    
    if ($buildSuccess) {
        Write-Host "  ? Build succeeded" -ForegroundColor Green
    } else {
        Write-Host "  ? Build failed" -ForegroundColor Red
        Write-Host "     Check the build output for errors" -ForegroundColor Yellow
        $allGood = $false
    }
} catch {
    Write-Host "  ? Build test failed: $($_.Exception.Message)" -ForegroundColor Red
    $allGood = $false
}
Write-Host ""

# Summary
Write-Host "================================" -ForegroundColor Cyan
if ($allGood) {
    Write-Host "? All checks passed!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Yellow
    Write-Host "1. Ensure GitHub Secrets are configured (run setup-secrets.ps1)" -ForegroundColor White
    Write-Host "2. Commit and push your changes" -ForegroundColor White
    Write-Host "3. Monitor the GitHub Actions workflow" -ForegroundColor White
} else {
    Write-Host "??  Some issues need attention" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Review the messages above and:" -ForegroundColor Yellow
    Write-Host "1. Fix any ? errors shown" -ForegroundColor White
    Write-Host "2. Consider addressing ??  warnings" -ForegroundColor White
    Write-Host "3. Re-run this validation script" -ForegroundColor White
}
Write-Host ""
Write-Host "?? Documentation:" -ForegroundColor Cyan
Write-Host "   - Quick Start: .github/FIX-SUMMARY.md" -ForegroundColor White
Write-Host "   - Configuration: .github/CONFIGURATION.md" -ForegroundColor White
Write-Host "   - Deployment: .github/DEPLOYMENT.md" -ForegroundColor White
