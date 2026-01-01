IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_IncomeStatement]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_IncomeStatement]
GO

CREATE PROCEDURE [dbo].[sp_IncomeStatement]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        A.Type AS AccountType,
        ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0.0) AS PeriodAmount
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
        AND A.Type IN (3, 4) -- Revenue, Expense (Assuming these values for AccountType enum)
    GROUP BY 
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY 
        A.Type, A.AccountCode;
END
GO
