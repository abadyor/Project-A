-- إضافة أعمدة حالة القيود المحاسبية يدوياً

USE [AnasSertAccountingDb];
GO

-- إضافة عمود Status
ALTER TABLE GeneralJournals ADD Status INT NULL;
GO

-- إضافة عمود SubmittedBy
ALTER TABLE GeneralJournals ADD SubmittedBy NVARCHAR(MAX) NULL;
GO

-- إضافة عمود SubmittedDate
ALTER TABLE GeneralJournals ADD SubmittedDate DATETIME2 NULL;
GO

-- إضافة عمود ApprovedBy
ALTER TABLE GeneralJournals ADD ApprovedBy NVARCHAR(MAX) NULL;
GO

-- إضافة عمود ApprovedDate
ALTER TABLE GeneralJournals ADD ApprovedDate DATETIME2 NULL;
GO

-- تحديث الحالة للقيود الموجودة
UPDATE GeneralJournals
SET Status = CASE WHEN Posted = 1 THEN 3 ELSE 0 END;
GO

-- جعل Status غير nullable
ALTER TABLE GeneralJournals ALTER COLUMN Status INT NOT NULL;
GO

PRINT 'تم إضافة أعمدة حالة القيود المحاسبية بنجاح!';
