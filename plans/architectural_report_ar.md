# تقرير معماري لنظام المحاسبة أنس سيرت

## نظرة عامة على النظام

نظام المحاسبة أنس سيرت هو حل شامل لتخطيط موارد المؤسسات (ERP) مصمم لعمليات المحاسبة متعددة الشركات. يدعم النظام شركات متعددة وفروعها مع هيكل هرمي. يشمل وحدات للمحاسبة العامة، إدارة المخزون، الرواتب، إدارة المشاريع، والمزيد، مع تحكم قوي في الوصول المبني على الأدوار (RBAC) وإمكانيات التدقيق.

## طبقات الهيكل المعماري

يتبع النظام نمط الهيكل النظيف مع الطبقات التالية:

### 1. طبقة المجال (AnasSert.Accounting.Domain)
- تحتوي على كيانات العمل، كائنات القيمة، ومنطق المجال
- تحدد قواعد العمل الأساسية والثوابت
- مستقلة عن مخاوف البنية التحتية

### 2. طبقة التطبيق (AnasSert.Accounting.Application)
- تحتوي على خدمات التطبيق، DTOs، وحالات استخدام العمل
- تنسق كائنات المجال
- تحدد واجهات للتبعيات الخارجية

### 3. طبقة البنية التحتية (AnasSert.Accounting.Infrastructure)
- تنفذ المخاوف الخارجية (قاعدة البيانات، الخدمات الخارجية)
- تحتوي على تنفيذات المستودعات، تعيينات البيانات، والترحيلات
- تستخدم Entity Framework Core للوصول إلى البيانات

### 4. طبقة API (AnasSert.Accounting.API)
- واجهة برمجة تطبيقات ويب RESTful باستخدام ASP.NET Core
- تتعامل مع طلبات واستجابات HTTP
- تنفذ المصادقة والترخيص

### 5. طبقة العميل (client/)
- تطبيق واجهة أمامية مبني على React
- TypeScript للسلامة النوعية
- واجهة مستجيبة مع دعم RTL للعربية

## الكيانات الرئيسية والعلاقات

### الكيانات الأساسية

#### إدارة المستخدمين
- **المستخدم**: يمثل مستخدمي النظام مع تفاصيل المصادقة
  - الخصائص: Username, Email, PasswordHash, FirstName, LastName, PhoneNumber, IsActive, EmailConfirmed, LastLoginDate, FailedLoginAttempts, LockoutEnd
  - العلاقات: UserRoles (many), UserCompanies (many), UserPermissions (many), AuditLogs (many)

- **الدور**: يحدد أدوار المستخدمين في النظام
  - الخصائص: RoleName, Description, IsSystemRole
  - العلاقات: UserRoles (many), RolePermissions (many)

- **الصلاحية**: صلاحيات دقيقة مع أنواع الوحدات والصلاحيات
  - الخصائص: PermissionName, Description, Module (enum), PermissionType (enum), Resource
  - العلاقات: RolePermissions (many), UserPermissions (many)

#### هرمية الشركات
- **الشركة**: دعم متعدد الشركات مع هيكل هرمي
  - الخصائص: CompanyName, CompanyNameAR, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, Type (enum), CurrencyCode, FiscalYearStart, IsActive, ParentCompanyId
  - العلاقات: ParentCompany (1), Subsidiaries (many), Projects (many), Accounts (many), Customers (many), Suppliers (many)

#### جوهر المحاسبة
- **دليل الحسابات**: دليل حسابات هرمي
  - الخصائص: AccountCode, AccountNameAR, AccountNameEN, AccountType, IsActive, ParentAccountId, CompanyId
  - العلاقات: ParentAccount (1), SubAccounts (many), Company (1), EntryDetails (many)

- **اليومية العامة**: حاوية إدخالات اليومية
  - الخصائص: JournalNumber, JournalDate, Description, ReferenceNumber, TotalDebit, TotalCredit, IsPosted, PostedDate, CompanyId
  - العلاقات: Company (1), EntryDetails (many)

- **تفصيل الإدخال**: خطوط إدخال اليومية الفردية
  - الخصائص: Description, Debit, Credit, ReferenceNumber, JournalId, AccountId, CostCenterId, ProjectId
  - العلاقات: GeneralJournal (1), Account (1), CostCenter (1), Project (1)

#### العملاء والموردون
- **العميل**: معلومات العميل
  - الخصائص: CustomerCode, CustomerName, CustomerNameAR, TaxNumber, TaxCardNumber, Address, City, Phone, Email, IsActive, CompanyId
  - العلاقات: Company (1), Projects (many), Invoices (many)

- **المورد**: معلومات المورد
  - الخصائص: SupplierCode, SupplierName, SupplierNameAR, TaxNumber, Address, Phone, Email, BankDetails, IsActive, CompanyId
  - العلاقات: Company (1), Invoices (many)

#### المشاريع ومراكز التكلفة
- **المشروع**: إدارة المشاريع
  - الخصائص: ProjectCode, ProjectName, ContractNumber, ProjectValue, StartDate, EndDate, Status, ProjectLocation, CustomerId, CompanyId
  - العلاقات: Customer (1), Company (1), EntryDetails (many)

- **مركز التكلفة**: هرمية مراكز التكلفة
  - الخصائص: CostCenterCode, CostCenterName, CostCenterNameAR, IsActive, ParentCostCenterId, CompanyId
  - العلاقات: ParentCostCenter (1), SubCostCenters (many), Company (1), EntryDetails (many)

### مخطط علاقات الكيانات

```mermaid
erDiagram
    المستخدم ||--o{ دور المستخدم : has
    المستخدم ||--o{ شركة المستخدم : accesses
    المستخدم ||--o{ صلاحية المستخدم : has
    المستخدم ||--o{ سجل التدقيق : creates

    الدور ||--o{ دور المستخدم : assigned_to
    الدور ||--o{ صلاحية الدور : has

    الصلاحية ||--o{ صلاحية الدور : granted_to
    الصلاحية ||--o{ صلاحية المستخدم : assigned_to

    الشركة ||--o{ الشركة : "parent of"
    الشركة ||--o{ المشروع : owns
    الشركة ||--o{ دليل الحسابات : owns
    الشركة ||--o{ العميل : owns
    الشركة ||--o{ المورد : owns
    الشركة ||--o{ شركة المستخدم : grants_access

    دليل الحسابات ||--o{ دليل الحسابات : "parent of"
    دليل الحسابات ||--o{ تفصيل الإدخال : used_in

    اليومية العامة ||--o{ تفصيل الإدخال : contains

    تفصيل الإدخال }o--|| دليل الحسابات : debits_credits
    تفصيل الإدخال }o--|| مركز التكلفة : allocated_to
    تفصيل الإدخال }o--|| المشروع : assigned_to

    العميل ||--o{ المشروع : sponsors
    العميل ||--o{ فاتورة العميل : billed_by

    المورد ||--o{ فاتورة المورد : supplies_to

    المشروع ||--o{ تفصيل الإدخال : costs_tracked
    مركز التكلفة ||--o{ تفصيل الإدخال : costs_allocated
```

## الأمان والتحكم في الوصول

### التحكم في الوصول المبني على الأدوار (RBAC)
- يتم تعيين الأدوار للمستخدمين
- الأدوار لها صلاحيات
- الصلاحيات محددة بالوحدات مع عمليات CRUD
- هيكل هرمي للشركات مع تحكم في الوصول
- يمكن منح صلاحيات المستخدم مباشرة أو من خلال الأدوار

### نظام التدقيق
- يتم تسجيل جميع العمليات الحرجة
- سجلات التدقيق تتبع إجراءات المستخدمين، الطوابع الزمنية، والتغييرات
- مراقبة أحداث الأمان

## قيود البيانات وقواعد العمل

### القيود الرئيسية
- قيود فريدة على الرموز (رقم الضريبة للشركة، رمز العميل، إلخ)
- مفاتيح مركبة لجداول الوصل (UserPermission: UserId + PermissionId)
- علاقات المفاتيح الخارجية مع سلوكيات الحذف المناسبة
- الحقول المطلوبة لبيانات العمل الحرجة
- العلاقات الهرمية (فروع الشركات، هرمية دليل الحسابات)

### قواعد العمل
- يمكن للشركات أن يكون لها فروع ولكن ليس مراجع دائرية
- يجب أن تتوازن إدخالات اليومية (إجمالي المدين = إجمالي الدائن)
- يجب أن ينتمي المستخدمون إلى شركة واحدة على الأقل
- يتم فرض الصلاحيات على مستوى واجهة المستخدم مع الحراس

## اعتبارات الأداء

### استراتيجية الفهرسة
- فهارس فريدة على حقول الرموز
- فهارس مركبة حيثما لزم الأمر
- فهارس المفاتيح الخارجية للأداء

### تقسيم البيانات
- عزل البيانات المبني على الشركة
- اعتبارات السنة المالية لمجموعات البيانات الكبيرة

## القابلية للتوسع

### نظام الوحدات
- الصلاحيات منظمة حسب الوحدات
- يمكن إضافة وحدات جديدة مع الصلاحيات المقابلة
- تكوينات الكيانات قابلة للتوسع

### هيكل متعدد الشركات
- جميع الكيانات الرئيسية محدودة بالشركة
- يتم التحكم في وصول المستخدم لكل شركة
- يمكن أن تكون التقارير محددة بالشركة أو مجمعة

يوفر هذا الهيكل أساساً متيناً لعمليات المحاسبة المؤسسية مع التركيز على قابلية التوسع، الأمان، وقابلية الصيانة.