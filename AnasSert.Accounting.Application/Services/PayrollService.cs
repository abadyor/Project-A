using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{

    public interface IPayrollService : IGenericService<Payroll, PayrollDto, CreatePayrollDto, UpdatePayrollDto>
    {
    }

    public class PayrollService(IAsyncRepository<Payroll> repository) : IPayrollService
    {
        private readonly IAsyncRepository<Payroll> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<PayrollDto> IGenericService<Payroll, PayrollDto, CreatePayrollDto, UpdatePayrollDto>.CreateAsync(CreatePayrollDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<Payroll, PayrollDto, CreatePayrollDto, UpdatePayrollDto>.UpdateAsync(int id, UpdatePayrollDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<PayrollDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(MapToDto).ToList();
        }

        public async Task<PayrollDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<PayrollDto> CreateAsync(CreatePayrollDto createDto, string createdBy)
        {
            var entity = new Payroll
            {
                EmployeeId = createDto.EmployeeId,
                PayrollPeriodId = createDto.PayrollPeriodId,
                PayrollDate = createDto.PayrollDate,
                BasicSalary = createDto.BasicSalary,
                Allowances = createDto.Allowances,
                Deductions = createDto.Deductions,
                NetSalary = createDto.NetSalary,
                PaymentMethod = createDto.PaymentMethod,
                PaymentStatus = createDto.PaymentStatus,
                JournalId = createDto.JournalId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task UpdateAsync(int id, UpdatePayrollDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.EmployeeId = updateDto.EmployeeId;
                entity.PayrollPeriodId = updateDto.PayrollPeriodId;
                entity.PayrollDate = updateDto.PayrollDate;
                entity.BasicSalary = updateDto.BasicSalary;
                entity.Allowances = updateDto.Allowances;
                entity.Deductions = updateDto.Deductions;
                entity.NetSalary = updateDto.NetSalary;
                entity.PaymentMethod = updateDto.PaymentMethod;
                entity.PaymentStatus = updateDto.PaymentStatus;
                entity.JournalId = updateDto.JournalId;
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

        private PayrollDto MapToDto(Payroll e)
        {
            return new PayrollDto
            {
                Id = e.Id,
                EmployeeId = e.EmployeeId,
                PayrollPeriodId = e.PayrollPeriodId,
                PayrollDate = e.PayrollDate,
                BasicSalary = e.BasicSalary,
                Allowances = e.Allowances,
                Deductions = e.Deductions,
                NetSalary = e.NetSalary,
                PaymentMethod = e.PaymentMethod,
                PaymentStatus = e.PaymentStatus,
                JournalId = e.JournalId
            };
        }
    }
}
