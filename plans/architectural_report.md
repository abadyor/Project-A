# Architectural Report for Anas Sert Accounting System

## System Overview

The Anas Sert Accounting System is a comprehensive enterprise resource planning (ERP) solution designed for multi-company accounting operations. The system supports multiple companies, subsidiaries, and branches with a hierarchical structure. It includes modules for general accounting, inventory management, payroll, project management, and more, with robust role-based access control (RBAC) and audit capabilities.

## Architecture Layers

The system follows a clean architecture pattern with the following layers:

### 1. Domain Layer (AnasSert.Accounting.Domain)
- Contains business entities, value objects, and domain logic
- Defines the core business rules and invariants
- Independent of infrastructure concerns

### 2. Application Layer (AnasSert.Accounting.Application)
- Contains application services, DTOs, and business use cases
- Orchestrates domain objects
- Defines interfaces for external dependencies

### 3. Infrastructure Layer (AnasSert.Accounting.Infrastructure)
- Implements external concerns (database, external services)
- Contains repository implementations, data mappings, and migrations
- Uses Entity Framework Core for data access

### 4. API Layer (AnasSert.Accounting.API)
- RESTful web API using ASP.NET Core
- Handles HTTP requests and responses
- Implements authentication and authorization

### 5. Client Layer (client/)
- React-based frontend application
- TypeScript for type safety
- Responsive UI with RTL support for Arabic

## Key Entities and Relationships

### Core Entities

#### User Management
- **User**: Represents system users with authentication details
  - Properties: Username, Email, PasswordHash, FirstName, LastName, PhoneNumber, IsActive, EmailConfirmed, LastLoginDate, FailedLoginAttempts, LockoutEnd
  - Relationships: UserRoles (many), UserCompanies (many), UserPermissions (many), AuditLogs (many)

- **Role**: Defines user roles in the system
  - Properties: RoleName, Description, IsSystemRole
  - Relationships: UserRoles (many), RolePermissions (many)

- **Permission**: Granular permissions with module and permission types
  - Properties: PermissionName, Description, Module (enum), PermissionType (enum), Resource
  - Relationships: RolePermissions (many), UserPermissions (many)

#### Company Hierarchy
- **Company**: Multi-company support with hierarchical structure
  - Properties: CompanyName, CompanyNameAR, CompanyNameEN, TaxNumber, CommercialRegister, Address, City, Phone, Email, Type (enum), CurrencyCode, FiscalYearStart, IsActive, ParentCompanyId
  - Relationships: ParentCompany (1), Subsidiaries (many), Projects (many), Accounts (many), Customers (many), Suppliers (many)

#### Accounting Core
- **ChartOfAccount**: Hierarchical chart of accounts
  - Properties: AccountCode, AccountNameAR, AccountNameEN, AccountType, IsActive, ParentAccountId, CompanyId
  - Relationships: ParentAccount (1), SubAccounts (many), Company (1), EntryDetails (many)

- **GeneralJournal**: Journal entries container
  - Properties: JournalNumber, JournalDate, Description, ReferenceNumber, TotalDebit, TotalCredit, IsPosted, PostedDate, CompanyId
  - Relationships: Company (1), EntryDetails (many)

- **EntryDetail**: Individual journal entry lines
  - Properties: Description, Debit, Credit, ReferenceNumber, JournalId, AccountId, CostCenterId, ProjectId
  - Relationships: GeneralJournal (1), Account (1), CostCenter (1), Project (1)

#### Customers and Suppliers
- **Customer**: Customer information
  - Properties: CustomerCode, CustomerName, CustomerNameAR, TaxNumber, TaxCardNumber, Address, City, Phone, Email, IsActive, CompanyId
  - Relationships: Company (1), Projects (many), Invoices (many)

- **Supplier**: Supplier information
  - Properties: SupplierCode, SupplierName, SupplierNameAR, TaxNumber, Address, Phone, Email, BankDetails, IsActive, CompanyId
  - Relationships: Company (1), Invoices (many)

#### Projects and Cost Centers
- **Project**: Project management
  - Properties: ProjectCode, ProjectName, ContractNumber, ProjectValue, StartDate, EndDate, Status, ProjectLocation, CustomerId, CompanyId
  - Relationships: Customer (1), Company (1), EntryDetails (many)

- **CostCenter**: Cost center hierarchy
  - Properties: CostCenterCode, CostCenterName, CostCenterNameAR, IsActive, ParentCostCenterId, CompanyId
  - Relationships: ParentCostCenter (1), SubCostCenters (many), Company (1), EntryDetails (many)

### Entity Relationship Diagram

```mermaid
erDiagram
    User ||--o{ UserRole : has
    User ||--o{ UserCompany : accesses
    User ||--o{ UserPermission : has
    User ||--o{ AuditLog : creates

    Role ||--o{ UserRole : assigned_to
    Role ||--o{ RolePermission : has

    Permission ||--o{ RolePermission : granted_to
    Permission ||--o{ UserPermission : assigned_to

    Company ||--o{ Company : "parent of"
    Company ||--o{ Project : owns
    Company ||--o{ ChartOfAccount : owns
    Company ||--o{ Customer : owns
    Company ||--o{ Supplier : owns
    Company ||--o{ UserCompany : grants_access

    ChartOfAccount ||--o{ ChartOfAccount : "parent of"
    ChartOfAccount ||--o{ EntryDetail : used_in

    GeneralJournal ||--o{ EntryDetail : contains

    EntryDetail }o--|| ChartOfAccount : debits_credits
    EntryDetail }o--|| CostCenter : allocated_to
    EntryDetail }o--|| Project : assigned_to

    Customer ||--o{ Project : sponsors
    Customer ||--o{ CustomerInvoice : billed_by

    Supplier ||--o{ SupplierInvoice : supplies_to

    Project ||--o{ EntryDetail : costs_tracked
    CostCenter ||--o{ EntryDetail : costs_allocated
```

## Security and Access Control

### Role-Based Access Control (RBAC)
- Users are assigned roles
- Roles have permissions
- Permissions are module-specific with CRUD operations
- Hierarchical company structure with access controls
- User permissions can be granted directly or through roles

### Audit System
- All critical operations are logged
- Audit logs track user actions, timestamps, and changes
- Security events monitoring

## Data Constraints and Business Rules

### Key Constraints
- Unique constraints on codes (Company TaxNumber, CustomerCode, etc.)
- Composite keys for junction tables (UserPermission: UserId + PermissionId)
- Foreign key relationships with appropriate delete behaviors
- Required fields for critical business data
- Hierarchical relationships (Company subsidiaries, Account chart hierarchy)

### Business Rules
- Companies can have subsidiaries but not circular references
- Journal entries must balance (total debit = total credit)
- Users must belong to at least one company
- Permissions are enforced at the UI level with guards

## Performance Considerations

### Indexing Strategy
- Unique indexes on code fields
- Composite indexes where needed
- Foreign key indexes for performance

### Data Partitioning
- Company-based data isolation
- Fiscal year considerations for large datasets

## Extensibility

### Module System
- Permissions are organized by modules
- New modules can be added with corresponding permissions
- Entity configurations are modular and extensible

### Multi-Company Architecture
- All major entities are company-scoped
- User access is controlled per company
- Reporting can be company-specific or consolidated

This architecture provides a solid foundation for enterprise accounting operations with scalability, security, and maintainability in mind.