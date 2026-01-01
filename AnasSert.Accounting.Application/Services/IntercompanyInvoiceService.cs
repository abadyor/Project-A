using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IIntercompanyInvoiceService : IGenericService<IntercompanyInvoice, IntercompanyInvoiceDto, CreateIntercompanyInvoiceDto, UpdateIntercompanyInvoiceDto>
    {
    }

    public class IntercompanyInvoiceService(IAsyncRepository<IntercompanyInvoice> repository) : IIntercompanyInvoiceService
    {
        private readonly IAsyncRepository<IntercompanyInvoice> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<IntercompanyInvoiceDto> IGenericService<IntercompanyInvoice, IntercompanyInvoiceDto, CreateIntercompanyInvoiceDto, UpdateIntercompanyInvoiceDto>.CreateAsync(CreateIntercompanyInvoiceDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<IntercompanyInvoice, IntercompanyInvoiceDto, CreateIntercompanyInvoiceDto, UpdateIntercompanyInvoiceDto>.UpdateAsync(int id, UpdateIntercompanyInvoiceDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<IntercompanyInvoiceDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(MapToDto).ToList();
        }

        public async Task<IntercompanyInvoiceDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<IntercompanyInvoiceDto> CreateAsync(CreateIntercompanyInvoiceDto createDto, string createdBy)
        {
            var entity = new IntercompanyInvoice
            {
                InvoiceNumber = createDto.InvoiceNumber,
                FromCompanyId = createDto.FromCompanyId,
                ToCompanyId = createDto.ToCompanyId,
                InvoiceDate = createDto.InvoiceDate,
                DueDate = createDto.DueDate,
                TotalAmount = createDto.TotalAmount,
                Description = createDto.Description,
                InvoiceStatus = IntercompanyInvoiceStatus.Draft,
                ProjectId = createDto.ProjectId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task UpdateAsync(int id, UpdateIntercompanyInvoiceDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.InvoiceNumber = updateDto.InvoiceNumber;
                entity.FromCompanyId = updateDto.FromCompanyId;
                entity.ToCompanyId = updateDto.ToCompanyId;
                entity.InvoiceDate = updateDto.InvoiceDate;
                entity.DueDate = updateDto.DueDate;
                entity.TotalAmount = updateDto.TotalAmount;
                entity.Description = updateDto.Description;
                entity.InvoiceStatus = updateDto.InvoiceStatus;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                entity.ProjectId = updateDto.ProjectId;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        private IntercompanyInvoiceDto MapToDto(IntercompanyInvoice e)
        {
            return new IntercompanyInvoiceDto
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                FromCompanyId = e.FromCompanyId,
                ToCompanyId = e.ToCompanyId,
                InvoiceDate = e.InvoiceDate,
                DueDate = e.DueDate,
                TotalAmount = e.TotalAmount,
                Description = e.Description,
                InvoiceStatus = e.InvoiceStatus,
                JournalId = e.JournalId,
                ProjectId = e.ProjectId
            };
        }
    }
}
