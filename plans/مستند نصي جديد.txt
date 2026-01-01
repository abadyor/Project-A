# تعليمات ترحيل قاعدة البيانات إلى MySQL Server

## الهدف
توفير دليل شامل خطوة بخطوة لترحيل النظام من قاعدة البيانات الحالية (SQL Server) إلى MySQL Server في بيئة تطوير VS Code.

## المتطلبات الأساسية

### 1. تثبيت MySQL Server
```bash
# على Windows
# قم بتحميل MySQL Installer من الموقع الرسمي
# https://dev.mysql.com/downloads/installer/

# أو استخدم Chocolatey
choco install mysql

# على Linux/Mac
# استخدم مدير الحزم المناسب
sudo apt install mysql-server  # Ubuntu/Debian
brew install mysql             # macOS
```

### 2. تثبيت MySQL Workbench (أداة إدارة)
```bash
# تحميل من https://dev.mysql.com/downloads/workbench/
```

### 3. إنشاء قاعدة بيانات جديدة
```sql
-- في MySQL Workbench أو Command Line
CREATE DATABASE anas_sert_accounting CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE USER 'anas_user'@'localhost' IDENTIFIED BY 'YourStrongPassword123!';
GRANT ALL PRIVILEGES ON anas_sert_accounting.* TO 'anas_user'@'localhost';
FLUSH PRIVILEGES;
```

## خطوات الترحيل

### الخطوة 1: فهم نظام الترحيل الحالي

النظام الحالي يستخدم Entity Framework Core مع SQL Server. الملفات الموجودة:
- `AnasSert.Accounting.Infrastructure/Migrations/` - تحتوي على ملفات الترحيل
- `ApplicationDbContext.cs` - سياق قاعدة البيانات
- `appsettings.json` - سلسلة الاتصال

### الخطوة 2: إضافة دعم MySQL في المشروع

#### تحديث ملف المشروع
```xml
<!-- في AnasSert.Accounting.Infrastructure.csproj -->
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="8.0.2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.2" />
```

#### تحديث Program.cs أو Startup.cs
```csharp
// في ConfigureServices
var connectionString = Configuration.GetConnectionString("DefaultConnection");

services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
```

### الخطوة 3: تحديث سلسلة الاتصال

#### في appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=anas_sert_accounting;User=anas_user;Password=YourStrongPassword123!;Port=3306;"
  }
}
```

#### في appsettings.Development.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=anas_sert_accounting;User=anas_user;Password=YourStrongPassword123!;Port=3306;"
  }
}
```

### الخطوة 4: إعادة إنشاء ملفات الترحيل لـ MySQL

**مهم:** ملفات الترحيل الحالية مخصصة لـ SQL Server ولا تعمل مع MySQL.

#### حذف ملفات الترحيل القديمة
```bash
# في مجلد AnasSert.Accounting.Infrastructure
rm -rf Migrations/
```

#### إنشاء ترحيل جديد
```bash
# في Package Manager Console (Visual Studio)
Add-Migration InitialCreate -Context ApplicationDbContext

# أو في terminal مع dotnet CLI
dotnet ef migrations add InitialCreate --context ApplicationDbContext --output-dir Migrations
```

### الخطوة 5: تخصيص الترحيل لـ MySQL

#### مراجعة ملف الترحيل المنشأ
افتح `Migrations/XXXXXXXXXXXX_InitialCreate.cs` وقم بمراجعة:

1. **أنواع البيانات:** MySQL قد يحتاج تعديلات
2. **القيود:** تأكد من توافق القيود
3. **الفهارس:** تأكد من الفهارس المناسبة

#### أمثلة على التعديلات المطلوبة
```csharp
// في ملف الترحيل
migrationBuilder.CreateTable(
    name: "Users",
    columns: table => new
    {
        Id = table.Column<int>(nullable: false)
            .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
        // ... باقي الأعمدة
    },
    constraints: table =>
    {
        table.PrimaryKey("PK_Users", x => x.Id);
    })
.Annotation("MySql:CharSet", "utf8mb4");
```

### الخطوة 6: تطبيق الترحيل

```bash
# تطبيق الترحيل على قاعدة البيانات
dotnet ef database update --context ApplicationDbContext
```

### الخطوة 7: إعداد البيانات الأساسية

#### إنشاء مستخدم مدير
```sql
-- في MySQL Workbench
INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, IsActive, EmailConfirmed)
VALUES ('admin', 'admin@anassert.com', '$2a$11$...', 'مدير', 'النظام', 1, 1);

-- إنشاء الدور والصلاحيات
INSERT INTO Roles (RoleName, Description, IsSystemRole) VALUES ('Administrator', 'مدير النظام', 1);

-- ربط المستخدم بالدور
INSERT INTO UserRoles (UserId, RoleId, IsActive) VALUES (1, 1, 1);

-- إنشاء الصلاحيات الأساسية
INSERT INTO Permissions (PermissionName, Module, PermissionType) VALUES
('View Dashboard', 0, 0), -- افتراضياً
('Manage Users', 0, 4),
('Manage Companies', 1, 4);
```

#### إنشاء شركة أساسية
```sql
INSERT INTO Companies (CompanyName, CompanyNameAR, TaxNumber, Address, City, Phone, CurrencyCode, FiscalYearStart, IsActive)
VALUES ('أنس سيرت', 'أنس سيرت للمحاسبة', '123456789', 'طرابلس', 'طرابلس', '091234567', 'LYD', '2024-01-01', 1);
```

### الخطوة 8: إعداد دليل الحسابات الأساسي

#### إنشاء الحسابات الرئيسية
```sql
-- الأصول
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountType, IsActive, CompanyId) VALUES
('1000', 'الأصول', 0, 1, 1),
('1100', 'الأصول المتداولة', 0, 1, 1),
('1110', 'الصندوق', 0, 1, 1),
('1120', 'البنك', 0, 1, 1);

-- الخصوم
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountType, IsActive, CompanyId) VALUES
('2000', 'الخصوم', 1, 1, 1),
('2100', 'الخصوم المتداولة', 1, 1, 1);

-- حقوق الملكية
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountType, IsActive, CompanyId) VALUES
('3000', 'حقوق الملكية', 2, 1, 1);

-- الإيرادات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountType, IsActive, CompanyId) VALUES
('4000', 'الإيرادات', 3, 1, 1);

-- المصروفات
INSERT INTO ChartOfAccounts (AccountCode, AccountNameAR, AccountType, IsActive, CompanyId) VALUES
('5000', 'المصروفات', 4, 1, 1);
```

### الخطوة 9: إعداد مراكز التكلفة والعملاء الأساسيين

```sql
-- مركز تكلفة رئيسي
INSERT INTO CostCenters (CostCenterCode, CostCenterName, CostCenterNameAR, IsActive, CompanyId)
VALUES ('MAIN', 'المقر الرئيسي', 'المقر الرئيسي', 1, 1);

-- عميل تجريبي
INSERT INTO Customers (CustomerCode, CustomerName, CustomerNameAR, Address, City, Phone, IsActive, CompanyId)
VALUES ('CUST001', 'عميل تجريبي', 'عميل تجريبي', 'طرابلس', 'طرابلس', '091234567', 1, 1);
```

### الخطوة 10: اختبار النظام

#### تشغيل التطبيق
```bash
# في مجلد المشروع
dotnet run --project AnasSert.Accounting.API

# في مجلد العميل
npm install
npm run dev
```

#### اختبارات الوظائف الأساسية
1. تسجيل الدخول بالمستخدم المدير
2. إنشاء شركة جديدة
3. إضافة عميل جديد
4. إدخال معاملة يومية بسيطة
5. عرض تقرير أساسي

### الخطوة 11: استكشاف الأخطاء وإصلاحها

#### مشاكل شائعة وحلولها

**خطأ في الاتصال:**
```bash
# تأكد من تشغيل MySQL
sudo systemctl start mysql

# اختبار الاتصال
mysql -u anas_user -p anas_sert_accounting
```

**أخطاء في الترحيل:**
```bash
# حذف قاعدة البيانات وإعادة الإنشاء
DROP DATABASE anas_sert_accounting;
CREATE DATABASE anas_sert_accounting CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

# إعادة تطبيق الترحيل
dotnet ef database update --context ApplicationDbContext
```

**مشاكل في البيانات العربية:**
- تأكد من استخدام `utf8mb4` في قاعدة البيانات
- في التطبيق: `Charset=utf8mb4;` في سلسلة الاتصال

### الخطوة 12: النسخ الاحتياطي والنشر

#### إنشاء نسخة احتياطية
```bash
mysqldump -u anas_user -p anas_sert_accounting > backup.sql
```

#### للنشر في بيئة الإنتاج
1. تحديث سلسلة الاتصال في `appsettings.Production.json`
2. إنشاء قاعدة بيانات منفصلة للاختبار
3. اختبار جميع الوظائف قبل النشر

## قائمة التحقق النهائية

- [ ] MySQL Server مثبت ويعمل
- [ ] قاعدة البيانات منشأة مع الترميز الصحيح
- [ ] حزم MySQL مضافة في المشروع
- [ ] سلسلة الاتصال محدثة
- [ ] ملفات الترحيل الجديدة منشأة
- [ ] الترحيل مطبق بنجاح
- [ ] البيانات الأساسية مضافة
- [ ] التطبيق يعمل بدون أخطاء
- [ ] جميع الوظائف الأساسية مختبرة

## ملاحظات مهمة

1. **الأداء:** MySQL قد يكون أبطأ من SQL Server في بعض العمليات المعقدة
2. **التوافق:** بعض ميزات SQL Server غير متوفرة في MySQL
3. **النسخ الاحتياطي:** تأكد من جدولة النسخ الاحتياطي المنتظم
4. **الأمان:** استخدم كلمات مرور قوية وحد من الوصول عن بعد

باتباع هذه التعليمات خطوة بخطوة، يمكنك ترحيل النظام بنجاح إلى MySQL مع الحفاظ على جميع الوظائف.