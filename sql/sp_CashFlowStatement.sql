IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_CashFlowStatement]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_CashFlowStatement]
GO

CREATE PROCEDURE [dbo].[sp_CashFlowStatement]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Simplified Cash Flow (Operations, Investing, Financing)
    -- This requires mapping accounts to Cash Flow categories which might not be implemented yet.
    -- For now, we'll provide a high-level summary based on account types.

    SELECT 
        'Operating Activities' AS Category,
        ISNULL(SUM(CASE WHEN A.Type = 3 THEN (ED.CreditAmount - ED.DebitAmount) ELSE 0 END), 0) - 
        ISNULL(SUM(CASE WHEN A.Type = 4 THEN (ED.DebitAmount - ED.CreditAmount) ELSE 0 END), 0) AS NetAmount
    FROM 
        ChartOfAccounts A
    LEFT JOIN 
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN 
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE 
        A.CompanyId = @CompanyID
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND A.Type IN (3, 4)
    
    UNION ALL

    SELECT 
        'Investing Activities' AS Category,
        ISNULL(SUM(CASE WHEN A.AccountCode LIKE '12%' THEN (ED.CreditAmount - ED.DebitAmount) ELSE 0 END), 0) AS NetAmount -- Assuming 12 is Fixed Assets
    FROM 
        ChartOfAccounts A
    LEFT JOIN 
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN 
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE 
        A.CompanyId = @CompanyID
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND A.AccountCode LIKE '12%'

    UNION ALL

    SELECT 
        'Financing Activities' AS Category,
        ISNULL(SUM(CASE WHEN A.AccountCode LIKE '22%' OR A.AccountCode LIKE '3%' THEN (ED.CreditAmount - ED.DebitAmount) ELSE 0 END), 0) AS NetAmount -- Assuming 22 is LT Liabilities, 3 is Equity
    FROM 
        ChartOfAccounts A
    LEFT JOIN 
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN 
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE 
        A.CompanyId = @CompanyID
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND (A.AccountCode LIKE '22%' OR A.Type = 2);
END
GO
