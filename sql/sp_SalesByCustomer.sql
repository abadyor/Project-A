IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_SalesByCustomer]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_SalesByCustomer]
GO

CREATE PROCEDURE [dbo].[sp_SalesByCustomer]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        C.CustomerCode,
        C.CustomerNameAR,
        C.CustomerName AS CustomerNameEN,
        COUNT(I.Id) AS InvoiceCount,
        SUM(I.TotalAmount) AS TotalSales,
        SUM(I.TaxAmount) AS TotalTax,
        SUM(I.NetAmount) AS NetSales
    FROM 
        Customers C
    LEFT JOIN 
        CustomerInvoices I ON C.Id = I.CustomerId
    WHERE 
        C.CompanyId = @CompanyID
        AND I.InvoiceDate >= @StartDate
        AND I.InvoiceDate <= @EndDate
        AND I.Status <> 5 -- Cancelled
    GROUP BY 
        C.CustomerCode, C.CustomerNameAR, C.CustomerName
    ORDER BY 
        TotalSales DESC;
END
GO
