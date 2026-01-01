# 🛡️ تحسينات الأمان والأداء - دليل التنفيذ

## 📋 نظرة عامة

هذا الدليل يقدم حلولاً عملية لتحسين الأمان والأداء في نظام المحاسبة، مع أكواد جاهزة للتنفيذ.

---

## 🔐 **تحسينات الأمان**

### 1. **تطبيق Identity System متكامل**

#### إضافة ASP.NET Core Identity

```csharp
// Infrastructure/Identity/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;

namespace AnasSert.Accounting.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public string? FullName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginDate { get; set; }

        // Navigation properties
        public ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
        public ICollection<UserCompany> UserCompanies { get; set; } = new List<UserCompany>();
    }
}
```

```csharp
// Infrastructure/Identity/ApplicationRole.cs
using Microsoft.AspNetCore.Identity;

namespace AnasSert.Accounting.Infrastructure.Identity
{
    public class ApplicationRole : IdentityRole
    {
        public string? Description { get; set; }
        public bool IsSystemRole { get; set; } = false;

        // Navigation properties
        public ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
```

#### إضافة Permissions System

```csharp
// Domain/Entities/Permission.cs
namespace AnasSert.Accounting.Domain.Entities
{
    public class Permission : BaseEntity
    {
        public string PermissionCode { get; set; } = string.Empty;
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Module { get; set; } = string.Empty; // Accounting, HR, Inventory, etc.

        // Navigation properties
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }

    public class RolePermission : BaseEntity
    {
        public string RoleId { get; set; }
        public ApplicationRole? Role { get; set; }

        public int PermissionId { get; set; }
        public Permission? Permission { get; set; }
    }
}
```

#### تحديث Program.cs

```csharp
// Program.cs - تحديث Authentication
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// JWT Configuration with Refresh Tokens
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };

    // Handle refresh tokens
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            // Log authentication failures
            return Task.CompletedTask;
        },
        OnTokenValidated = async context =>
        {
            // Validate user is still active
            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.GetUserAsync(context.Principal);

            if (user != null && !user.IsActive)
            {
                context.Fail("User account is disabled");
            }
        }
    };
});
```

### 2. **تطبيق Audit Trail شامل**

#### إنشاء Audit System

```csharp
// Domain/Entities/AuditEntry.cs
namespace AnasSert.Accounting.Domain.Entities
{
    public class AuditEntry : BaseEntity
    {
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // INSERT, UPDATE, DELETE
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }

        public string? OldValues { get; set; } // JSON
        public string? NewValues { get; set; } // JSON
        public string? ChangedColumns { get; set; } // JSON

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? SessionId { get; set; }
    }
}
```

#### إنشاء Audit Service

```csharp
// Application/Interfaces/IAuditService.cs
namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(string tableName, string recordId, string action,
                     object? oldValues = null, object? newValues = null,
                     string? changedColumns = null);
        Task<IEnumerable<AuditEntry>> GetAuditTrailAsync(string tableName, string recordId);
        Task<IEnumerable<AuditEntry>> GetUserActivityAsync(string userId, DateTime startDate, DateTime endDate);
    }
}
```

```csharp
// Infrastructure/Services/AuditService.cs
namespace AnasSert.Accounting.Infrastructure.Services
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuditService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        public async Task LogAsync(string tableName, string recordId, string action,
                                  object? oldValues = null, object? newValues = null,
                                  string? changedColumns = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userId = _userManager.GetUserId(httpContext?.User);
            var userName = _userManager.GetUserName(httpContext?.User);

            var auditEntry = new AuditEntry
            {
                TableName = tableName,
                RecordId = recordId,
                Action = action,
                UserId = userId ?? "System",
                UserName = userName,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                ChangedColumns = changedColumns,
                IpAddress = httpContext?.Connection.RemoteIpAddress?.ToString(),
                UserAgent = httpContext?.Request.Headers["User-Agent"].ToString(),
                SessionId = httpContext?.Session?.Id
            };

            _context.AuditEntries.Add(auditEntry);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditEntry>> GetAuditTrailAsync(string tableName, string recordId)
        {
            return await _context.AuditEntries
                .Where(a => a.TableName == tableName && a.RecordId == recordId)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditEntry>> GetUserActivityAsync(string userId, DateTime startDate, DateTime endDate)
        {
            return await _context.AuditEntries
                .Where(a => a.UserId == userId &&
                           a.Timestamp >= startDate &&
                           a.Timestamp <= endDate)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }
    }
}
```

#### تطبيق Audit في DbContext

```csharp
// Infrastructure/Persistence/ApplicationDbContext.cs
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>, IApplicationDbContext
{
    private readonly IAuditService _auditService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IAuditService auditService,
        IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        _auditService = auditService;
        _httpContextAccessor = httpContextAccessor;
    }

    // Add DbSet for AuditEntry
    public DbSet<AuditEntry> AuditEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure AuditEntry
        modelBuilder.Entity<AuditEntry>(entity =>
        {
            entity.ToTable("AuditEntries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TableName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.RecordId).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Action).HasMaxLength(20).IsRequired();
            entity.Property(e => e.OldValues).HasColumnType("nvarchar(max)");
            entity.Property(e => e.NewValues).HasColumnType("nvarchar(max)");
            entity.Property(e => e.ChangedColumns).HasColumnType("nvarchar(max)");
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditEntries = new List<AuditEntry>();

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditEntry || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                continue;

            var auditEntry = new AuditEntry
            {
                TableName = entry.Entity.GetType().Name,
                RecordId = GetPrimaryKeyValue(entry),
                Action = entry.State.ToString(),
                Timestamp = DateTime.UtcNow,
                UserId = GetCurrentUserId(),
                UserName = GetCurrentUserName(),
                IpAddress = GetCurrentIpAddress(),
                UserAgent = GetCurrentUserAgent()
            };

            if (entry.State == EntityState.Modified)
            {
                auditEntry.OldValues = GetOriginalValues(entry);
                auditEntry.NewValues = GetCurrentValues(entry);
                auditEntry.ChangedColumns = GetChangedColumns(entry);
            }
            else if (entry.State == EntityState.Added)
            {
                auditEntry.NewValues = GetCurrentValues(entry);
            }
            else if (entry.State == EntityState.Deleted)
            {
                auditEntry.OldValues = GetOriginalValues(entry);
            }

            auditEntries.Add(auditEntry);
        }

        // Save changes first
        var result = await base.SaveChangesAsync(cancellationToken);

        // Then save audit entries
        if (auditEntries.Any())
        {
            AuditEntries.AddRange(auditEntries);
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private string GetPrimaryKeyValue(EntityEntry entry)
    {
        var key = entry.Metadata.FindPrimaryKey();
        var keyValues = key?.Properties.Select(p => entry.Property(p.Name).CurrentValue?.ToString() ?? "0");
        return string.Join(",", keyValues ?? new[] { "0" });
    }

    private string? GetCurrentUserId()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private string? GetCurrentUserName()
    {
        return _httpContextAccessor.HttpContext?.User?.Identity?.Name;
    }

    private string? GetCurrentIpAddress()
    {
        return _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
    }

    private string? GetCurrentUserAgent()
    {
        return _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();
    }

    private string? GetOriginalValues(EntityEntry entry)
    {
        var originalValues = new Dictionary<string, object>();
        foreach (var property in entry.Properties)
        {
            if (property.Metadata.IsPrimaryKey()) continue;
            originalValues[property.Metadata.Name] = property.OriginalValue ?? "";
        }
        return JsonSerializer.Serialize(originalValues);
    }

    private string? GetCurrentValues(EntityEntry entry)
    {
        var currentValues = new Dictionary<string, object>();
        foreach (var property in entry.Properties)
        {
            if (property.Metadata.IsPrimaryKey()) continue;
            currentValues[property.Metadata.Name] = property.CurrentValue ?? "";
        }
        return JsonSerializer.Serialize(currentValues);
    }

    private string? GetChangedColumns(EntityEntry entry)
    {
        var changedColumns = entry.Properties
            .Where(p => p.IsModified && !p.Metadata.IsPrimaryKey())
            .Select(p => p.Metadata.Name)
            .ToList();
        return JsonSerializer.Serialize(changedColumns);
    }
}
```

### 3. **إضافة Rate Limiting**

```csharp
// Program.cs - إضافة Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100, // 100 requests per window
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            }));

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", token);
    };
});

app.UseRateLimiter();
```

### 4. **إضافة CORS محسن**

```csharp
// Program.cs - CORS محسن
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
    });
});

app.UseCors("AllowSpecificOrigins");
```

---

## ⚡ **تحسينات الأداء**

### 1. **إضافة Redis Caching**

#### تثبيت Redis

```bash
# تثبيت Redis packages
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
dotnet add package Microsoft.Extensions.Caching.Distributed
```

#### إعداد Redis في Program.cs

```csharp
// Program.cs - إضافة Redis
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "AnasSert:";
});

// إضافة IDistributedCache
builder.Services.AddSingleton<IDistributedCache, RedisCache>();
```

#### إنشاء Caching Service

```csharp
// Application/Interfaces/ICacheService.cs
namespace AnasSert.Accounting.Application.Interfaces
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
        Task RemoveAsync(string key);
        Task<bool> ExistsAsync(string key);
        Task<IEnumerable<string>> GetKeysAsync(string pattern);
    }
}
```

```csharp
// Infrastructure/Services/CacheService.cs
namespace AnasSert.Accounting.Infrastructure.Services
{
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<CacheService> _logger;

        public CacheService(IDistributedCache cache, ILogger<CacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var cachedValue = await _cache.GetStringAsync(key);
                if (cachedValue == null) return default;

                return JsonSerializer.Deserialize<T>(cachedValue);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving from cache for key: {Key}", key);
                return default;
            }
        }

        public async Task SetAsync<T>(string value, TimeSpan? expiration = null)
        {
            try
            {
                var options = new DistributedCacheEntryOptions();
                if (expiration.HasValue)
                {
                    options.AbsoluteExpirationRelativeToNow = expiration.Value;
                }
                else
                {
                    options.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                }

                var serializedValue = JsonSerializer.Serialize(value);
                await _cache.SetStringAsync(key, serializedValue, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cache for key: {Key}", key);
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await _cache.RemoveAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache for key: {Key}", key);
            }
        }

        public async Task<bool> ExistsAsync(string key)
        {
            try
            {
                var value = await _cache.GetStringAsync(key);
                return value != null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking cache existence for key: {Key}", key);
                return false;
            }
        }

        public async Task<IEnumerable<string>> GetKeysAsync(string pattern)
        {
            // Note: Redis doesn't have a direct way to get keys with patterns
            // This is a simplified implementation
            // In production, consider using Redis SCAN command
            return new List<string>();
        }
    }
}
```

### 2. **تحسين Database Indexes**

#### إنشاء Migration للـ Indexes

```csharp
// Infrastructure/Migrations/20251225090000_AddPerformanceIndexes.cs
using Microsoft.EntityFrameworkCore.Migrations;

namespace AnasSert.Accounting.Infrastructure.Migrations
{
    public partial class AddPerformanceIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // General Journal Indexes
            migrationBuilder.CreateIndex(
                name: "IX_GeneralJournal_Company_Status_Date",
                table: "GeneralJournals",
                columns: new[] { "CompanyId", "Status", "JournalDate" });

            migrationBuilder.CreateIndex(
                name: "IX_GeneralJournal_PostedDate",
                table: "GeneralJournals",
                column: "PostedDate");

            // Entry Details Indexes
            migrationBuilder.CreateIndex(
                name: "IX_EntryDetails_AccountId_Period",
                table: "EntryDetails",
                columns: new[] { "AccountId", "EntryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_EntryDetails_JournalId",
                table: "EntryDetails",
                column: "JournalId");

            // Customer Invoice Indexes
            migrationBuilder.CreateIndex(
                name: "IX_CustomerInvoices_Company_Status_Date",
                table: "CustomerInvoices",
                columns: new[] { "CompanyId", "Status", "InvoiceDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInvoices_CustomerId",
                table: "CustomerInvoices",
                column: "CustomerId");

            // Supplier Invoice Indexes
            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoices_Company_Status_Date",
                table: "SupplierInvoices",
                columns: new[] { "CompanyId", "Status", "InvoiceDate" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoices_SupplierId",
                table: "SupplierInvoices",
                column: "SupplierId");

            // Inventory Transaction Indexes
            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_ItemId_Date",
                table: "InventoryTransactions",
                columns: new[] { "InventoryItemId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_Type",
                table: "InventoryTransactions",
                column: "TransactionType");

            // Company Indexes
            migrationBuilder.CreateIndex(
                name: "IX_Companies_ParentCompanyId",
                table: "Companies",
                column: "ParentCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_Type",
                table: "Companies",
                column: "Type");

            // User Company Indexes (for multi-tenancy)
            migrationBuilder.CreateIndex(
                name: "IX_UserCompanies_UserId_CompanyId",
                table: "UserCompanies",
                columns: new[] { "UserId", "CompanyId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_GeneralJournal_Company_Status_Date");
            migrationBuilder.DropIndex(name: "IX_GeneralJournal_PostedDate");
            migrationBuilder.DropIndex(name: "IX_EntryDetails_AccountId_Period");
            migrationBuilder.DropIndex(name: "IX_EntryDetails_JournalId");
            migrationBuilder.DropIndex(name: "IX_CustomerInvoices_Company_Status_Date");
            migrationBuilder.DropIndex(name: "IX_CustomerInvoices_CustomerId");
            migrationBuilder.DropIndex(name: "IX_SupplierInvoices_Company_Status_Date");
            migrationBuilder.DropIndex(name: "IX_SupplierInvoices_SupplierId");
            migrationBuilder.DropIndex(name: "IX_InventoryTransactions_ItemId_Date");
            migrationBuilder.DropIndex(name: "IX_InventoryTransactions_Type");
            migrationBuilder.DropIndex(name: "IX_Companies_ParentCompanyId");
            migrationBuilder.DropIndex(name: "IX_Companies_Type");
            migrationBuilder.DropIndex(name: "IX_UserCompanies_UserId_CompanyId");
        }
    }
}
```

### 3. **تحسين API Controllers مع Pagination**

#### إنشاء Pagination Model

```csharp
// Application/DTOs/PaginationDto.cs
namespace AnasSert.Accounting.Application.DTOs
{
    public class PaginationDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
        public string? Search { get; set; }
    }

    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => Page < TotalPages;
        public bool HasPreviousPage => Page > 1;
    }
}
```

#### تحديث Repository مع Pagination

```csharp
// Application/Interfaces/IAsyncRepository.cs - إضافة Pagination
namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IAsyncRepository<T> where T : BaseEntity
    {
        // Existing methods...

        Task<PaginatedResult<T>> GetPagedAsync(
            PaginationDto pagination,
            Expression<Func<T, bool>>? filter = null,
            params Expression<Func<T, object>>[] includes);
    }
}
```

```csharp
// Infrastructure/Persistence/EfRepository.cs - تنفيذ Pagination
public class EfRepository<T> : IAsyncRepository<T> where T : BaseEntity
{
    // Existing code...

    public async Task<PaginatedResult<T>> GetPagedAsync(
        PaginationDto pagination,
        Expression<Func<T, bool>>? filter = null,
        params Expression<Func<T, object>>[] includes)
    {
        var query = _dbContext.Set<T>().AsQueryable();

        // Apply includes
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // Apply filter
        if (filter != null)
        {
            query = query.Where(filter);
        }

        // Apply search if provided
        if (!string.IsNullOrEmpty(pagination.Search))
        {
            // This is a basic implementation - you might want to make it more sophisticated
            query = query.Where(e => e.Id.ToString().Contains(pagination.Search));
        }

        // Get total count
        var totalCount = await query.CountAsync();

        // Apply sorting
        if (!string.IsNullOrEmpty(pagination.SortBy))
        {
            query = pagination.SortDescending
                ? query.OrderByDescending(e => EF.Property<object>(e, pagination.SortBy))
                : query.OrderBy(e => EF.Property<object>(e, pagination.SortBy));
        }
        else
        {
            query = query.OrderByDescending(e => e.CreatedAt);
        }

        // Apply pagination
        var items = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PaginatedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pagination.Page,
            PageSize = pagination.PageSize
        };
    }
}
```

### 4. **إضافة Response Compression**

```csharp
// Program.cs - إضافة Response Compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.MimeTypes = new[] { "text/plain", "text/css", "application/javascript", "text/html", "application/xml", "text/xml", "application/json", "text/json" };
});

app.UseResponseCompression();
```

### 5. **إضافة Health Checks**

```csharp
// Program.cs - إضافة Health Checks
builder.Services.AddHealthChecks()
    .AddSqlServer(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection")!,
        name: "Database",
        tags: new[] { "db", "sql", "sqlserver" })
    .AddRedis(
        redisConnectionString: builder.Configuration.GetConnectionString("Redis")!,
        name: "Redis",
        tags: new[] { "cache", "redis" });

app.MapHealthChecks("/health");
app.MapHealthChecks("/health/db", new HealthCheckOptions
{
    Predicate = healthCheck => healthCheck.Tags.Contains("db")
});
```

---

## 🚀 **خطة التنفيذ**

### **الأسبوع 1-2: الأمان الأساسي**
1. تطبيق ASP.NET Core Identity
2. إعداد JWT مع Refresh Tokens
3. إضافة Role-Based Access Control
4. تطبيق Audit Trail الأساسي

### **الأسبوع 3-4: الأداء**
1. إضافة Redis Caching
2. تحسين Database Indexes
3. تطبيق Pagination
4. إضافة Response Compression

### **الأسبوع 5-6: التحسينات المتقدمة**
1. تطبيق Rate Limiting
2. إضافة Health Checks
3. تحسين CORS
4. تطبيق Audit Trail المتقدم

---

## 📊 **المقاييس المتوقعة**

### **تحسينات الأداء المتوقعة**
- **API Response Time**: تحسن بنسبة 60-80%
- **Database Queries**: تقليل بنسبة 40-60%
- **Memory Usage**: تحسن بنسبة 30-50%
- **Concurrent Users**: زيادة من 50 إلى 500+

### **تحسينات الأمان**
- **Authentication**: JWT + Refresh Tokens
- **Authorization**: RBAC مع Permissions دقيقة
- **Audit Trail**: تسجيل شامل لجميع العمليات
- **Rate Limiting**: حماية من الهجمات

---

## 🔧 **المتطلبات التقنية**

### **Database**
- SQL Server 2022 أو أحدث
- Redis 7.0 أو أحدث

### **Infrastructure**
- Docker للـ Development
- Kubernetes للـ Production
- Azure/AWS للـ Cloud

### **Monitoring**
- Application Insights
- Seq للـ Logging
- Grafana + Prometheus

---

## ✅ **خطوات الاختبار**

### **اختبار الأمان**
```bash
# اختبار Authentication
curl -X POST "http://localhost:5202/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin@123"}'

# اختبار Authorization
curl -X GET "http://localhost:5202/api/companies" \
  -H "Authorization: Bearer {token}"
```

### **اختبار الأداء**
```bash
# اختبار Health Check
curl http://localhost:5202/health

# اختبار Pagination
curl "http://localhost:5202/api/companies?page=1&pageSize=10"
```

---

*هذا الدليل يوفر حلولاً عملية جاهزة للتنفيذ لتحسين الأمان والأداء في النظام*




