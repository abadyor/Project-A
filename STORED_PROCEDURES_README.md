# دليل نشر الإجراءات المخزنة (Stored Procedures)

## نظرة عامة
هذا النظام يحتوي على أكثر من **50 إجراء مخزن** للتقارير المحاسبية والتحليلات.

## الملفات المتوفرة

### 📁 `sql/` - مجلد الإجراءات المخزنة
- `sp_AgingPayable.sql` - تقرير الديون المستحقة للموردين
- `sp_AgingReceivable.sql` - تقرير الديون المستحقة للعملاء
- `sp_BalanceSheet.sql` - قائمة المركز المالي
- `sp_CashFlowStatement.sql` - قائمة التدفق النقدي
- `sp_GeneralLedger.sql` - دفتر الأستاذ العام
- `sp_IncomeStatement.sql` - قائمة الدخل
- `sp_InventoryMovement.sql` - حركة المخزون
- `sp_SalesByCustomer.sql` - المبيعات حسب العميل
- `sp_TaxReport.sql` - تقرير الضرائب
- `sp_TrialBalance.sql` - ميزان المراجعة

### 📄 `sql/FullSuiteSPs.sql` - المجموعة الكاملة
يحتوي على أكثر من 30 إجراء إضافي:
- **التقارير المقارنة**: Comparative Balance Sheet, Income Statement
- **تحليلات الأداء**: Profitability, Liquidity, Solvency
- **التقارير المدمجة**: Consolidated Reports
- **النسب المالية**: ROA, ROE, Debt Ratios, etc.
- **تحليلات العملاء/الموردين**: Customer Profitability, Supplier Performance
- **تحليلات المشاريع/الموظفين**: Project Matrix, Employee Costs

### 📄 `sql/MissingReports.sql` - التقارير الإضافية
- `sp_PurchaseBySupplier` - المشتريات حسب المورد
- `sp_ExpenseAnalysis` - تحليل المصروفات
- `sp_SlowMovingInventory` - المخزون البطيء الحركة
- `sp_CustomerStatement` - كشف حساب العميل
- `sp_SupplierStatement` - كشف حساب المورد
- `sp_DailySales` - المبيعات اليومية
- `sp_TopSellingItems` - أكثر المنتجات مبيعاً

## طرق النشر

### 🚀 الطريقة الأسهل - Batch File
```batch
# شغل هذا الملف من مجلد المشروع
DeploySPs.bat
```

### 🔧 استخدام SQLCMD (Command Line)
```batch
sqlcmd -S . -d AnasSertAccountingDb -i "sql\DeployAllSPs.sql"
```

### 📝 استخدام SSMS (SQL Server Management Studio)

#### الطريقة الأولى: ملف جاهز
1. افتح `sql/SSMS_Deploy_SPs.sql`
2. انسخ محتويات كل ملف SP ولصقه في المكان المحدد
3. شغل الـ script كاملاً

#### الطريقة الثانية: يدوياً
1. افتح SSMS واتصل بقاعدة البيانات `AnasSertAccountingDb`
2. افتح كل ملف SP واحداً تلو الآخر وشغله
3. تأكد من عدم وجود أخطاء

## التحقق من النشر

```sql
-- للتحقق من الإجراءات المنشورة
SELECT name, create_date, modify_date
FROM sys.procedures
WHERE name LIKE 'sp_%'
ORDER BY name;
```

## استكشاف الأخطاء

### خطأ "Database does not exist"
- تأكد من أن قاعدة البيانات `AnasSertAccountingDb` موجودة
- تحقق من اسم السيرفر (عادة `.` للـ local instance)

### خطأ في الـ Permissions
```sql
-- تأكد من أن المستخدم لديه صلاحيات
GRANT CREATE PROCEDURE TO [YourUser];
GRANT ALTER ON SCHEMA::dbo TO [YourUser];
```

### إعادة النشر
إذا كنت تريد إعادة نشر SP محدث:
```sql
-- هذا سيحذف الإجراء القديم وينشئ الجديد
DROP PROCEDURE IF EXISTS [dbo].[sp_YourProcedure];
-- ثم شغل CREATE PROCEDURE مرة أخرى
```

## ملاحظات مهمة

1. **الترتيب مهم**: شغل الـ core SPs أولاً، ثم FullSuiteSPs.sql، أخيراً MissingReports.sql
2. **النسخ الاحتياطي**: خذ backup لقاعدة البيانات قبل النشر
3. **الاختبار**: اختبر الـ SPs بعد النشر للتأكد من عملها
4. **الأداء**: بعض الـ SPs تحتاج indexes مناسبة للأداء الأمثل

## الإجراءات المتقدمة

### إنشاء Procedure جديد
```sql
CREATE PROCEDURE [dbo].[sp_YourNewReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    -- منطق التقرير هنا
    SELECT * FROM YourTable
    WHERE CompanyId = @CompanyID
    AND Date BETWEEN @StartDate AND @EndDate;
END
GO
```

### تعديل Procedure موجود
```sql
ALTER PROCEDURE [dbo].[sp_ExistingReport]
    @CompanyID INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    -- المنطق المحدث هنا
END
GO
```

## الدعم
إذا واجهت مشاكل في النشر، تحقق من:
1. صلاحيات المستخدم
2. وجود الجداول المطلوبة
3. syntax صحيح في الـ SQL
4. إصدار SQL Server متوافق