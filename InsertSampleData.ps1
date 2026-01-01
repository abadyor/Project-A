# PowerShell script to insert sample data for testing
# This script will run the SampleData.sql file to populate the database with test data

param(
    [string]$ConnectionString = "Server=(localdb)\\mssqllocaldb;Database=AnasSertAccountingDb;Trusted_Connection=True;"
)

Write-Host "Starting to insert sample data..." -ForegroundColor Green

# Read the SQL file
$sqlFile = Join-Path $PSScriptRoot "AnasSert.Accounting.Infrastructure\SampleData.sql"
$sqlContent = Get-Content $sqlFile -Raw

# Execute the SQL script
try {
    Invoke-Sqlcmd -ConnectionString $ConnectionString -Query $sqlContent -ErrorAction Stop
    Write-Host "Sample data inserted successfully!" -ForegroundColor Green
    Write-Host "You can now test reports and statistics for the past year." -ForegroundColor Cyan
} catch {
    Write-Host "Error inserting sample data: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}





