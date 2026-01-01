# Copilot Coding Agent Instructions for AnasSert Accounting

## Project Overview

- **Architecture:** Clean Architecture with clear separation: API (presentation), Application (business logic), Domain (entities), Infrastructure (data access).
- **Backend:** ASP.NET Core Web API (.NET 9), Entity Framework Core, SQL Server, JWT Auth, Swagger, CORS enabled.
- **Frontend:** React + TypeScript + Vite, React Query, modern UI, RTL support.

## Key Workflows

- **Run Backend:**
  ```bash
  cd "e:\Anas Sert Company\AnasSert.Accounting.API"
  dotnet run
  # API at http://localhost:5202
  ```
- **Run Frontend:**
  ```bash
  cd "e:\Anas Sert Company\client"
  npm run dev
  # App at http://localhost:5173
  ```
- **Insert Sample Data:**
  Run `InsertSampleData.ps1` to populate the DB for testing.

## Patterns & Conventions

- **Dependency Injection:** All services registered in `DependencyInjection.cs` in Application/Infrastructure.
- **Repository & UnitOfWork:** Used for all data access. See `Infrastructure/Persistence`.
- **Soft Delete:** Entities inherit `BaseEntity` with `IsDeleted` property. Global query filter applied.
- **Advanced Reports:** Keyless DTOs registered in `ApplicationDbContext`.
- **Audit Trail:** All changes logged in `AuditLogs` table. See `AuditService`.
- **Financial Consolidation:** Dedicated services and tables (see `Consolidation*` in Domain/Infrastructure).
- **Authentication/Authorization:** JWT, roles, permissions, user-company mapping.
- **RTL & Arabic:** UI and data support full RTL and Arabic labels.

## Integration Points

- **Swagger:** API docs at `/swagger` (dev only).
- **CORS:** Open for frontend integration.
- **Database:** Connection string in `appsettings.json`.

## File/Directory Map

- `AnasSert.Accounting.API/` - API entrypoint, config, controllers
- `AnasSert.Accounting.Application/` - Business logic, services, DTOs
- `AnasSert.Accounting.Domain/` - Entities, core logic
- `AnasSert.Accounting.Infrastructure/` - Data access, migrations, persistence
- `client/` - React app (see `src/` for pages/components)

## Examples

- **Add new service:** Register in `DependencyInjection.cs` (Application), implement interface in `Services/`.
- **Add new API endpoint:** Add controller in `API/Controllers/`, service in Application, entity in Domain if needed.
- **Add report:** Add DTO in Application/DTOs, register as keyless in `ApplicationDbContext`.

## 🔍 اقتراحات هندسية وتدقيق محاسبي

**لضمان نظام محاسبي محكم بدون أخطاء منطقية أو محاسبية، يجب مراعاة التالي:**

### 1. تدقيق العمليات المحاسبية

- تحقق دائم من توازن القيود (Debit = Credit) في كل عملية.
- أضف اختبارات تلقائية لكل سيناريو محاسبي (إدخال، تعديل، حذف، إغلاق فترة).
- راقب عمليات الإغلاق والترحيل المالي لضمان عدم تكرار أو فقدان القيود.

### 2. الدمج المالي والتقارير الموحدة

- نفذ عمليات دمج تلقائي للقوائم المالية بين الشركات التابعة مع إزالة المعاملات البينية.
- أضف تقارير مالية موحدة تدعم تحويل العملات وتوضيح الفروقات.

### 3. سجل التدقيق (Audit Trail)

- سجل كل عملية تغيير (من، ماذا، متى) مع إمكانية الاستعادة (Rollback).
- أضف تقارير تدقيق مفصلة لكل وحدة.

### 4. نظام الصلاحيات والأمان

- طبق صلاحيات متقدمة على مستوى الشركة والوحدة.
- راقب محاولات الدخول غير المصرح بها وسجلها.

### 5. إدارة الفواتير والمدفوعات

- اربط كل فاتورة بقيود دفتر اليومية تلقائيًا.
- أضف آلية تسوية تلقائية للبنوك والمدفوعات.

### 6. إدارة المخزون والأصول

- راقب عمليات الجرد والتسوية مع الحسابات المالية.
- أضف تنبيهات عند وجود فروقات أو أخطاء في الجرد.

### 7. الرواتب والموارد البشرية

- أضف دعم كامل للاستقطاعات والبدلات والمزايا.
- تحقق من صحة كشوف الرواتب وربطها بالحسابات.

### 8. التكامل مع الأنظمة الخارجية

- أضف Webhooks ودعم استيراد/تصدير البيانات.
- فعّل تكامل مباشر مع البنوك عبر API.

### 9. اختبارات تلقائية ومراجعة الكود

- أضف اختبارات وحدات وتكامل لكل وحدة محاسبية.
- راجع الكود دوريًا لضمان عدم وجود أخطاء منطقية أو محاسبية.

### 10. مراقبة الأداء والتنبيهات

- راقب أداء النظام وأضف تنبيهات عند وجود بطء أو أخطاء متكررة.
- أضف تقارير دورية عن صحة النظام.

---

**تطبيق هذه الاقتراحات يرفع مستوى الأمان والجودة ويقلل الأخطاء المحاسبية والمنطقية بشكل كبير.**

---

**Keep instructions concise and project-specific. Update this file as architecture or workflows evolve.**
