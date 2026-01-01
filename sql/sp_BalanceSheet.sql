IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_BalanceSheet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_BalanceSheet]
GO

CREATE PROCEDURE [dbo].[sp_BalanceSheet]
    @CompanyID INT,
    @AsOfDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        A.AccountCode,
        A.AccountNameAR,
        A.AccountNameEN,
        A.Type AS AccountType,
        ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0.0) AS Balance
    FROM 
        ChartOfAccounts A
    LEFT JOIN 
        EntryDetails ED ON A.Id = ED.AccountId
    LEFT JOIN 
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE 
        A.CompanyId = @CompanyID
        AND J.JournalDate <= @AsOfDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
        AND A.Type IN (0, 1, 2) -- Asset, Liability, Equity (Assuming these values for AccountType enum)
    GROUP BY 
        A.AccountCode, A.AccountNameAR, A.AccountNameEN, A.Type
    ORDER BY 
        A.Type, A.AccountCode;
END
GO
