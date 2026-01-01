using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface ICompanyService : IGenericService<Company, CompanyDto, CreateCompanyDto, UpdateCompanyDto>
    {
    }

    public class CompanyService : ICompanyService
    {
        private readonly IAsyncRepository<Company> _repository;

        public CompanyService(IAsyncRepository<Company> repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<CompanyDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new CompanyDto
            {
                Id = e.Id,
                CompanyName = e.CompanyName,
                CompanyNameEN = e.CompanyNameEN,
                TaxNumber = e.TaxNumber,
                CommercialRegister = e.CommercialRegister,
                City = e.City,
                Address = e.Address,
                Phone = e.Phone,
                Email = e.Email,
                CurrencyCode = e.CurrencyCode,
                FiscalYearStart = e.FiscalYearStart,
                Type = e.Type,
                ParentCompanyId = e.ParentCompanyId,
                IsActive = e.IsActive
            }).ToList();
        }

        public async Task<CompanyDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;

            return new CompanyDto
            {
                Id = e.Id,
                CompanyName = e.CompanyName,
                CompanyNameEN = e.CompanyNameEN,
                TaxNumber = e.TaxNumber,
                CommercialRegister = e.CommercialRegister,
                City = e.City,
                Address = e.Address,
                Phone = e.Phone,
                Email = e.Email,
                CurrencyCode = e.CurrencyCode,
                FiscalYearStart = e.FiscalYearStart,
                Type = e.Type,
                ParentCompanyId = e.ParentCompanyId,
                IsActive = e.IsActive
            };
        }

        public async Task<CompanyDto> CreateAsync(CreateCompanyDto createDto, string createdBy)
        {
            var entity = new Company
            {
                CompanyName = createDto.CompanyName,
                CompanyNameEN = createDto.CompanyNameEN,
                TaxNumber = createDto.TaxNumber,
                CommercialRegister = createDto.CommercialRegister,
                City = createDto.City,
                Address = createDto.Address,
                Phone = createDto.Phone,
                Email = createDto.Email,
                CurrencyCode = createDto.CurrencyCode,
                FiscalYearStart = createDto.FiscalYearStart,
                Type = createDto.Type,
                ParentCompanyId = createDto.ParentCompanyId,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            return await GetByIdAsync(entity.Id) ?? new CompanyDto { Id = entity.Id, CompanyName = entity.CompanyName };
        }

        public async Task UpdateAsync(int id, UpdateCompanyDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.CompanyName = updateDto.CompanyName;
                entity.CompanyNameEN = updateDto.CompanyNameEN;
                entity.TaxNumber = updateDto.TaxNumber;
                entity.CommercialRegister = updateDto.CommercialRegister;
                entity.City = updateDto.City;
                entity.Address = updateDto.Address;
                entity.Phone = updateDto.Phone;
                entity.Email = updateDto.Email;
                entity.CurrencyCode = updateDto.CurrencyCode;
                entity.FiscalYearStart = updateDto.FiscalYearStart;
                entity.Type = updateDto.Type;
                entity.ParentCompanyId = updateDto.ParentCompanyId;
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
