# دليل تبديل قاعدة البيانات في نظام المحاسبة

## نظرة عامة
تم تطوير النظام لدعم قواعد بيانات متعددة (SQL Server و MySQL) مع إمكانية التبديل بسهولة من خلال إعدادات التطبيق.

## كيفية التبديل بين قواعد البيانات

### 1. لـ SQL Server (افتراضي)

```json
// في appsettings.json أو appsettings.Development.json
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=AnasSertAccountingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

### 2. لـ MySQL

```json
// في appsettings.json أو appsettings.Development.json
{
  "DatabaseProvider": "MySql",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=anas_sert_accounting;User=root;Password=12345678;Port=8080;"
  }
}
```

## خطوات التبديل

### الخطوة 1: تحديث الإعدادات
- افتح `appsettings.json` أو `appsettings.Development.json`
- غير `"DatabaseProvider"` إلى `"SqlServer"` أو `"MySql"`
- حدث connection string حسب نوع قاعدة البيانات

### الخطوة 2: إعداد قاعدة البيانات

#### لـ SQL Server:
- تأكد من تشغيل SQL Server
- أنشئ قاعدة بيانات جديدة أو استخدم قاعدة موجودة

#### لـ MySQL:
- قم بتثبيت MySQL Server
- أنشئ قاعدة البيانات:
```sql
CREATE DATABASE anas_sert_accounting CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE USER 'anas_user'@'localhost' IDENTIFIED BY 'YourStrongPassword123!';
GRANT ALL PRIVILEGES ON anas_sert_accounting.* TO 'anas_user'@'localhost';
FLUSH PRIVILEGES;
```

### الخطوة 3: تطبيق الترحيلات
```bash
# في مجلد المشروع
dotnet ef database update --context ApplicationDbContext
```

### الخطوة 4: تشغيل التطبيق
```bash
# Backend
dotnet run --project AnasSert.Accounting.API

# Frontend
npm run dev
```

## ملاحظات مهمة

1. **البيانات**: التبديل يتطلب قاعدة بيانات فارغة. البيانات الحالية لن تنتقل تلقائياً.

2. **الترميز**: MySQL يتطلب `utf8mb4` لدعم النصوص العربية.

3. **الأداء**: SQL Server قد يكون أسرع في العمليات المعقدة، بينما MySQL أخف وزنًا.

4. **التوافق**: تم اختبار التوافق مع كلا قاعدتي البيانات.

## استكشاف الأخطاء

### خطأ في الاتصال
- تأكد من صحة connection string
- تأكد من تشغيل خدمة قاعدة البيانات
- تحقق من صلاحيات المستخدم

### خطأ في الترحيل
- احذف ملفات الترحيل القديمة إذا لزم الأمر
- أعد إنشاء الترحيلات

### مشاكل في البيانات العربية
- تأكد من استخدام `utf8mb4` في MySQL
- تحقق من إعدادات الترميز في التطبيق

## النسخ الاحتياطي

### SQL Server
```sql
BACKUP DATABASE AnasSertAccountingDb TO DISK = 'C:\Backup\backup.bak';
```

### MySQL
```bash
mysqldump -u anas_user -p anas_sert_accounting > backup.sql
```

## الدعم
للمزيد من المساعدة، راجع:
- `plans/mysql_complete_database_script.md` - سكريبت إنشاء MySQL الكامل
- `plans/تعليمات ترحيل قاعدة البيانات إلى MySQL.md` - تعليمات الترحيل التفصيلية