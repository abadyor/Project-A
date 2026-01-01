# PowerShell script to insert Arabic data correctly
# This script will use .NET to ensure proper Unicode encoding

$connectionString = "Server=.;Database=AnasSertAccountingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"

# Arabic data to insert
$companies = @(
    @{
        Name = "شركة أناس التقنية"
        TaxNumber = "123456789"
        Address = "طرابلس، ليبيا"
        Phone = "+218911234567"
        Email = "info@anas-tech.com"
    },
    @{
        Name = "شركة البناء الحديث"
        TaxNumber = "987654321"
        Address = "بنغازي، ليبيا"
        Phone = "+218922345678"
        Email = "info@modern-construction.com"
    }
)

$customers = @(
    @{
        Code = "CUST001"
        Name = "شركة التجارة العامة"
        City = "طرابلس"
        Phone = "+218913333444"
    },
    @{
        Code = "CUST002"
        Name = "مؤسسة الإنشاءات المتطورة"
        City = "بنغازي"
        Phone = "+218914444555"
    }
)

try {
    # Create SQL connection
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()

    Write-Host "Connected to database successfully" -ForegroundColor Green

    # Insert companies
    foreach ($company in $companies) {
        $query = @"
INSERT INTO Companies (CompanyName, TaxNumber, Address, Phone, Email, CurrencyCode, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
SELECT N'$($company.Name)', '$($company.TaxNumber)', N'$($company.Address)', '$($company.Phone)', '$($company.Email)', 'LYD', GETDATE(), 'System', 0, GETDATE()
WHERE NOT EXISTS (SELECT 1 FROM Companies WHERE TaxNumber = '$($company.TaxNumber)')
"@

        $command = $connection.CreateCommand()
        $command.CommandText = $query
        $result = $command.ExecuteNonQuery()

        if ($result -gt 0) {
            Write-Host "Inserted company: $($company.Name)" -ForegroundColor Green
        }
    }

    # Insert customers
    foreach ($customer in $customers) {
        $query = @"
INSERT INTO Customers (CustomerCode, CustomerName, CustomerType, TaxNumber, City, Phone, PaymentTerms, CompanyId, CreditLimit, CurrentBalance, IsActive, CreatedAt, CreatedBy, IsDeleted, CreatedDate)
SELECT N'$($customer.Code)', N'$($customer.Name)', 0, '$($customer.Code)111111', N'$($customer.City)', '$($customer.Phone)', 30, 1, 50000.00, 0.00, 1, GETDATE(), 'System', 0, GETDATE()
WHERE NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerCode = '$($customer.Code)')
"@

        $command = $connection.CreateCommand()
        $command.CommandText = $query
        $result = $command.ExecuteNonQuery()

        if ($result -gt 0) {
            Write-Host "Inserted customer: $($customer.Name)" -ForegroundColor Green
        }
    }

    Write-Host "Arabic data insertion completed!" -ForegroundColor Green
    Write-Host "You can now check the database to see properly formatted Arabic text." -ForegroundColor Cyan

} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
} finally {
    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
}





