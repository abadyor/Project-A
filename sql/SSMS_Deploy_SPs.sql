-- Deploy All Stored Procedures for SSMS
-- Copy and paste the contents of each file below into SSMS

USE [AnasSertAccountingDb]
GO

PRINT 'Starting Stored Procedures Deployment...'
GO

-- =============================================
-- 1. Core Stored Procedures (Individual Files)
-- =============================================

-- Copy the entire contents of sp_AgingPayable.sql here:
-- [PASTE sp_AgingPayable.sql CONTENT HERE]

-- Copy the entire contents of sp_AgingReceivable.sql here:
-- [PASTE sp_AgingReceivable.sql CONTENT HERE]

-- Copy the entire contents of sp_BalanceSheet.sql here:
-- [PASTE sp_BalanceSheet.sql CONTENT HERE]

-- Copy the entire contents of sp_CashFlowStatement.sql here:
-- [PASTE sp_CashFlowStatement.sql CONTENT HERE]

-- Copy the entire contents of sp_GeneralLedger.sql here:
-- [PASTE sp_GeneralLedger.sql CONTENT HERE]

-- Copy the entire contents of sp_IncomeStatement.sql here:
-- [PASTE sp_IncomeStatement.sql CONTENT HERE]

-- Copy the entire contents of sp_InventoryMovement.sql here:
-- [PASTE sp_InventoryMovement.sql CONTENT HERE]

-- Copy the entire contents of sp_SalesByCustomer.sql here:
-- [PASTE sp_SalesByCustomer.sql CONTENT HERE]

-- Copy the entire contents of sp_TaxReport.sql here:
-- [PASTE sp_TaxReport.sql CONTENT HERE]

-- Copy the entire contents of sp_TrialBalance.sql here:
-- [PASTE sp_TrialBalance.sql CONTENT HERE]

-- =============================================
-- 2. Full Suite of Advanced Stored Procedures
-- =============================================

-- Copy the entire contents of FullSuiteSPs.sql here:
-- [PASTE FullSuiteSPs.sql CONTENT HERE]

-- =============================================
-- 3. Missing Reports
-- =============================================

-- Copy the entire contents of MissingReports.sql here:
-- [PASTE MissingReports.sql CONTENT HERE]

PRINT 'All Stored Procedures deployed successfully!'
GO