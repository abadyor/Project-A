$files = Get-ChildItem "e:\Anas Sert Company\sql\sp_InventoryMovement.sql", "e:\Anas Sert Company\sql\MissingReports.sql", "e:\Anas Sert Company\sql\FullSuiteSPs.sql"
foreach ($f in $files) {
    Write-Host "Deploying $($f.Name)..."
    & sqlcmd -S . -d AnasSertAccountingDb -i $f.FullName
}
