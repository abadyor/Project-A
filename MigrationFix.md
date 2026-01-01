# خطوات إصلاح مشكلة Migration

## المشكلة:
أضفت الحقول يدوياً مما يسبب تعارض مع Migration

## الحل 1: إعادة تعيين قاعدة البيانات (موصى به)

### الخطوات:
1. **شغل ResetDatabase.sql** في SQL Server
2. **شغل الأمر التالي** في مجلد API:
   ```bash
   dotnet ef database update
   ```
3. **أعد تشغيل الـ API**

## الحل 2: إنشاء Migration جديدة

### الخطوات:
1. **حذف Migration الحالية**:
   ```bash
   dotnet ef migrations remove
   ```

2. **إنشاء Migration جديدة**:
   ```bash
   dotnet ef migrations add FixMissingColumns
   ```

3. **تطبيق Migration**:
   ```bash
   dotnet ef database update
   ```

## الحل 3: تجاهل التغييرات اليدوية

### الخطوات:
1. **إضافة Add-Migration** لتسجيل التغييرات:
   ```bash
   dotnet ef migrations add AddManualChanges
   ```

2. **تطبيق التغييرات**:
   ```bash
   dotnet ef database update
   ```

## ملاحظات:
- الحل 1 هو الأفضل لأنه يضمن توافق قاعدة البيانات مع الـ Code
- إذا كانت لديك بيانات هامة، قم بعمل نسخة احتياطية أولاً
