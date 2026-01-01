@echo off
echo Deploying All Stored Procedures...
echo.

REM Set your database connection details
set SERVER=.
set DATABASE=AnasSertAccountingDb

echo Deploying to server: %SERVER%, database: %DATABASE%
echo.

REM Check if database exists
echo Checking database connection...
sqlcmd -S %SERVER% -d %DATABASE% -Q "SELECT 'Database exists'" >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: Cannot connect to database %DATABASE% on server %SERVER%
    echo Please check:
    echo 1. SQL Server is running
    echo 2. Database name is correct
    echo 3. You have proper permissions
    pause
    exit /b 1
)

echo Database connection OK.
echo.

REM Deploy all stored procedures using the master script
echo Starting deployment of stored procedures...
echo This may take a few minutes...
echo.

sqlcmd -S %SERVER% -d %DATABASE% -i "sql\DeployAllSPs.sql"

if %errorlevel% neq 0 (
    echo.
    echo ERROR: Failed to deploy some stored procedures.
    echo Check the error messages above.
    echo You may need to run individual SP files manually.
) else (
    echo.
    echo SUCCESS: All stored procedures deployed successfully!
)

echo.
echo Deployment completed. Press any key to exit.
pause >nul