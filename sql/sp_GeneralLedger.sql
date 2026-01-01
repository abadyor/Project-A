IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GeneralLedger]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_GeneralLedger]
GO

CREATE PROCEDURE [dbo].[sp_GeneralLedger]
    @CompanyID INT,
    @AccountId INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Opening Balance
    DECLARE @OpeningBalance DECIMAL(18, 2);
    SELECT @OpeningBalance = ISNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0)
    FROM ChartOfAccounts A
    JOIN EntryDetails ED ON A.Id = ED.AccountId
    JOIN GeneralJournals J ON ED.JournalId = J.Id
    WHERE A.Id = @AccountId AND J.JournalDate < @StartDate AND (J.Posted = 1 OR J.Posted IS NULL);

    -- Ledger Entries
    SELECT 
        J.JournalNumber,
        J.JournalDate,
        ED.Description,
        ED.DebitAmount,
        ED.CreditAmount,
        @OpeningBalance + (
            CASE WHEN A.AccountNature = 0 THEN 1 ELSE -1 END *
            (
                SELECT ISNULL(SUM(ED_Inner.DebitAmount - ED_Inner.CreditAmount), 0)
                FROM EntryDetails ED_Inner
                JOIN GeneralJournals J_Inner ON ED_Inner.JournalId = J_Inner.Id
                WHERE ED_Inner.AccountId = A.Id
                AND (J_Inner.JournalDate < J.JournalDate OR (J_Inner.JournalDate = J.JournalDate AND J_Inner.JournalNumber <= J.JournalNumber))
                AND J_Inner.JournalDate >= @StartDate
                AND (J_Inner.Posted = 1 OR J_Inner.Posted IS NULL)
            )
        ) AS RunningBalance
    FROM 
        ChartOfAccounts A
    JOIN 
        EntryDetails ED ON A.Id = ED.AccountId
    JOIN 
        GeneralJournals J ON ED.JournalId = J.Id
    WHERE 
        A.Id = @AccountId
        AND J.JournalDate >= @StartDate
        AND J.JournalDate <= @EndDate
        AND (J.Posted = 1 OR J.Posted IS NULL)
    ORDER BY 
        J.JournalDate, J.JournalNumber;
END
GO
