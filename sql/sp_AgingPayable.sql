IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_AgingPayable]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_AgingPayable]
GO

CREATE PROCEDURE [dbo].[sp_AgingPayable]
    @CompanyID INT,
    @AsOfDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        S.SupplierCode AS EntityCode,
        S.SupplierNameAR AS EntityNameAR,
        S.SupplierName AS EntityNameEN,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) <= 30 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_0_30,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) BETWEEN 31 AND 60 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_31_60,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) BETWEEN 61 AND 90 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_61_90,
        SUM(CASE WHEN DATEDIFF(DAY, I.InvoiceDate, @AsOfDate) > 90 THEN (I.TotalAmount - I.PaidAmount) ELSE 0 END) AS Period_Over_90,
        SUM(I.TotalAmount - I.PaidAmount) AS TotalOutstanding
    FROM 
        Suppliers S
    INNER JOIN 
        SupplierInvoices I ON S.Id = I.SupplierId
    WHERE 
        S.CompanyId = @CompanyID
        AND I.InvoiceDate <= @AsOfDate
        AND I.Status <> 3 -- Assuming 3 is Cancelled
        AND (I.TotalAmount - I.PaidAmount) > 0
    GROUP BY 
        S.SupplierCode, S.SupplierNameAR, S.SupplierName
    ORDER BY 
        TotalOutstanding DESC;
END
GO
