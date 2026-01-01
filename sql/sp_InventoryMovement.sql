IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_InventoryMovement]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_InventoryMovement]
GO

CREATE PROCEDURE [dbo].[sp_InventoryMovement]
    @CompanyID INT,
    @ItemId INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Opening Stock
    DECLARE @OpeningStock DECIMAL(18,2);
    SELECT @OpeningStock = ISNULL(SUM(CASE WHEN T.TransactionType IN (0, 2, 3) THEN CAST(T.Quantity AS DECIMAL(18,2)) ELSE -CAST(T.Quantity AS DECIMAL(18,2)) END), 0.0) -- Assuming types: Purchase, Sale, Return, Adjustment, Transfer, Consumption
    FROM 
        InventoryTransactions T
    INNER JOIN 
        InventoryItems I ON T.ItemId = I.Id
    WHERE 
        I.Id = @ItemId 
        AND I.CompanyId = @CompanyID
        AND T.TransactionDate < @StartDate;

    -- Movements
    SELECT
        T.TransactionDate,
        T.TransactionType,
        CAST(T.Quantity AS DECIMAL(18,2)) AS Quantity,
        CAST(T.UnitCost AS DECIMAL(18,2)) AS UnitCost,
        CAST(T.TotalCost AS DECIMAL(18,2)) AS TotalCost,
        T.ReferenceType,
        T.ReferenceId,
        CAST(@OpeningStock + (
            SELECT ISNULL(SUM(CASE WHEN T_Inner.TransactionType IN (0, 2, 3) THEN CAST(T_Inner.Quantity AS DECIMAL(18,2)) ELSE -CAST(T_Inner.Quantity AS DECIMAL(18,2)) END), 0.0)
            FROM InventoryTransactions T_Inner
            WHERE T_Inner.ItemId = I.Id
            AND (T_Inner.TransactionDate < T.TransactionDate OR (T_Inner.TransactionDate = T.TransactionDate AND T_Inner.Id <= T.Id))
            AND T_Inner.TransactionDate >= @StartDate
        ) AS DECIMAL(18,2)) AS StockBalance
    FROM 
        InventoryTransactions T
    INNER JOIN 
        InventoryItems I ON T.ItemId = I.Id
    WHERE 
        I.Id = @ItemId
        AND I.CompanyId = @CompanyID
        AND T.TransactionDate >= @StartDate
        AND T.TransactionDate <= @EndDate
    ORDER BY 
        T.TransactionDate, T.Id;
END
GO
