IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_TaxReport]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_TaxReport]
GO

CREATE PROCEDURE [dbo].[sp_TaxReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Tax Report for Sales (Output Tax) and Purchases (Input Tax)
    
    SELECT 
        'Sales' AS TransactionType,
        I.InvoiceNumber,
        I.InvoiceDate,
        C.CustomerNameAR AS PartyName,
        I.TotalAmount,
        I.TaxAmount AS TaxAmount
    FROM 
        CustomerInvoices I
    INNER JOIN 
        Customers C ON I.CustomerId = C.Id
    WHERE 
        I.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 5 -- Cancelled
        AND I.TaxAmount > 0

    UNION ALL

    SELECT 
        'Purchases' AS TransactionType,
        I.InvoiceNumber,
        I.InvoiceDate,
        S.SupplierNameAR AS PartyName,
        I.TotalAmount,
        I.TaxAmount AS TaxAmount
    FROM 
        SupplierInvoices I
    INNER JOIN 
        Suppliers S ON I.SupplierId = S.Id
    WHERE 
        I.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 5 -- Cancelled
        AND I.TaxAmount > 0
    ORDER BY 
        InvoiceDate;
END
GO
