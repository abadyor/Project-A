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

        private EntryRelationshipDto Map(EntryRelationship e) => new() { Id = e.Id, SourceJournalId = e.SourceJournalId, SourceEntryDetailId = e.SourceEntryDetailId, TargetJournalId = e.TargetJournalId, TargetEntryDetailId = e.TargetEntryDetailId, RelationshipType = e.RelationshipType, Description = e.Description };
        private EntryRelationship MapBack(EntryRelationshipDto d) => new() { SourceJournalId = d.SourceJournalId, SourceEntryDetailId = d.SourceEntryDetailId, TargetJournalId = d.TargetJournalId, TargetEntryDetailId = d.TargetEntryDetailId, RelationshipType = d.RelationshipType, Description = d.Description };
        private void MapBackTo(EntryRelationship e, EntryRelationshipDto d) { e.SourceJournalId = d.SourceJournalId; e.SourceEntryDetailId = d.SourceEntryDetailId; e.TargetJournalId = d.TargetJournalId; e.TargetEntryDetailId = d.TargetEntryDetailId; e.RelationshipType = d.RelationshipType; e.Description = d.Description; }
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
                    Module = p.Module,
                    PermissionType = p.PermissionType,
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
}
