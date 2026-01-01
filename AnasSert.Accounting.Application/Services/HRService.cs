using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Application.Specifications;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AnasSert.Accounting.Application.Services
{
    public class HRService : IHRService, IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto>
    {
        private readonly IAsyncRepository<EmployeeAttendance> _attendanceRepository;
        private readonly IAsyncRepository<LeaveRequest> _leaveRequestRepository;
        private readonly IAsyncRepository<LeaveBalance> _leaveBalanceRepository;
        private readonly IAsyncRepository<PayrollComponent> _payrollComponentRepository;
        private readonly IAsyncRepository<Employee> _employeeRepository;
        private readonly ILogger<HRService> _logger;

        public HRService(
            IAsyncRepository<EmployeeAttendance> attendanceRepository,
            IAsyncRepository<LeaveRequest> leaveRequestRepository,
            IAsyncRepository<LeaveBalance> leaveBalanceRepository,
            IAsyncRepository<PayrollComponent> payrollComponentRepository,
            IAsyncRepository<Employee> employeeRepository,
            ILogger<HRService> logger)
        {
            _attendanceRepository = attendanceRepository;
            _leaveRequestRepository = leaveRequestRepository;
            _leaveBalanceRepository = leaveBalanceRepository;
            _payrollComponentRepository = payrollComponentRepository;
            _employeeRepository = employeeRepository;
            _logger = logger;
        }

        #region Employee Attendance Methods

        public async Task<IReadOnlyList<EmployeeAttendanceDto>> GetAllAttendancesAsync()
        {
            var attendances = await _attendanceRepository.ListAsync();
            return attendances.Select(MapToAttendanceDto).ToList();
        }

        public async Task<EmployeeAttendanceDto?> GetAttendanceByIdAsync(int id)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(id);
            return attendance != null ? MapToAttendanceDto(attendance) : null;
        }

        public async Task<IReadOnlyList<EmployeeAttendanceDto>> GetAttendancesByEmployeeAsync(int employeeId)
        {
            var spec = new AttendanceByEmployeeSpecification(employeeId);
            var attendances = await _attendanceRepository.ListAsync(spec);
            return attendances.Select(MapToAttendanceDto).ToList();
        }

        public async Task<IReadOnlyList<EmployeeAttendanceDto>> GetAttendancesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var attendances = await _attendanceRepository.ListAsync();
            var filteredAttendances = attendances
                .Where(a => a.AttendanceDate >= startDate && a.AttendanceDate <= endDate)
                .ToList();
            return filteredAttendances.Select(MapToAttendanceDto).ToList();
        }

        public async Task<IReadOnlyList<EmployeeAttendanceDto>> GetAttendanceReportAsync(
            int? employeeId, DateTime? startDate, DateTime? endDate)
        {
            var attendances = await _attendanceRepository.ListAsync();

            if (employeeId.HasValue)
                attendances = attendances.Where(a => a.EmployeeId == employeeId.Value).ToList();

            if (startDate.HasValue)
                attendances = attendances.Where(a => a.AttendanceDate >= startDate.Value).ToList();

            if (endDate.HasValue)
                attendances = attendances.Where(a => a.AttendanceDate <= endDate.Value).ToList();

            return attendances.Select(MapToAttendanceDto).ToList();
        }

        public async Task<EmployeeAttendanceDto> CreateAttendanceAsync(CreateEmployeeAttendanceDto dto)
        {
            var attendance = new EmployeeAttendance
            {
                EmployeeId = dto.EmployeeId,
                CheckInTime = dto.CheckInTime ?? DateTime.UtcNow,
                AttendanceType = dto.AttendanceType,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _attendanceRepository.AddAsync(attendance);
            return MapToAttendanceDto(attendance);
        }

        public async Task UpdateAttendanceAsync(int id, UpdateEmployeeAttendanceDto dto)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(id);
            if (attendance == null)
                throw new KeyNotFoundException($"Employee attendance with id {id} not found");

            if (dto.CheckOutTime.HasValue) attendance.CheckOutTime = dto.CheckOutTime;
            if (dto.WorkingHours.HasValue) attendance.WorkingHours = dto.WorkingHours.Value;
            if (!string.IsNullOrEmpty(dto.AttendanceType)) attendance.AttendanceType = dto.AttendanceType;
            if (!string.IsNullOrEmpty(dto.Notes)) attendance.Notes = dto.Notes;

            await _attendanceRepository.UpdateAsync(attendance);
        }

        public async Task DeleteAttendanceAsync(int id)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(id);
            if (attendance == null)
                throw new KeyNotFoundException($"Employee attendance with id {id} not found");

            await _attendanceRepository.DeleteAsync(attendance);
        }

        #endregion

        #region Leave Request Methods

        public async Task<IReadOnlyList<LeaveRequestDto>> GetAllLeaveRequestsAsync()
        {
            var leaveRequests = await _leaveRequestRepository.ListAsync();
            return leaveRequests.Select(MapToLeaveRequestDto).ToList();
        }

        public async Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(int id)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
            return leaveRequest != null ? MapToLeaveRequestDto(leaveRequest) : null;
        }

        public async Task<IReadOnlyList<LeaveRequestDto>> GetLeaveRequestsByEmployeeAsync(int employeeId)
        {
            var spec = new LeaveRequestsByEmployeeSpecification(employeeId);
            var leaveRequests = await _leaveRequestRepository.ListAsync(spec);
            return leaveRequests.Select(MapToLeaveRequestDto).ToList();
        }

        public async Task<IReadOnlyList<LeaveRequestDto>> GetPendingLeaveRequestsAsync()
        {
            var spec = new PendingLeaveRequestsSpecification();
            var leaveRequests = await _leaveRequestRepository.ListAsync(spec);
            return leaveRequests.Select(MapToLeaveRequestDto).ToList();
        }

        public async Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestDto dto)
        {
            var leaveRequest = new LeaveRequest
            {
                EmployeeId = dto.EmployeeId,
                LeaveType = dto.LeaveType,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                DaysRequested = dto.DaysRequested,
                Reason = dto.Reason,
                Status = LeaveStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _leaveRequestRepository.AddAsync(leaveRequest);
            return MapToLeaveRequestDto(leaveRequest);
        }

        public async Task ApproveLeaveRequestAsync(int id, ApproveLeaveRequestDto dto)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
            if (leaveRequest == null)
                throw new KeyNotFoundException($"Leave request with id {id} not found");

            leaveRequest.Status = LeaveStatus.Approved;
            leaveRequest.ApproverId = 1; // TODO: Get from current user
            leaveRequest.ApprovedDate = DateTime.UtcNow;
            leaveRequest.ApproverComments = dto.Comments;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);

            // Update leave balance
            await UpdateLeaveBalanceAsync(leaveRequest.EmployeeId, DateTime.UtcNow.Year,
                leaveRequest.LeaveType, leaveRequest.DaysRequested);
        }

        public async Task RejectLeaveRequestAsync(int id, RejectLeaveRequestDto dto)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
            if (leaveRequest == null)
                throw new KeyNotFoundException($"Leave request with id {id} not found");

            leaveRequest.Status = LeaveStatus.Rejected;
            leaveRequest.ApproverId = 1; // TODO: Get from current user
            leaveRequest.ApproverComments = dto.Comments;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);
        }

        public async Task<EmployeeAcknowledgeDto> AcknowledgeLeaveRequestAsync(int id, EmployeeAcknowledgeDto dto)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
            if (leaveRequest == null)
                throw new KeyNotFoundException($"Leave request with id {id} not found");

            leaveRequest.EmployeeAckDate = DateTime.UtcNow;
            leaveRequest.EmployeeComments = dto.EmployeeComments;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);

            return dto;
        }

        public async Task UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto dto)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
            if (leaveRequest == null)
                throw new KeyNotFoundException($"Leave request with id {id} not found");

            if (dto.LeaveType.HasValue) leaveRequest.LeaveType = dto.LeaveType.Value;
            if (dto.StartDate.HasValue) leaveRequest.StartDate = dto.StartDate.Value;
            if (dto.EndDate.HasValue) leaveRequest.EndDate = dto.EndDate.Value;
            if (dto.DaysRequested.HasValue) leaveRequest.DaysRequested = dto.DaysRequested.Value;
            if (dto.Reason != null) leaveRequest.Reason = dto.Reason;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);
        }

        public async Task DeleteLeaveRequestAsync(int id)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
            if (leaveRequest == null)
                throw new KeyNotFoundException($"Leave request with id {id} not found");

            await _leaveRequestRepository.DeleteAsync(leaveRequest);
        }

        #endregion

        #region Leave Balance Methods

        public async Task<IReadOnlyList<LeaveBalanceDto>> GetAllLeaveBalancesAsync()
        {
            var leaveBalances = await _leaveBalanceRepository.ListAsync();
            return leaveBalances.Select(MapToLeaveBalanceDto).ToList();
        }

        public async Task<IReadOnlyList<LeaveBalanceDto>> GetLeaveBalancesByEmployeeAsync(int employeeId)
        {
            var spec = new LeaveBalancesByEmployeeSpecification(employeeId);
            var leaveBalances = await _leaveBalanceRepository.ListAsync(spec);
            return leaveBalances.Select(MapToLeaveBalanceDto).ToList();
        }

        public async Task UpdateLeaveBalanceAsync(int employeeId, int year, LeaveType leaveType, decimal usedDays)
        {
            // Find specific balance for update
            var spec = new LeaveBalancesByEmployeeSpecification(employeeId);
            var balances = await _leaveBalanceRepository.ListAsync(spec);
            var balance = balances.FirstOrDefault(lb => lb.Year == year && lb.LeaveType == leaveType);

            var leaveBalance = balances.FirstOrDefault();

            if (leaveBalance == null)
            {
                leaveBalance = new LeaveBalance
                {
                    EmployeeId = employeeId,
                    Year = year,
                    LeaveType = leaveType,
                    EntitledDays = 30, // Default annual leave
                    UsedDays = usedDays,
                    RemainingDays = 30 - usedDays
                };
                await _leaveBalanceRepository.AddAsync(leaveBalance);
            }
            else
            {
                leaveBalance.UsedDays += usedDays;
                leaveBalance.RemainingDays -= usedDays;
                leaveBalance.LastUpdated = DateTime.UtcNow;
                await _leaveBalanceRepository.UpdateAsync(leaveBalance);
            }
        }

        #endregion

        #region Payroll Component Methods

        public async Task<IReadOnlyList<PayrollComponentDto>> GetAllPayrollComponentsAsync()
        {
            var components = await _payrollComponentRepository.ListAsync();
            return components.Select(MapToPayrollComponentDto).ToList();
        }

        public async Task<PayrollComponentDto?> GetPayrollComponentByIdAsync(int id)
        {
            var component = await _payrollComponentRepository.GetByIdAsync(id);
            return component != null ? MapToPayrollComponentDto(component) : null;
        }

        public async Task<PayrollComponentDto> CreatePayrollComponentAsync(CreatePayrollComponentDto dto)
        {
            var component = new PayrollComponent
            {
                ComponentCode = dto.ComponentCode,
                ComponentName = dto.ComponentName,
                ComponentNameAR = dto.ComponentNameAR,
                ComponentType = dto.ComponentType,
                CalculationType = dto.CalculationType,
                IsTaxable = dto.IsTaxable,
                IsMandatory = dto.IsMandatory,
                FixedAmount = dto.FixedAmount,
                Percentage = dto.Percentage,
                Formula = dto.Formula,
                BaseComponentCode = dto.BaseComponentCode,
                MinimumAmount = dto.MinimumAmount,
                MaximumAmount = dto.MaximumAmount,
                TaxRate = dto.TaxRate,
                IsSocialSecurityApplicable = dto.IsSocialSecurityApplicable,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _payrollComponentRepository.AddAsync(component);
            return MapToPayrollComponentDto(component);
        }

        public async Task UpdatePayrollComponentAsync(int id, UpdatePayrollComponentDto dto)
        {
            var component = await _payrollComponentRepository.GetByIdAsync(id);
            if (component == null)
                throw new KeyNotFoundException($"Payroll component with id {id} not found");

            if (!string.IsNullOrEmpty(dto.ComponentName)) component.ComponentName = dto.ComponentName;
            if (!string.IsNullOrEmpty(dto.ComponentNameAR)) component.ComponentNameAR = dto.ComponentNameAR;
            if (dto.ComponentType.HasValue) component.ComponentType = dto.ComponentType.Value;
            if (dto.CalculationType.HasValue) component.CalculationType = dto.CalculationType.Value;
            if (dto.IsTaxable.HasValue) component.IsTaxable = dto.IsTaxable.Value;
            if (dto.IsMandatory.HasValue) component.IsMandatory = dto.IsMandatory.Value;
            if (dto.IsActive.HasValue) component.IsActive = dto.IsActive.Value;
            if (dto.FixedAmount.HasValue) component.FixedAmount = dto.FixedAmount;
            if (dto.Percentage.HasValue) component.Percentage = dto.Percentage;
            if (!string.IsNullOrEmpty(dto.Formula)) component.Formula = dto.Formula;
            if (!string.IsNullOrEmpty(dto.BaseComponentCode)) component.BaseComponentCode = dto.BaseComponentCode;
            if (dto.MinimumAmount.HasValue) component.MinimumAmount = dto.MinimumAmount;
            if (dto.MaximumAmount.HasValue) component.MaximumAmount = dto.MaximumAmount;
            if (dto.TaxRate.HasValue) component.TaxRate = dto.TaxRate;
            if (dto.IsSocialSecurityApplicable.HasValue) component.IsSocialSecurityApplicable = dto.IsSocialSecurityApplicable.Value;

            await _payrollComponentRepository.UpdateAsync(component);
        }

        public async Task DeletePayrollComponentAsync(int id)
        {
            var component = await _payrollComponentRepository.GetByIdAsync(id);
            if (component == null)
                throw new KeyNotFoundException($"Payroll component with id {id} not found");

            await _payrollComponentRepository.DeleteAsync(component);
        }

        public async Task<IReadOnlyList<PayrollComponentDto>> GetActivePayrollComponentsAsync()
        {
            var components = await _payrollComponentRepository.ListAsync();
            var activeComponents = components.Where(c => c.IsActive).ToList();
            return activeComponents.Select(MapToPayrollComponentDto).ToList();
        }

        public async Task<IReadOnlyList<PayrollComponentDto>> GetPayrollComponentsByTypeAsync(string componentType)
        {
            var components = await _payrollComponentRepository.ListAsync();
            var filteredComponents = components.Where(c => c.ComponentType.ToString() == componentType).ToList();
            return filteredComponents.Select(MapToPayrollComponentDto).ToList();
        }

        #endregion

        #region Mapping Methods

        private static EmployeeAttendanceDto MapToAttendanceDto(EmployeeAttendance attendance)
        {
            var dto = new EmployeeAttendanceDto
            {
                Id = attendance.Id,
                EmployeeId = attendance.EmployeeId,
                CheckInTime = attendance.CheckInTime,
                CheckOutTime = attendance.CheckOutTime,
                WorkingHours = attendance.WorkingHours,
                AttendanceType = attendance.AttendanceType,
                Notes = attendance.Notes,
                AttendanceDate = attendance.AttendanceDate,
                CreatedAt = attendance.CreatedAt,
                CreatedBy = attendance.CreatedBy
            };

            // Manual property mapping for navigation and calculated properties
            if (attendance.Employee != null)
            {
                dto.EmployeeName = $"{attendance.Employee.FirstName} {attendance.Employee.LastName}";
            }

            dto.IsPresent = attendance.CheckOutTime.HasValue;
            dto.Duration = attendance.CheckOutTime.HasValue ?
                attendance.CheckOutTime.Value - attendance.CheckInTime : null;
            dto.IsLate = attendance.CheckInTime.TimeOfDay > new TimeSpan(9, 0, 0);
            dto.IsEarlyDeparture = attendance.CheckOutTime.HasValue &&
                attendance.CheckOutTime.Value.TimeOfDay < new TimeSpan(17, 0, 0);

            return dto;
        }

        private static LeaveRequestDto MapToLeaveRequestDto(LeaveRequest leaveRequest)
        {
            var dto = new LeaveRequestDto
            {
                Id = leaveRequest.Id,
                EmployeeId = leaveRequest.EmployeeId,
                LeaveType = leaveRequest.LeaveType,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                DaysRequested = leaveRequest.DaysRequested,
                Status = leaveRequest.Status,
                Reason = leaveRequest.Reason,
                ApproverComments = leaveRequest.ApproverComments,
                ApprovedDate = leaveRequest.ApprovedDate,
                ApproverId = leaveRequest.ApproverId,
                LeaveDuration = leaveRequest.LeaveDuration,
                IsApproved = leaveRequest.IsApproved,
                IsPending = leaveRequest.IsPending,
                CreatedAt = leaveRequest.CreatedAt,
                CreatedBy = leaveRequest.CreatedBy
            };

            // Manual property mapping for navigation properties
            if (leaveRequest.Employee != null)
            {
                dto.EmployeeName = $"{leaveRequest.Employee.FirstName} {leaveRequest.Employee.LastName}";
            }

            if (leaveRequest.Approver != null)
            {
                dto.ApproverName = $"{leaveRequest.Approver.FirstName} {leaveRequest.Approver.LastName}";
            }

            return dto;
        }

        private static LeaveBalanceDto MapToLeaveBalanceDto(LeaveBalance leaveBalance)
        {
            return new LeaveBalanceDto
            {
                EmployeeId = leaveBalance.EmployeeId,
                EmployeeName = leaveBalance.Employee?.FirstName + " " + leaveBalance.Employee?.LastName,
                Year = leaveBalance.Year,
                LeaveType = leaveBalance.LeaveType,
                EntitledDays = leaveBalance.EntitledDays,
                UsedDays = leaveBalance.UsedDays,
                RemainingDays = leaveBalance.RemainingDays,
                UtilizationRate = leaveBalance.UtilizationRate,
                IsExhausted = leaveBalance.IsExhausted
            };
        }

        private static PayrollComponentDto MapToPayrollComponentDto(PayrollComponent component)
        {
            return new PayrollComponentDto
            {
                Id = component.Id,
                ComponentCode = component.ComponentCode,
                ComponentName = component.ComponentName,
                ComponentNameAR = component.ComponentNameAR,
                ComponentType = component.ComponentType,
                CalculationType = component.CalculationType,
                IsTaxable = component.IsTaxable,
                IsMandatory = component.IsMandatory,
                IsActive = component.IsActive,
                FixedAmount = component.FixedAmount,
                Percentage = component.Percentage,
                Formula = component.Formula,
                BaseComponentCode = component.BaseComponentCode,
                MinimumAmount = component.MinimumAmount,
                MaximumAmount = component.MaximumAmount,
                TaxRate = component.TaxRate,
                IsSocialSecurityApplicable = component.IsSocialSecurityApplicable,
                CreatedAt = component.CreatedAt,
                CreatedBy = component.CreatedBy
            };
        }

        #endregion

        #region Placeholder Methods (To be implemented)

        public async Task<EmployeeAttendanceReportDto> GetEmployeeAttendanceReportAsync(int employeeId, int year, int month)
        {
            // TODO: Implement attendance report calculation
            throw new NotImplementedException("Attendance report calculation not yet implemented");
        }

        public async Task<PayrollCalculationResultDto> CalculatePayrollAsync(int employeeId, int payrollPeriodId)
        {
            // TODO: Implement payroll calculation - requires additional repositories
            throw new NotImplementedException("Payroll calculation requires additional repositories (PayrollEntry, PayrollPeriod)");
        }

        public async Task<IReadOnlyList<PayrollCalculationResultDto>> CalculatePayrollForPeriodAsync(int payrollPeriodId)
        {
            // TODO: Implement payroll calculation for period - requires additional repositories
            throw new NotImplementedException("Payroll calculation requires additional repositories (PayrollEntry, PayrollPeriod)");
        }

        public async Task<IReadOnlyList<PayrollEntryDto>> GetAllPayrollEntriesAsync()
        {
            // TODO: Implement - requires PayrollEntry repository
            throw new NotImplementedException("Requires PayrollEntry repository");
        }

        public async Task<IReadOnlyList<PayrollEntryDto>> GetPayrollEntriesByPeriodAsync(int payrollPeriodId)
        {
            // TODO: Implement - requires PayrollEntry repository
            throw new NotImplementedException("Requires PayrollEntry repository");
        }

        public async Task<PayrollEntryDto> CreatePayrollEntryAsync(CreatePayrollEntryDto dto)
        {
            // TODO: Implement - requires PayrollEntry repository
            throw new NotImplementedException("Requires PayrollEntry repository");
        }

        public async Task UpdatePayrollEntryAsync(int id, UpdatePayrollEntryDto dto)
        {
            // TODO: Implement - requires PayrollEntry repository
            throw new NotImplementedException("Requires PayrollEntry repository");
        }

        public async Task DeletePayrollEntryAsync(int id)
        {
            // TODO: Implement - requires PayrollEntry repository
            throw new NotImplementedException("Requires PayrollEntry repository");
        }

        public async Task<IReadOnlyList<PayrollPeriodDto>> GetAllPayrollPeriodsAsync()
        {
            // TODO: Implement - requires PayrollPeriod repository
            throw new NotImplementedException("Requires PayrollPeriod repository");
        }

        public async Task<PayrollPeriodDto?> GetPayrollPeriodByIdAsync(int id)
        {
            // TODO: Implement - requires PayrollPeriod repository
            throw new NotImplementedException("Requires PayrollPeriod repository");
        }

        public async Task<PayrollPeriodDto> CreatePayrollPeriodAsync(CreatePayrollPeriodDto dto)
        {
            // TODO: Implement - requires PayrollPeriod repository
            throw new NotImplementedException("Requires PayrollPeriod repository");
        }

        public async Task UpdatePayrollPeriodAsync(int id, UpdatePayrollPeriodDto dto)
        {
            // TODO: Implement - requires PayrollPeriod repository
            throw new NotImplementedException("Requires PayrollPeriod repository");
        }

        public async Task DeletePayrollPeriodAsync(int id)
        {
            // TODO: Implement - requires PayrollPeriod repository
            throw new NotImplementedException("Requires PayrollPeriod repository");
        }

        #endregion

        #region IGenericService<EmployeeAttendance> Implementation
        async Task<IReadOnlyList<EmployeeAttendanceDto>> IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto>.GetAllAsync()
        {
            return await GetAllAttendancesAsync();
        }

        async Task<EmployeeAttendanceDto?> IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto>.GetByIdAsync(int id)
        {
            return await GetAttendanceByIdAsync(id);
        }

        async Task<EmployeeAttendanceDto> IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto>.CreateAsync(CreateEmployeeAttendanceDto dto, string createdBy)
        {
            var result = await CreateAttendanceAsync(dto);
            return result;
        }

        async Task IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto>.UpdateAsync(int id, UpdateEmployeeAttendanceDto dto, string modifiedBy)
        {
            await UpdateAttendanceAsync(id, dto);
        }

        async Task IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto>.DeleteAsync(int id)
        {
            await DeleteAttendanceAsync(id);
        }
        #endregion
    }
}
