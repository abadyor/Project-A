# تحسينات قيود المعاملات (Transaction Constraints)

## نظرة عامة
تم إضافة نظام شامل لإدارة المعاملات (Transactions) في النظام المحاسبي لضمان تكامل البيانات والاتساق في جميع العمليات الحرجة.

## التحسينات المضافة

### 1. UnitOfWork Pattern
تم إنشاء نمط UnitOfWork لإدارة المعاملات:

- **IUnitOfWork Interface** (`AnasSert.Accounting.Application/Interfaces/IUnitOfWork.cs`)
  - واجهة لإدارة المعاملات
  - دعم BeginTransaction, Commit, Rollback
  - طرق ExecuteInTransactionAsync لتنفيذ العمليات داخل معاملة

- **UnitOfWork Implementation** (`AnasSert.Accounting.Infrastructure/Persistence/UnitOfWork.cs`)
  - تنفيذ كامل لإدارة المعاملات
  - معالجة تلقائية للتراجع عند حدوث أخطاء
  - ضمان تكامل البيانات

### 2. تحديث Repository
تم تحديث `EfRepository` لإضافة طرق لا تحفظ تلقائياً:
- `Add(T entity)` - إضافة بدون حفظ
- `Update(T entity)` - تحديث بدون حفظ
- `Delete(T entity)` - حذف بدون حفظ

هذا يسمح باستخدام UnitOfWork للتحكم في وقت الحفظ.

### 3. تحديث الخدمات الحرجة

#### GeneralJournalService
- `CreateAsync`: إنشاء دفتر يومية مع تفاصيل الإدخالات داخل معاملة واحدة
- `UpdateAsync`: تحديث دفتر يومية مع تفاصيله داخل معاملة
- `PostAsync`: ترحيل دفتر يومية داخل معاملة

#### PaymentOrderService
- `ApproveOrderAsync`: إنشاء سلسلة الموافقة وتحديث حالة أمر الدفع داخل معاملة واحدة

#### InventoryService
- `AddTransactionAsync`: إضافة معاملة مخزون وتحديث المخزون الحالي داخل معاملة واحدة
  - التحقق من توفر المخزون قبل البيع
  - ضمان الاتساق بين المعاملة والمخزون
- `DeleteTransactionAsync`: حذف معاملة مخزون وإعادة المخزون داخل معاملة واحدة

### 4. Dependency Injection
تم تسجيل `IUnitOfWork` في `DependencyInjection.cs` كـ Scoped service.

## الفوائد

### 1. تكامل البيانات (Data Integrity)
- جميع العمليات الحرجة تتم داخل معاملات
- في حالة فشل أي جزء من العملية، يتم التراجع عن كل التغييرات تلقائياً

### 2. الاتساق (Consistency)
- ضمان أن البيانات تبقى متسقة حتى في حالة الأخطاء
- منع حالات البيانات غير المكتملة

### 3. الأمان (Safety)
- التحقق من الشروط قبل تنفيذ العمليات (مثل التحقق من المخزون)
- معالجة الأخطاء بشكل آمن

### 4. الأداء (Performance)
- تجميع العمليات المتعددة في معاملة واحدة
- تقليل عدد الاتصالات بقاعدة البيانات

## أمثلة الاستخدام

### استخدام UnitOfWork في خدمة جديدة:

```csharp
public class MyService
{
    private readonly IAsyncRepository<MyEntity> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public MyService(
        IAsyncRepository<MyEntity> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<MyEntityDto> CreateWithTransactionAsync(CreateDto dto)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var entity = new MyEntity { /* ... */ };
            _repository.Add(entity);
            
            // عمليات أخرى...
            
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(entity);
        });
    }
}
```

## ملاحظات مهمة

1. **استخدام Repository Methods بدون Auto-Save**:
   - استخدم `Add()`, `Update()`, `Delete()` (بدون Async) عند العمل داخل معاملة
   - استخدم `AddAsync()`, `UpdateAsync()`, `DeleteAsync()` للعمليات البسيطة التي لا تحتاج معاملات

2. **معالجة الأخطاء**:
   - جميع الأخطاء داخل `ExecuteInTransactionAsync` تؤدي إلى التراجع التلقائي
   - لا حاجة لمعالجة يدوية للتراجع

3. **الأداء**:
   - المعاملات تزيد من وقت القفل على قاعدة البيانات
   - استخدم المعاملات فقط للعمليات الحرجة التي تحتاج تكامل البيانات

## الخدمات المحدثة

✅ GeneralJournalService - جميع العمليات الحرجة
✅ PaymentOrderService - عملية الموافقة
✅ InventoryService - معاملات المخزون

## الخدمات التي يمكن تحديثها لاحقاً

- CustomerInvoiceService - عند إضافة فواتير مع دفتر يومية
- IntercompanyInvoiceService - عند إضافة تسويات بين الشركات
- PayrollService - عند معالجة كشوف المرتبات
- أي خدمة أخرى تحتوي على عمليات متعددة تحتاج تكامل









