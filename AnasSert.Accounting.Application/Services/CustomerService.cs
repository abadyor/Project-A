using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface ICustomerService : IGenericService<Customer, CustomerDto, CreateCustomerDto, UpdateCustomerDto>
    {
    }

    public class CustomerService(IAsyncRepository<Customer> repository) : ICustomerService
    {
        private readonly IAsyncRepository<Customer> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<CustomerDto> IGenericService<Customer, CustomerDto, CreateCustomerDto, UpdateCustomerDto>.CreateAsync(CreateCustomerDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<Customer, CustomerDto, CreateCustomerDto, UpdateCustomerDto>.UpdateAsync(int id, UpdateCustomerDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new CustomerDto
            {
                Id = e.Id,
                CustomerCode = e.CustomerCode,
                CustomerName = e.CustomerName,
                CustomerType = e.CustomerType,
                TaxNumber = e.TaxNumber,
                City = e.City,
                Phone = e.Phone,
                CompanyId = e.CompanyId,
                CreditLimit = e.CreditLimit,
                CurrentBalance = e.CurrentBalance,
                IsActive = e.IsActive
            }).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;

            return new CustomerDto
            {
                Id = e.Id,
                CustomerCode = e.CustomerCode,
                CustomerName = e.CustomerName,
                CustomerType = e.CustomerType,
                TaxNumber = e.TaxNumber,
                City = e.City,
                Phone = e.Phone,
                CompanyId = e.CompanyId,
                CreditLimit = e.CreditLimit,
                CurrentBalance = e.CurrentBalance,
                IsActive = e.IsActive
            };
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto createDto, string createdBy)
        {
            var entity = new Customer
            {
                CustomerCode = createDto.CustomerCode,
                CustomerName = createDto.CustomerName,
                CustomerType = createDto.CustomerType,
                TaxNumber = createDto.TaxNumber,
                City = createDto.City,
                Phone = createDto.Phone,
                CompanyId = createDto.CompanyId,
                CreditLimit = createDto.CreditLimit,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return new CustomerDto
            {
                Id = entity.Id,
                CustomerCode = entity.CustomerCode,
                CustomerName = entity.CustomerName
            };
        }

        public async Task UpdateAsync(int id, UpdateCustomerDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.CustomerCode = updateDto.CustomerCode;
                entity.CustomerName = updateDto.CustomerName;
                entity.CustomerType = updateDto.CustomerType;
                entity.TaxNumber = updateDto.TaxNumber;
                entity.City = updateDto.City;
                entity.Phone = updateDto.Phone;
                entity.CompanyId = updateDto.CompanyId;
                entity.CreditLimit = updateDto.CreditLimit;
                entity.IsActive = updateDto.IsActive;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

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
    }
}
