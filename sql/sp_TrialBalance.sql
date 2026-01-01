IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_TrialBalance]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_TrialBalance]
GO

CREATE PROCEDURE [dbo].[sp_TrialBalance]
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
        ISNULL(SUM(CASE WHEN J.JournalDate < @StartDate THEN (ED.DebitAmount - ED.CreditAmount) ELSE 0 END), 0) AS OpeningBalance,
        ISNULL(SUM(CASE WHEN J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate THEN ED.DebitAmount ELSE 0 END), 0) AS Debit,
        ISNULL(SUM(CASE WHEN J.JournalDate >= @StartDate AND J.JournalDate <= @EndDate THEN ED.CreditAmount ELSE 0 END), 0) AS Credit,
        ISNULL(SUM(CASE WHEN J.JournalDate <= @EndDate THEN (ED.DebitAmount - ED.CreditAmount) ELSE 0 END), 0) AS ClosingBalance
    FROM 
        ChartOfAccounts A
    LEFT JOIN 
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN 
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE 
        A.CompanyId = @CompanyID
        AND (J.Posted = 1 OR J.Posted IS NULL)
    GROUP BY 
        A.AccountCode, A.AccountNameAR, A.AccountNameEN
    ORDER BY 
        A.AccountCode;
END
GO
