-- تحديث نظام حالات القيود المحاسبية
-- إضافة الحقول الجديدة لحالة القيد وتواريخ العمليات

USE [AnasSertAccountingDb];
GO

-- إضافة عمود Status
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('GeneralJournals') AND name = 'Status')
BEGIN
    ALTER TABLE GeneralJournals ADD Status INT NULL;
    PRINT 'Added Status column';
END

-- إضافة عمود SubmittedBy
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('GeneralJournals') AND name = 'SubmittedBy')
BEGIN
    ALTER TABLE GeneralJournals ADD SubmittedBy NVARCHAR(MAX) NULL;
    PRINT 'Added SubmittedBy column';
END

-- إضافة عمود SubmittedDate
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('GeneralJournals') AND name = 'SubmittedDate')
BEGIN
    ALTER TABLE GeneralJournals ADD SubmittedDate DATETIME2 NULL;
    PRINT 'Added SubmittedDate column';
END

-- إضافة عمود ApprovedBy
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('GeneralJournals') AND name = 'ApprovedBy')
BEGIN
    ALTER TABLE GeneralJournals ADD ApprovedBy NVARCHAR(MAX) NULL;
    PRINT 'Added ApprovedBy column';
END

-- إضافة عمود ApprovedDate
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('GeneralJournals') AND name = 'ApprovedDate')
BEGIN
    ALTER TABLE GeneralJournals ADD ApprovedDate DATETIME2 NULL;
    PRINT 'Added ApprovedDate column';
END

-- تحديث الحالة للقيود الموجودة
UPDATE GeneralJournals
SET Status = CASE WHEN Posted = 1 THEN 3 ELSE 0 END
WHERE Status IS NULL;

-- تحديد العمود كغير nullable بعد التحديث
ALTER TABLE GeneralJournals ALTER COLUMN Status INT NOT NULL;

PRINT 'تم تحديث نظام حالات القيود المحاسبية بنجاح!';
