using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace AnasSert.Accounting.Application.Services
{
    public interface IEntryRelationshipService : IGenericService<EntryRelationship, EntryRelationshipDto, EntryRelationshipDto, EntryRelationshipDto> { }
    public interface IInvoiceTaxService : IGenericService<InvoiceTax, InvoiceTaxDto, InvoiceTaxDto, InvoiceTaxDto> { }
    public interface ICostAllocationDetailService : IGenericService<CostAllocationDetail, CostAllocationDetailDto, CostAllocationDetailDto, CostAllocationDetailDto> { }

    public interface IUserService : IGenericService<User, UserDto, CreateUserDto, UpdateUserDto> { }

    public class EntryRelationshipService(IAsyncRepository<EntryRelationship> repository) : IEntryRelationshipService
    {
        private readonly IAsyncRepository<EntryRelationship> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<EntryRelationshipDto> IGenericService<EntryRelationship, EntryRelationshipDto, EntryRelationshipDto, EntryRelationshipDto>.CreateAsync(EntryRelationshipDto createDto, string createdBy)
        {
            return await CreateAsync(createDto);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<EntryRelationship, EntryRelationshipDto, EntryRelationshipDto, EntryRelationshipDto>.UpdateAsync(int id, EntryRelationshipDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto);
        }

        public async Task<IReadOnlyList<EntryRelationshipDto>> GetAllAsync() { var e = await _repository.ListAllAsync(); return e.Select(Map).ToList(); }
        public async Task<EntryRelationshipDto?> GetByIdAsync(int id) { var e = await _repository.GetByIdAsync(id); return e == null ? null : Map(e); }
        public async Task<EntryRelationshipDto> CreateAsync(EntryRelationshipDto d) { var e = MapBack(d); await _repository.AddAsync(e); return Map(e); }
        public async Task UpdateAsync(int id, EntryRelationshipDto d) { var e = await _repository.GetByIdAsync(id); if (e != null) { MapBackTo(e, d); await _repository.UpdateAsync(e); } }
        public async Task DeleteAsync(int id) { var e = await _repository.GetByIdAsync(id); if (e != null) await _repository.DeleteAsync(e); }

        private EntryRelationshipDto Map(EntryRelationship e) => new() { Id = e.Id, SourceJournalId = e.SourceJournalId, SourceEntryDetailId = e.SourceEntryDetailId, TargetJournalId = e.TargetJournalId, TargetEntryDetailId = e.TargetEntryDetailId, RelationshipType = e.RelationshipType.ToString(), Description = e.Description };
        private EntryRelationship MapBack(EntryRelationshipDto d) => new() { SourceJournalId = (int)d.SourceJournalId!, SourceEntryDetailId = (int)d.SourceEntryDetailId!, TargetJournalId = (int)d.TargetJournalId!, TargetEntryDetailId = (int)d.TargetEntryDetailId!, RelationshipType = (RelationshipType)Enum.Parse(typeof(RelationshipType), d.RelationshipType), Description = d.Description };
        private void MapBackTo(EntryRelationship e, EntryRelationshipDto d) { e.SourceJournalId = (int)d.SourceJournalId!; e.SourceEntryDetailId = (int)d.SourceEntryDetailId!; e.TargetJournalId = (int)d.TargetJournalId!; e.TargetEntryDetailId = (int)d.TargetEntryDetailId!; e.RelationshipType = (RelationshipType)Enum.Parse(typeof(RelationshipType), d.RelationshipType); e.Description = d.Description; }
    }

    public class InvoiceTaxService(IAsyncRepository<InvoiceTax> repository) : IInvoiceTaxService
    {
        private readonly IAsyncRepository<InvoiceTax> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<InvoiceTaxDto> IGenericService<InvoiceTax, InvoiceTaxDto, InvoiceTaxDto, InvoiceTaxDto>.CreateAsync(InvoiceTaxDto createDto, string createdBy)
        {
            return await CreateAsync(createDto);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<InvoiceTax, InvoiceTaxDto, InvoiceTaxDto, InvoiceTaxDto>.UpdateAsync(int id, InvoiceTaxDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto);
        }

        public async Task<IReadOnlyList<InvoiceTaxDto>> GetAllAsync() { var e = await _repository.ListAllAsync(); return e.Select(Map).ToList(); }
        public async Task<InvoiceTaxDto?> GetByIdAsync(int id) { var e = await _repository.GetByIdAsync(id); return e == null ? null : Map(e); }
        public async Task<InvoiceTaxDto> CreateAsync(InvoiceTaxDto d) { var e = MapBack(d); await _repository.AddAsync(e); return Map(e); }
        public async Task UpdateAsync(int id, InvoiceTaxDto d) { var e = await _repository.GetByIdAsync(id); if (e != null) { MapBackTo(e, d); await _repository.UpdateAsync(e); } }
        public async Task DeleteAsync(int id) { var e = await _repository.GetByIdAsync(id); if (e != null) await _repository.DeleteAsync(e); }

        private InvoiceTaxDto Map(InvoiceTax e) => new() { Id = e.Id, InvoiceId = e.InvoiceId, IntercompanyInvoiceId = e.IntercompanyInvoiceId, TaxRateId = e.TaxRateId, TaxableAmount = e.TaxableAmount, TaxAmount = e.TaxAmount };
        private InvoiceTax MapBack(InvoiceTaxDto d) => new() { InvoiceId = d.InvoiceId, IntercompanyInvoiceId = d.IntercompanyInvoiceId, TaxRateId = d.TaxRateId, TaxableAmount = d.TaxableAmount, TaxAmount = d.TaxAmount };
        private void MapBackTo(InvoiceTax e, InvoiceTaxDto d) { e.InvoiceId = d.InvoiceId; e.IntercompanyInvoiceId = d.IntercompanyInvoiceId; e.TaxRateId = d.TaxRateId; e.TaxableAmount = d.TaxableAmount; e.TaxAmount = d.TaxAmount; }
    }

    public class CostAllocationDetailService(IAsyncRepository<CostAllocationDetail> repository) : ICostAllocationDetailService
    {
        private readonly IAsyncRepository<CostAllocationDetail> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<CostAllocationDetailDto> IGenericService<CostAllocationDetail, CostAllocationDetailDto, CostAllocationDetailDto, CostAllocationDetailDto>.CreateAsync(CostAllocationDetailDto createDto, string createdBy)
        {
            return await CreateAsync(createDto);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<CostAllocationDetail, CostAllocationDetailDto, CostAllocationDetailDto, CostAllocationDetailDto>.UpdateAsync(int id, CostAllocationDetailDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto);
        }

        public async Task<IReadOnlyList<CostAllocationDetailDto>> GetAllAsync() { var e = await _repository.ListAllAsync(); return e.Select(Map).ToList(); }
        public async Task<CostAllocationDetailDto?> GetByIdAsync(int id) { var e = await _repository.GetByIdAsync(id); return e == null ? null : Map(e); }
        public async Task<CostAllocationDetailDto> CreateAsync(CostAllocationDetailDto d) { var e = MapBack(d); await _repository.AddAsync(e); return Map(e); }
        public async Task UpdateAsync(int id, CostAllocationDetailDto d) { var e = await _repository.GetByIdAsync(id); if (e != null) { MapBackTo(e, d); await _repository.UpdateAsync(e); } }
        public async Task DeleteAsync(int id) { var e = await _repository.GetByIdAsync(id); if (e != null) await _repository.DeleteAsync(e); }

        private CostAllocationDetailDto Map(CostAllocationDetail e) => new() { Id = e.Id, AllocationId = e.AllocationId, TargetCompanyId = e.TargetCompanyId, ProjectId = e.ProjectId, CostCenterId = e.CostCenterId, AllocationPercentage = e.AllocationPercentage, AllocationAmount = e.AllocationAmount, Description = e.Description };
        private CostAllocationDetail MapBack(CostAllocationDetailDto d) => new() { AllocationId = d.AllocationId, TargetCompanyId = d.TargetCompanyId, ProjectId = d.ProjectId, CostCenterId = d.CostCenterId, AllocationPercentage = d.AllocationPercentage, AllocationAmount = d.AllocationAmount, Description = d.Description };
        private void MapBackTo(CostAllocationDetail e, CostAllocationDetailDto d) { e.AllocationId = d.AllocationId; e.TargetCompanyId = d.TargetCompanyId; e.ProjectId = d.ProjectId; e.CostCenterId = d.CostCenterId; e.AllocationPercentage = d.AllocationPercentage; e.AllocationAmount = d.AllocationAmount; e.Description = d.Description; }
    }



    public interface IRoleService : IGenericService<Role, RoleDto, CreateRoleDto, UpdateRoleDto> { }

    public class RoleService(
        IAsyncRepository<Role> roleRepository,
        IAsyncRepository<Permission> permissionRepository,
        IAsyncRepository<RolePermission> rolePermissionRepository) : IRoleService
    {
        private readonly IAsyncRepository<Role> _roleRepository = roleRepository;
        private readonly IAsyncRepository<Permission> _permissionRepository = permissionRepository;
        private readonly IAsyncRepository<RolePermission> _rolePermissionRepository = rolePermissionRepository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<RoleDto> IGenericService<Role, RoleDto, CreateRoleDto, UpdateRoleDto>.CreateAsync(CreateRoleDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<Role, RoleDto, CreateRoleDto, UpdateRoleDto>.UpdateAsync(int id, UpdateRoleDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepository.ListAllAsync();
            var roleDtos = new List<RoleDto>();

            foreach (var role in roles)
            {
                var permissions = await GetRolePermissionsAsync(role.Id);
                var roleDto = Map(role);
                roleDto.Permissions = permissions;
                roleDtos.Add(roleDto);
            }

            return roleDtos;
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return null;

            var permissions = await GetRolePermissionsAsync(id);
            var roleDto = Map(role);
            roleDto.Permissions = permissions;

            return roleDto;
        }

        public async Task<RoleDto> CreateAsync(CreateRoleDto createDto, string createdBy)
        {
            var role = MapBack(createDto);
            role.CreatedBy = createdBy;
            role.CreatedAt = DateTime.UtcNow;
            await _roleRepository.AddAsync(role);

            // Add permissions if provided
            if (createDto.PermissionIds.Any())
            {
                foreach (var permissionId in createDto.PermissionIds)
                {
                    var rolePermission = new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = permissionId
                    };
                    await _rolePermissionRepository.AddAsync(rolePermission);
                }
            }

            var permissions = await GetRolePermissionsAsync(role.Id);
            var roleDto = Map(role);
            roleDto.Permissions = permissions;

            return roleDto;
        }

        public async Task UpdateAsync(int id, UpdateRoleDto updateDto, string modifiedBy)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return;

            MapBackTo(role, updateDto);
            role.LastModifiedBy = modifiedBy;
            role.LastModifiedAt = DateTime.UtcNow;
            await _roleRepository.UpdateAsync(role);

            // Update permissions - remove existing and add new ones
            var existingPermissions = await _rolePermissionRepository.ListAllAsync();
            var rolePermissionsToDelete = existingPermissions.Where(rp => rp.RoleId == id).ToList();

            foreach (var rp in rolePermissionsToDelete)
            {
                await _rolePermissionRepository.DeleteAsync(rp);
            }

            if (updateDto.PermissionIds.Any())
            {
                foreach (var permissionId in updateDto.PermissionIds)
                {
                    var rolePermission = new RolePermission
                    {
                        RoleId = id,
                        PermissionId = permissionId
                    };
                    await _rolePermissionRepository.AddAsync(rolePermission);
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            // First delete role permissions
            var existingPermissions = await _rolePermissionRepository.ListAllAsync();
            var rolePermissionsToDelete = existingPermissions.Where(rp => rp.RoleId == id).ToList();

            foreach (var rp in rolePermissionsToDelete)
            {
                await _rolePermissionRepository.DeleteAsync(rp);
            }

            // Then delete the role
            var role = await _roleRepository.GetByIdAsync(id);
            if (role != null)
            {
                await _roleRepository.DeleteAsync(role);
            }
        }

        private async Task<List<PermissionDto>> GetRolePermissionsAsync(int roleId)
        {
            var rolePermissions = await _rolePermissionRepository.ListAllAsync();
            var permissionIds = rolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId)
                .ToList();

            if (!permissionIds.Any())
                return new List<PermissionDto>();

            var permissions = await _permissionRepository.ListAllAsync();
            return permissions
                .Where(p => permissionIds.Contains(p.Id))
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    PermissionName = p.PermissionName,
                    Description = p.Description,
                    Module = p.Module.ToString(),
                    PermissionType = p.PermissionType.ToString(),
                    Resource = p.Resource
                })
                .ToList();
        }

        private RoleDto Map(Role e) => new()
        {
            Id = e.Id,
            RoleName = e.RoleName,
            Description = e.Description,
            IsSystemRole = e.IsSystemRole
        };

        private Role MapBack(CreateRoleDto d) => new()
        {
            RoleName = d.RoleName,
            Description = d.Description,
            IsSystemRole = false // New roles are not system roles by default
        };

        private void MapBackTo(Role e, UpdateRoleDto d)
        {
            e.RoleName = d.RoleName;
            e.Description = d.Description;
        }
    }

    public class UserService(
        IAsyncRepository<User> userRepository,
        IAsyncRepository<UserRole> userRoleRepository,
        IAsyncRepository<UserCompany> userCompanyRepository,
        IAsyncRepository<UserPermission> userPermissionRepository,
        IAsyncRepository<RolePermission> rolePermissionRepository,
        IAsyncRepository<Role> roleRepository,
        IAsyncRepository<Permission> permissionRepository) : IUserService
    {
        private readonly IAsyncRepository<User> _userRepository = userRepository;
        private readonly IAsyncRepository<UserRole> _userRoleRepository = userRoleRepository;
        private readonly IAsyncRepository<UserCompany> _userCompanyRepository = userCompanyRepository;
        private readonly IAsyncRepository<UserPermission> _userPermissionRepository = userPermissionRepository;
        private readonly IAsyncRepository<RolePermission> _rolePermissionRepository = rolePermissionRepository;
        private readonly IAsyncRepository<Role> _roleRepository = roleRepository;
        private readonly IAsyncRepository<Permission> _permissionRepository = permissionRepository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<UserDto> IGenericService<User, UserDto, CreateUserDto, UpdateUserDto>.CreateAsync(CreateUserDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        async Task IGenericService<User, UserDto, CreateUserDto, UpdateUserDto>.UpdateAsync(int id, UpdateUserDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.ListAllAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await GetUserRolesAsync(user.Id);
                var permissions = await GetUserPermissionsAsync(user.Id);
                var companyIds = await GetUserCompaniesAsync(user.Id);
                var userDto = Map(user);
                userDto.Roles = roles;
                userDto.Permissions = permissions;
                userDto.CompanyIds = companyIds;
                userDtos.Add(userDto);
            }

            return userDtos;
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            var roles = await GetUserRolesAsync(id);
            var permissions = await GetUserPermissionsAsync(id);
            var companyIds = await GetUserCompaniesAsync(id);
            var userDto = Map(user);
            userDto.Roles = roles;
            userDto.Permissions = permissions;
            userDto.CompanyIds = companyIds;

            return userDto;
        }

        public async Task<UserDto> CreateAsync(CreateUserDto createDto, string createdBy)
        {
            var user = MapBack(createDto);
            user.CreatedBy = createdBy;
            user.CreatedAt = DateTime.UtcNow;
            await _userRepository.AddAsync(user);

            // Add roles if provided
            if (createDto.RoleIds.Any())
            {
                foreach (var roleId in createDto.RoleIds)
                {
                    var userRole = new UserRole
                    {
                        UserId = user.Id,
                        RoleId = roleId,
                        IsActive = true
                    };
                    await _userRoleRepository.AddAsync(userRole);
                }

                // Add role permissions to user permissions
                var rolePermissions = await _rolePermissionRepository.ListAllAsync();
                var permissionIdsFromRoles = rolePermissions
                    .Where(rp => createDto.RoleIds.Contains(rp.RoleId))
                    .Select(rp => rp.PermissionId)
                    .Distinct()
                    .ToList();

                foreach (var permissionId in permissionIdsFromRoles)
                {
                    var userPermission = new UserPermission
                    {
                        UserId = user.Id,
                        PermissionId = permissionId
                    };
                    await _userPermissionRepository.AddAsync(userPermission);
                }
            }

            // Add companies if provided
            if (createDto.CompanyIds.Any())
            {
                foreach (var companyId in createDto.CompanyIds)
                {
                    var userCompany = new UserCompany
                    {
                        UserId = user.Id,
                        CompanyId = companyId,
                        IsActive = true
                    };
                    await _userCompanyRepository.AddAsync(userCompany);
                }
            }

            // Add additional permissions if provided (beyond role permissions)
            if (createDto.PermissionIds.Any())
            {
                foreach (var permissionId in createDto.PermissionIds)
                {
                    // Check if this permission is already added from roles
                    var existingPermission = (await _userPermissionRepository.ListAllAsync())
                        .FirstOrDefault(up => up.UserId == user.Id && up.PermissionId == permissionId);

                    if (existingPermission == null)
                    {
                        var userPermission = new UserPermission
                        {
                            UserId = user.Id,
                            PermissionId = permissionId
                        };
                        await _userPermissionRepository.AddAsync(userPermission);
                    }
                }
            }

            var roles = await GetUserRolesAsync(user.Id);
            var permissions = await GetUserPermissionsAsync(user.Id);
            var companyIds = await GetUserCompaniesAsync(user.Id);
            var userDto = Map(user);
            userDto.Roles = roles;
            userDto.Permissions = permissions;
            userDto.CompanyIds = companyIds;

            return userDto;
        }

        public async Task UpdateAsync(int id, UpdateUserDto updateDto, string modifiedBy)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return;

            MapBackTo(user, updateDto);
            user.LastModifiedBy = modifiedBy;
            user.LastModifiedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            // Update roles - remove existing and add new ones
            var existingRoles = await _userRoleRepository.ListAllAsync();
            var userRolesToDelete = existingRoles.Where(ur => ur.UserId == id).ToList();

            foreach (var ur in userRolesToDelete)
            {
                await _userRoleRepository.DeleteAsync(ur);
            }

            if (updateDto.RoleIds.Any())
            {
                foreach (var roleId in updateDto.RoleIds)
                {
                    var userRole = new UserRole
                    {
                        UserId = id,
                        RoleId = roleId,
                        IsActive = true
                    };
                    await _userRoleRepository.AddAsync(userRole);
                }

                // Add role permissions to user permissions
                var rolePermissions = await _rolePermissionRepository.ListAllAsync();
                var permissionIdsFromRoles = rolePermissions
                    .Where(rp => updateDto.RoleIds.Contains(rp.RoleId))
                    .Select(rp => rp.PermissionId)
                    .Distinct()
                    .ToList();

                foreach (var permissionId in permissionIdsFromRoles)
                {
                    // Check if this permission is already assigned
                    var existingPermission = (await _userPermissionRepository.ListAllAsync())
                        .FirstOrDefault(up => up.UserId == id && up.PermissionId == permissionId);

                    if (existingPermission == null)
                    {
                        var userPermission = new UserPermission
                        {
                            UserId = id,
                            PermissionId = permissionId
                        };
                        await _userPermissionRepository.AddAsync(userPermission);
                    }
                }
            }

            // Update companies - remove existing and add new ones
            var existingCompanies = await _userCompanyRepository.ListAllAsync();
            var userCompaniesToDelete = existingCompanies.Where(uc => uc.UserId == id).ToList();

            foreach (var uc in userCompaniesToDelete)
            {
                await _userCompanyRepository.DeleteAsync(uc);
            }

            if (updateDto.CompanyIds.Any())
            {
                foreach (var companyId in updateDto.CompanyIds)
                {
                    var userCompany = new UserCompany
                    {
                        UserId = id,
                        CompanyId = companyId,
                        IsActive = true
                    };
                    await _userCompanyRepository.AddAsync(userCompany);
                }
            }

            // Update permissions - remove permissions that are no longer assigned
            var existingPermissions = await _userPermissionRepository.ListAllAsync();
            var currentUserPermissions = existingPermissions.Where(up => up.UserId == id).ToList();

            // Get permissions from current roles
            var allRolePermissions = await _rolePermissionRepository.ListAllAsync();
            var permissionIdsFromCurrentRoles = updateDto.RoleIds.Any()
                ? allRolePermissions
                    .Where(rp => updateDto.RoleIds.Contains(rp.RoleId))
                    .Select(rp => rp.PermissionId)
                    .Distinct()
                    .ToList()
                : new List<int>();

            // Combine role permissions with directly assigned permissions
            var permissionsToKeep = permissionIdsFromCurrentRoles.Union(updateDto.PermissionIds).ToList();

            // Remove permissions that are no longer assigned
            var permissionsToDelete = currentUserPermissions
                .Where(up => !permissionsToKeep.Contains(up.PermissionId))
                .ToList();

            foreach (var up in permissionsToDelete)
            {
                await _userPermissionRepository.DeleteAsync(up);
            }

            // Add new direct permissions (role permissions are already added above)
            foreach (var permissionId in updateDto.PermissionIds)
            {
                if (!currentUserPermissions.Any(up => up.PermissionId == permissionId))
                {
                    var userPermission = new UserPermission
                    {
                        UserId = id,
                        PermissionId = permissionId
                    };
                    await _userPermissionRepository.AddAsync(userPermission);
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            // First delete user roles and companies
            var existingRoles = await _userRoleRepository.ListAllAsync();
            var userRolesToDelete = existingRoles.Where(ur => ur.UserId == id).ToList();

            foreach (var ur in userRolesToDelete)
            {
                await _userRoleRepository.DeleteAsync(ur);
            }

            var existingCompanies = await _userCompanyRepository.ListAllAsync();
            var userCompaniesToDelete = existingCompanies.Where(uc => uc.UserId == id).ToList();

            foreach (var uc in userCompaniesToDelete)
            {
                await _userCompanyRepository.DeleteAsync(uc);
            }

            // Delete permissions
            var existingPermissions = await _userPermissionRepository.ListAllAsync();
            var userPermissionsToDelete = existingPermissions.Where(up => up.UserId == id).ToList();

            foreach (var up in userPermissionsToDelete)
            {
                await _userPermissionRepository.DeleteAsync(up);
            }

            // Then delete the user
            var user = await _userRepository.GetByIdAsync(id);
            if (user != null)
            {
                await _userRepository.DeleteAsync(user);
            }
        }

        private async Task<List<RoleDto>> GetUserRolesAsync(int userId)
        {
            var userRoles = await _userRoleRepository.ListAllAsync();
            var roleIds = userRoles
                .Where(ur => ur.UserId == userId && ur.IsActive)
                .Select(ur => ur.RoleId)
                .ToList();

            if (!roleIds.Any())
                return new List<RoleDto>();

            var roles = await _roleRepository.ListAllAsync();
            return roles
                .Where(r => roleIds.Contains(r.Id))
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    RoleName = r.RoleName,
                    Description = r.Description,
                    IsSystemRole = r.IsSystemRole
                })
                .ToList();
        }

        private async Task<List<int>> GetUserCompaniesAsync(int userId)
        {
            var userCompanies = await _userCompanyRepository.ListAllAsync();
            return userCompanies
                .Where(uc => uc.UserId == userId && uc.IsActive)
                .Select(uc => uc.CompanyId)
                .ToList();
        }

        private async Task<List<PermissionDto>> GetUserPermissionsAsync(int userId)
        {
            var userPermissions = await _userPermissionRepository.ListAllAsync();
            var permissionIds = userPermissions
                .Where(up => up.UserId == userId)
                .Select(up => up.PermissionId)
                .ToList();

            if (!permissionIds.Any())
                return new List<PermissionDto>();

            var permissions = await _permissionRepository.ListAllAsync();
            return permissions
                .Where(p => permissionIds.Contains(p.Id))
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    PermissionName = p.PermissionName,
                    Description = p.Description,
                    Module = p.Module.ToString(),
                    PermissionType = p.PermissionType.ToString(),
                    Resource = p.Resource
                })
                .ToList();
        }

        private UserDto Map(User e) => new()
        {
            Id = e.Id,
            Username = e.Username,
            Email = e.Email,
            FirstName = e.FirstName,
            LastName = e.LastName,
            PhoneNumber = e.PhoneNumber,
            IsActive = e.IsActive,
            LastLoginDate = e.LastLoginDate
        };

        private User MapBack(CreateUserDto d) => new()
        {
            Username = d.Username,
            Email = d.Email,
            PasswordHash = HashPassword(d.Password), // Simple hash for now
            FirstName = d.FirstName,
            LastName = d.LastName,
            PhoneNumber = d.PhoneNumber,
            IsActive = true
        };

        private void MapBackTo(User e, UpdateUserDto d)
        {
            e.Email = d.Email;
            e.FirstName = d.FirstName;
            e.LastName = d.LastName;
            e.PhoneNumber = d.PhoneNumber;
            e.IsActive = d.IsActive;
        }

        private string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
