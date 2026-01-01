@echo off
chcp 65001 >nul
echo Checking Arabic data in database...
sqlcmd -S "." -d "AnasSertAccountingDb" -Q "SELECT TOP 5 CompanyName, Address, Phone FROM Companies ORDER BY Id;" -u
echo.
echo Press any key to continue...
pause >nul





