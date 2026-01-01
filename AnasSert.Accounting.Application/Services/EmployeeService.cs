using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Application.Services
{
    public interface IEmployeeService : IGenericService<Employee, EmployeeDto, CreateEmployeeDto, UpdateEmployeeDto>
    {
        Task ProcessPayrollAsync(int employeeId, PayrollDto payrollDto, string processedBy);
        Task TerminateAsync(int id, string terminatedBy, string reason);
        Task SuspendAsync(int id, string suspendedBy, string reason);
        Task ReactivateAsync(int id, string reactivatedBy);
        Task PutOnLeaveAsync(int id, string putBy, DateTime startDate, DateTime endDate);
        Task<IReadOnlyList<PayrollDto>> GetPayrollHistoryAsync(int employeeId);
        Task<GeneralJournalDto> GeneratePayrollJournalAsync(int payrollId, string createdBy);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly IAsyncRepository<Employee> _repository;
        private readonly IAsyncRepository<Payroll> _payrollRepository;
        private readonly IAsyncRepository<GeneralJournal> _journalRepository;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepository;
        private readonly IGeneralJournalService _journalService;
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(
            IAsyncRepository<Employee> repository,
            IAsyncRepository<Payroll> payrollRepository,
            IAsyncRepository<GeneralJournal> journalRepository,
            IAsyncRepository<EntryDetail> entryDetailRepository,
            IGeneralJournalService journalService,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _payrollRepository = payrollRepository;
            _journalRepository = journalRepository;
            _entryDetailRepository = entryDetailRepository;
            _journalService = journalService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            var dtos = new List<EmployeeDto>();

            foreach (var entity in entities)
            {
                var dto = MapToDto(entity);
                dto.PayrollHistory = await GetPayrollHistoryAsync(entity.Id);
                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            var dto = MapToDto(entity);
            dto.PayrollHistory = await GetPayrollHistoryAsync(id);
            return dto;
        }

        private EmployeeDto MapToDto(Employee entity)
        {
            return new EmployeeDto
            {
                Id = entity.Id,
                EmployeeCode = entity.EmployeeCode,
                EmployeeNameAR = entity.EmployeeNameAR,
                EmployeeNameEN = entity.EmployeeNameEN,
                NationalId = entity.NationalId,
                Position = entity.Position,
                Department = entity.Department,
                BasicSalary = entity.BasicSalary,
                BankAccountNumber = entity.BankAccountNumber,
                CompanyId = entity.CompanyId,
                CostCenterId = entity.CostCenterId,
                Status = entity.Status,
                IsActive = entity.IsActive
            };
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto createDto, string createdBy)
        {
            var entity = new Employee
            {
                EmployeeCode = createDto.EmployeeCode,
                EmployeeNameAR = createDto.EmployeeNameAR,
                EmployeeNameEN = createDto.EmployeeNameEN,
                NationalId = createDto.NationalId,
                Position = createDto.Position,
                Department = createDto.Department,
                BasicSalary = createDto.BasicSalary,
                BankAccountNumber = createDto.BankAccountNumber,
                CompanyId = createDto.CompanyId,
                CostCenterId = createDto.CostCenterId,
                Status = EmployeeStatus.Active,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to create employee");
        }

        public async Task UpdateAsync(int id, UpdateEmployeeDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == EmployeeStatus.Active)
            {
                entity.EmployeeNameAR = updateDto.EmployeeNameAR;
                entity.EmployeeNameEN = updateDto.EmployeeNameEN;
                entity.Position = updateDto.Position;
                entity.Department = updateDto.Department;
                entity.BasicSalary = updateDto.BasicSalary;
                entity.BankAccountNumber = updateDto.BankAccountNumber;
                entity.CostCenterId = updateDto.CostCenterId;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status != EmployeeStatus.Active)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        public async Task ProcessPayrollAsync(int employeeId, PayrollDto payrollDto, string processedBy)
        {
            var employee = await _repository.GetByIdAsync(employeeId);
            if (employee == null || employee.Status != EmployeeStatus.Active) return;

            var payroll = new Payroll
            {
                EmployeeId = employeeId,
                PayrollDate = payrollDto.PayrollDate,
                BasicSalary = payrollDto.BasicSalary,
                Allowances = payrollDto.Allowances,
                Deductions = payrollDto.Deductions,
                NetSalary = payrollDto.NetSalary,
                PaymentMethod = payrollDto.PaymentMethod,
                PaymentStatus = PayrollPaymentStatus.Pending
            };

            await _payrollRepository.AddAsync(payroll);
        }

        public async Task TerminateAsync(int id, string terminatedBy, string reason)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.Status = EmployeeStatus.Terminated;
                entity.LastModifiedBy = terminatedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task SuspendAsync(int id, string suspendedBy, string reason)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == EmployeeStatus.Active)
            {
                entity.Status = EmployeeStatus.Suspended;
                entity.LastModifiedBy = suspendedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task ReactivateAsync(int id, string reactivatedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status != EmployeeStatus.Terminated)
            {
                entity.Status = EmployeeStatus.Active;
                entity.LastModifiedBy = reactivatedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task PutOnLeaveAsync(int id, string putBy, DateTime startDate, DateTime endDate)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == EmployeeStatus.Active)
            {
                entity.Status = EmployeeStatus.OnLeave;
                entity.LastModifiedBy = putBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task<IReadOnlyList<PayrollDto>> GetPayrollHistoryAsync(int employeeId)
        {
            var payrolls = await _payrollRepository.ListAllAsync();
            return payrolls
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.PayrollDate)
                .Select(p => new PayrollDto
                {
                    Id = p.Id,
                    EmployeeId = p.EmployeeId,
                    PayrollDate = p.PayrollDate,
                    BasicSalary = p.BasicSalary,
                    Allowances = p.Allowances,
                    Deductions = p.Deductions,
                    NetSalary = p.NetSalary,
                    PaymentMethod = p.PaymentMethod,
                    PaymentStatus = p.PaymentStatus
                })
                .ToList();
        }

        public async Task<GeneralJournalDto> GeneratePayrollJournalAsync(int payrollId, string createdBy)
        {
            var payroll = await _payrollRepository.GetByIdAsync(payrollId);
            if (payroll == null) throw new Exception("Payroll not found");

            var employee = await _repository.GetByIdAsync(payroll.EmployeeId);
            if (employee == null) throw new Exception("Employee not found");

            var createJournalDto = new CreateGeneralJournalDto
            {
                JournalNumber = $"PAY-{payroll.Id}",
                JournalDate = payroll.PayrollDate,
                CompanyId = employee.CompanyId,
                Description = $"راتب الموظف: {employee.EmployeeNameAR} - {payroll.PayrollDate:MMMM yyyy}",
                Type = JournalType.General,
                ReferenceNumber = $"PAY-{payroll.Id}",
                EntryDetails = new List<CreateEntryDetailDto>
                {
                    // Debit: Salary Expense
                    new CreateEntryDetailDto
                    {
                        AccountId = 5003, // Salary expense account
                        DebitAmount = payroll.NetSalary,
                        CreditAmount = 0,
                        Description = $"مدين مصروف الرواتب - {employee.EmployeeNameAR}"
                    },
                    // Credit: Cash/Bank or Salary Payable
                    new CreateEntryDetailDto
                    {
                        AccountId = 2101, // Salary payable account
                        DebitAmount = 0,
                        CreditAmount = payroll.NetSalary,
                        Description = $"دائن الرواتب المستحقة - {employee.EmployeeNameAR}"
                    }
                }
            };

            var journal = await _journalService.CreateAsync(createJournalDto, createdBy);

            // Link journal to payroll
            payroll.JournalId = journal.Id;
            await _payrollRepository.UpdateAsync(payroll);

            return journal;
        }
    }
}
