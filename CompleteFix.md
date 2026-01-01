# خطوات إصلاح كامل

## 1. تم إصلاح DTOs ✓
- CustomerDto: أضيف NameAR
- ChartOfAccountDto: أضيف CurrentBalance

## 2. خطوات إعادة بناء قاعدة البيانات

### الخطوة 1: شغل ResetDatabase.sql
1. افتح SQL Server Management Studio
2. شغل ResetDatabase.sql
3. ستُحذف قاعدة البيانات وتُعاد من جديد

### الخطوة 2: تطبيق Migrations
في مجلد API:
```bash
cd "e:\Anas Sert Company\AnasSert.Accounting.API"
dotnet ef database update
```

### الخطوة 3: تشغيل الـ API
```bash
dotnet run
```

### الخطوة 4: اختبار الواجهة
1. افتح http://localhost:5173
2. جرب تسجيل الدخول
3. اختبر التقارير

## النتيجة:
- قاعدة بيانات متوافقة مع الـ Code
- DTOs متوافقة مع Entities  
- جميع التقارير ستعمل بدون أخطاء
