# تعليمات الإعداد والتهيئة

## ✅ تم إصلاح المشاكل

### 1. **مشكلة CORS و URL المكرر**
- ✅ تم إصلاح URL المكرر (`/api/api` → `/api`)
- ✅ تم تعطيل HTTPS Redirection في Development
- ✅ تم تحسين CORS Policy

### 2. **ملء جدول المستخدمين**
- ✅ تم إنشاء `DbSeeder` لتهيئة البيانات تلقائياً
- ✅ سيتم إنشاء مستخدم إداري عند تشغيل API لأول مرة

---

## 🚀 كيفية ملء جدول المستخدمين

### **الطريقة 1: تلقائية (مُوصى بها)**

عند تشغيل API لأول مرة، سيتم إنشاء المستخدم الإداري تلقائياً:

```bash
cd AnasSert.Accounting.API
dotnet run
```

**المستخدم الإداري:**
- **Username**: `admin`
- **Password**: `Admin@123`
- **Email**: `admin@anassert.com`

---

### **الطريقة 2: SQL Script**

يمكنك تشغيل SQL Script مباشرة:

```sql
-- تشغيل الملف: AnasSert.Accounting.Infrastructure/Migrations/SeedInitialData.sql
```

أو يدوياً:

```sql
USE [AnasSertAccountingDb]
GO

-- إنشاء مستخدم إداري
INSERT INTO Users (
    Username, Email, PasswordHash, FirstName, LastName, 
    IsActive, EmailConfirmed, CreatedAt, IsDeleted
)
VALUES (
    'admin',
    'admin@anassert.com',
    '6G94qKPK8LYNjnTllCqm2G3BUM08AzOK7yW30tfjrMc=', -- Admin@123
    'مدير',
    'النظام',
    1, 1, GETUTCDATE(), 0
);

-- إنشاء الأدوار
INSERT INTO Roles (RoleName, Description, IsSystemRole, CreatedAt, IsDeleted)
VALUES 
    ('Admin', 'مدير النظام', 1, GETUTCDATE(), 0),
    ('Accountant', 'محاسب', 1, GETUTCDATE(), 0),
    ('Viewer', 'مشاهد', 1, GETUTCDATE(), 0),
    ('Manager', 'مدير', 1, GETUTCDATE(), 0);

-- ربط المستخدم بدور Admin
DECLARE @UserId INT = (SELECT Id FROM Users WHERE Username = 'admin');
DECLARE @RoleId INT = (SELECT Id FROM Roles WHERE RoleName = 'Admin');

INSERT INTO UserRoles (UserId, RoleId, IsActive, AssignedDate, CreatedAt, IsDeleted)
VALUES (@UserId, @RoleId, 1, GETUTCDATE(), GETUTCDATE(), 0);
```

---

### **الطريقة 3: عبر API (Register)**

يمكنك إنشاء مستخدم جديد عبر API:

```bash
POST http://localhost:5202/api/Auth/register
Content-Type: application/json

{
  "username": "admin",
  "email": "admin@anassert.com",
  "password": "Admin@123",
  "firstName": "مدير",
  "lastName": "النظام"
}
```

---

## 🔧 إصلاحات CORS

### ما تم إصلاحه:

1. **URL المكرر**: 
   - قبل: `http://localhost:5202/api/api/Auth/login` ❌
   - بعد: `http://localhost:5202/api/Auth/login` ✅

2. **HTTPS Redirection**:
   - تم تعطيله في Development لتجنب مشاكل CORS

3. **CORS Policy**:
   - تم تحسين ترتيب Middleware

---

## 📝 بيانات تسجيل الدخول الافتراضية

بعد تشغيل API لأول مرة:

```
Username: admin
Password: Admin@123
```

**⚠️ مهم**: يجب تغيير كلمة المرور بعد أول تسجيل دخول!

---

## 🧪 اختبار النظام

### 1. تشغيل Backend
```bash
cd AnasSert.Accounting.API
dotnet run
```

### 2. تشغيل Frontend
```bash
cd client
npm run dev
```

### 3. تسجيل الدخول
- افتح: `http://localhost:5173`
- سيتم إعادة التوجيه لصفحة تسجيل الدخول
- استخدم: `admin` / `Admin@123`

---

## ✅ التحقق من البيانات

### التحقق من وجود المستخدم:
```sql
SELECT * FROM Users WHERE Username = 'admin';
```

### التحقق من الأدوار:
```sql
SELECT * FROM Roles;
```

### التحقق من ربط المستخدم بالأدوار:
```sql
SELECT u.Username, r.RoleName 
FROM Users u
JOIN UserRoles ur ON u.Id = ur.UserId
JOIN Roles r ON ur.RoleId = r.Id
WHERE u.Username = 'admin';
```

---

## 🔐 تغيير كلمة المرور

بعد تسجيل الدخول، يمكنك تغيير كلمة المرور:

```bash
POST http://localhost:5202/api/Auth/change-password?userId=1
Authorization: Bearer {your-token}
Content-Type: application/json

{
  "currentPassword": "Admin@123",
  "newPassword": "YourNewPassword@123"
}
```

---

## 📊 الأدوار المتوفرة

1. **Admin** - مدير النظام (جميع الصلاحيات)
2. **Accountant** - محاسب (إدارة الحسابات والقيود)
3. **Viewer** - مشاهد (عرض التقارير فقط)
4. **Manager** - مدير (إدارة الفواتير والمدفوعات)

---

## 🎯 الخطوات التالية

1. ✅ تسجيل الدخول بالمستخدم الإداري
2. ✅ تغيير كلمة المرور
3. ✅ إنشاء مستخدمين إضافيين
4. ✅ تعيين الأدوار والصلاحيات
5. ✅ ربط المستخدمين بالشركات

---

**تاريخ الإعداد**: 2024-12-23  
**الحالة**: ✅ جاهز للاستخدام









