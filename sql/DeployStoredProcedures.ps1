# PowerShell Script to Deploy All Stored Procedures
# Usage: .\DeployStoredProcedures.ps1 -ServerName "." -DatabaseName "AnasSertAccountingDb"

param(
    [string]$ServerName = ".",
    [string]$DatabaseName = "AnasSertAccountingDb"
)

Write-Host "Deploying Stored Procedures to $ServerName.$DatabaseName..." -ForegroundColor Green

$sqlFiles = @(
    "sp_AgingPayable.sql",
    "sp_AgingReceivable.sql",
    "sp_BalanceSheet.sql",
    "sp_CashFlowStatement.sql",
    "sp_GeneralLedger.sql",
    "sp_IncomeStatement.sql",
    "sp_InventoryMovement.sql"
)

$scriptPath = $PSScriptRoot

foreach ($file in $sqlFiles) {
    $filePath = Join-Path $scriptPath $file
    
    if (Test-Path $filePath) {
        Write-Host "Executing $file..." -ForegroundColor Yellow
        
        try {
            $sqlContent = Get-Content $filePath -Raw
            # Use sqlcmd.exe directly to avoid Invoke-Sqlcmd dependency issues
            $process = Start-Process -FilePath "sqlcmd" -ArgumentList "-S `"$ServerName`" -d `"$DatabaseName`" -i `"$filePath`"" -Wait -NoNewWindow -PassThru
            
            if ($process.ExitCode -eq 0) {
                Write-Host "✓ $file deployed successfully" -ForegroundColor Green
            }
            else {
                Write-Host "✗ Error deploying $file (Exit Code: $($process.ExitCode))" -ForegroundColor Red
            }
        }
        catch {
            Write-Host "✗ Error deploying $file : $_" -ForegroundColor Red
        }
    }
    else {
        Write-Host "✗ File not found: $file" -ForegroundColor Red
    }
}

Write-Host "`nDeployment complete!" -ForegroundColor Green
