import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// --- Types ---
export const PayrollPaymentStatus = {
    Unpaid: 0,
    Paid: 1,
    Partial: 2,
    Cancelled: 3
} as const;
export type PayrollPaymentStatusNum = typeof PayrollPaymentStatus[keyof typeof PayrollPaymentStatus];

export interface Employee extends BaseEntity {
    employeeCode: string;
    employeeNameAR: string;
    employeeNameEN?: string;
    nationalId: string;
    position?: string;
    department?: string;
    basicSalary: number;
    bankAccountNumber?: string;
    companyId: number;
    costCenterId?: number;
    isActive: boolean;
}

export interface CreateEmployeeDto {
    employeeCode: string;
    employeeNameAR: string;
    employeeNameEN?: string;
    nationalId: string;
    position?: string;
    department?: string;
    basicSalary: number;
    bankAccountNumber?: string;
    companyId: number;
    costCenterId?: number;
}

export interface UpdateEmployeeDto extends CreateEmployeeDto {
    id: number;
    isActive: boolean;
}

export interface Payroll extends BaseEntity {
    employeeId: number;
    employeeName?: string;
    payrollDate: string;
    basicSalary: number;
    allowances: number;
    deductions: number;
    netSalary: number;
    paymentMethod?: string;
    paymentStatus: PayrollPaymentStatusNum;
    journalId?: number;
}

export interface CreatePayrollDto {
    employeeId: number;
    payrollDate: string;
    basicSalary: number;
    allowances: number;
    deductions: number;
    netSalary: number;
    paymentMethod?: string;
    paymentStatus: PayrollPaymentStatusNum;
    journalId?: number;
}

// Employee Attendance Interfaces
export interface EmployeeAttendanceDto {
    id: number;
    employeeId: number;
    employeeName?: string;
    checkInTime: string;
    checkOutTime?: string;
    workingHours: number;
    attendanceType: string;
    notes?: string;
    attendanceDate: string;
    isPresent: boolean;
    duration?: string;
    isLate: boolean;
    isEarlyDeparture: boolean;
    createdAt: string;
    createdBy?: string;
}

export interface CreateEmployeeAttendanceDto {
    employeeId: number;
    checkInTime?: string;
    checkOutTime?: string;
    attendanceType?: string;
    notes?: string;
}

export interface UpdateEmployeeAttendanceDto {
    checkOutTime?: string;
    attendanceType?: string;
    notes?: string;
}

// Leave Request Interfaces
export const LeaveType = {
    Annual: 'Annual',
    Sick: 'Sick',
    Casual: 'Casual',
    Maternity: 'Maternity',
    Paternity: 'Paternity',
    Unpaid: 'Unpaid'
} as const;

export const LeaveStatus = {
    Pending: 'Pending',
    Approved: 'Approved',
    Rejected: 'Rejected',
    Cancelled: 'Cancelled'
} as const;

export interface LeaveRequestDto {
    id: number;
    employeeId: number;
    employeeName?: string;
    leaveType: string;
    startDate: string;
    endDate: string;
    daysRequested: number;
    status: string;
    reason?: string;
    approverComments?: string;
    approvedDate?: string;
    approverId?: number;
    approverName?: string;
    leaveDuration: number;
    isApproved: boolean;
    isPending: boolean;
    createdAt: string;
    createdBy?: string;
}

export interface CreateLeaveRequestDto {
    employeeId: number;
    leaveType: string;
    startDate: string;
    endDate: string;
    daysRequested: number;
    reason?: string;
}

export interface UpdateLeaveRequestDto {
    leaveType?: string;
    startDate?: string;
    endDate?: string;
    daysRequested?: number;
    reason?: string;
}

export interface ApproveLeaveRequestDto {
    comments?: string;
}

export interface RejectLeaveRequestDto {
    comments: string;
}

// Leave Balance Interfaces
export interface LeaveBalanceDto {
    id: number;
    employeeId: number;
    employeeName?: string;
    year: number;
    leaveType: string;
    entitledDays: number;
    usedDays: number;
    remainingDays: number;
    utilizationRate: number;
    isExhausted: boolean;
    createdAt: string;
    createdBy?: string;
}

// Payroll Component Interfaces
export const ComponentType = {
    Earning: 'Earning',
    Deduction: 'Deduction',
    Benefit: 'Benefit',
    Tax: 'Tax'
} as const;

export const ComponentCalculationType = {
    FixedAmount: 'FixedAmount',
    PercentageOfBasic: 'PercentageOfBasic',
    Formula: 'Formula',
    PerWorkingDay: 'PerWorkingDay',
    PerWorkingHour: 'PerWorkingHour'
} as const;

export interface PayrollComponentDto {
    id: number;
    componentCode: string;
    componentName: string;
    componentNameAR?: string;
    type: string;
    calculationType: string;
    isTaxable: boolean;
    isMandatory: boolean;
    isActive: boolean;
    fixedAmount?: number;
    percentage?: number;
    formula?: string;
    baseComponentCode?: string;
    minimumAmount?: number;
    maximumAmount?: number;
    taxRate?: number;
    isSocialSecurityApplicable: boolean;
    createdAt: string;
    createdBy?: string;
}

export interface CreatePayrollComponentDto {
    componentCode: string;
    componentName: string;
    componentNameAR?: string;
    type: string;
    calculationType: string;
    isTaxable?: boolean;
    isMandatory?: boolean;
    isActive?: boolean;
    fixedAmount?: number;
    percentage?: number;
    formula?: string;
    baseComponentCode?: string;
    minimumAmount?: number;
    maximumAmount?: number;
    taxRate?: number;
    isSocialSecurityApplicable?: boolean;
}

export interface UpdatePayrollComponentDto {
    componentName?: string;
    componentNameAR?: string;
    type?: string;
    calculationType?: string;
    isTaxable?: boolean;
    isMandatory?: boolean;
    isActive?: boolean;
    fixedAmount?: number;
    percentage?: number;
    formula?: string;
    baseComponentCode?: string;
    minimumAmount?: number;
    maximumAmount?: number;
    taxRate?: number;
    isSocialSecurityApplicable?: boolean;
}

// Payroll Entry Interfaces
export interface PayrollEntryDto {
    id: number;
    employeeId: number;
    employeeName?: string;
    payrollPeriodId: number;
    periodName?: string;
    payrollComponentId: number;
    componentName?: string;
    amount: number;
    description?: string;
    isProcessed: boolean;
    processedDate?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreatePayrollEntryDto {
    employeeId: number;
    payrollPeriodId: number;
    payrollComponentId: number;
    amount: number;
    description?: string;
}

export interface UpdatePayrollEntryDto {
    amount?: number;
    description?: string;
    isProcessed?: boolean;
}

// Payroll Period Interfaces
export interface PayrollPeriodDto {
    id: number;
    periodCode: string;
    periodName: string;
    startDate: string;
    endDate: string;
    paymentDate: string;
    isClosed: boolean;
    closedDate?: string;
    totalEarnings: number;
    totalDeductions: number;
    netPay: number;
    createdAt: string;
    createdBy?: string;
}

export interface CreatePayrollPeriodDto {
    periodCode: string;
    periodName: string;
    startDate: string;
    endDate: string;
    paymentDate: string;
}

export interface UpdatePayrollPeriodDto {
    periodName?: string;
    startDate?: string;
    endDate?: string;
    paymentDate?: string;
    isClosed?: boolean;
}

// Payroll Calculation Result
export interface PayrollCalculationResultDto {
    employeeId: number;
    employeeName: string;
    periodId: number;
    periodName: string;
    basicSalary: number;
    totalEarnings: number;
    totalDeductions: number;
    netSalary: number;
    components: PayrollEntryDto[];
}

class EmployeeService extends GenericService<Employee, CreateEmployeeDto, CreateEmployeeDto> {
    constructor() {
        super('/HR/employees');
    }
}

class PayrollService extends GenericService<Payroll, CreatePayrollDto, CreatePayrollDto> {
    constructor() {
        super('/HR/payrolls');
    }

    generatePayroll = async (periodId: number): Promise<void> => {
        await api.post(`${this.endpoint}/generate/${periodId}`);
    }
}

// Employee Attendance Service
class EmployeeAttendanceService {
    private endpoint = '/EmployeeAttendance';

    async getAll(): Promise<EmployeeAttendanceDto[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<EmployeeAttendanceDto> {
        const response = await api.get(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getByEmployee(employeeId: number): Promise<EmployeeAttendanceDto[]> {
        const response = await api.get(`${this.endpoint}/employee/${employeeId}`);
        return response.data;
    }

    async getByDate(date: string): Promise<EmployeeAttendanceDto[]> {
        const response = await api.get(`${this.endpoint}/by-date?date=${date}`);
        return response.data;
    }

    async getByDateRange(startDate: string, endDate: string): Promise<EmployeeAttendanceDto[]> {
        const response = await api.get(`${this.endpoint}/range?startDate=${startDate}&endDate=${endDate}`);
        return response.data;
    }

    async checkIn(dto: CreateEmployeeAttendanceDto): Promise<EmployeeAttendanceDto> {
        const response = await api.post(`${this.endpoint}/check-in`, dto);
        return response.data;
    }

    async checkOut(id: number, dto: UpdateEmployeeAttendanceDto): Promise<EmployeeAttendanceDto> {
        const response = await api.put(`${this.endpoint}/check-out/${id}`, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateEmployeeAttendanceDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async getAttendanceReport(employeeId?: number, startDate?: string, endDate?: string): Promise<EmployeeAttendanceDto[]> {
        const params = new URLSearchParams();
        if (employeeId) params.append('employeeId', employeeId.toString());
        if (startDate) params.append('startDate', startDate);
        if (endDate) params.append('endDate', endDate);

        const response = await api.get(`${this.endpoint}/report?${params}`);
        return response.data;
    }

    async getMonthlyReport(year: number, month: number): Promise<EmployeeAttendanceDto[]> {
        const response = await api.get(`${this.endpoint}/monthly-report/${year}/${month}`);
        return response.data;
    }
}

// Leave Request Service
class LeaveRequestService {
    private endpoint = '/HR/leave-requests';

    async getAll(): Promise<LeaveRequestDto[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<LeaveRequestDto> {
        const response = await api.get(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getByEmployee(employeeId: number): Promise<LeaveRequestDto[]> {
        const response = await api.get(`${this.endpoint}/employee/${employeeId}`);
        return response.data;
    }

    async getPending(): Promise<LeaveRequestDto[]> {
        const response = await api.get(`${this.endpoint}/pending`);
        return response.data;
    }

    async create(dto: CreateLeaveRequestDto): Promise<LeaveRequestDto> {
        const response = await api.post(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateLeaveRequestDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async approve(id: number, dto: ApproveLeaveRequestDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}/approve`, dto);
    }

    async reject(id: number, dto: RejectLeaveRequestDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}/reject`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }
}

// Leave Balance Service
class LeaveBalanceService {
    private endpoint = '/HR/leave-balances';

    async getAll(): Promise<LeaveBalanceDto[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getByEmployee(employeeId: number): Promise<LeaveBalanceDto[]> {
        const response = await api.get(`${this.endpoint}/employee/${employeeId}`);
        return response.data;
    }

    async getByYear(employeeId: number, year: number): Promise<LeaveBalanceDto[]> {
        const response = await api.get(`${this.endpoint}/employee/${employeeId}/${year}`);
        return response.data;
    }

    async updateBalance(employeeId: number, leaveType: string, year: number, days: number): Promise<void> {
        await api.put(`${this.endpoint}/update`, {
            employeeId,
            leaveType,
            year,
            days
        });
    }

    async getExhaustedBalances(): Promise<LeaveBalanceDto[]> {
        const response = await api.get(`${this.endpoint}/exhausted`);
        return response.data;
    }
}

// Payroll Component Service
class PayrollComponentService extends GenericService<PayrollComponentDto, CreatePayrollComponentDto, UpdatePayrollComponentDto> {
    constructor() {
        super('/HR/payroll-components');
    }

    async getActive(): Promise<PayrollComponentDto[]> {
        const response = await api.get(`${this.endpoint}/active`);
        return response.data;
    }

    async getByType(componentType: string): Promise<PayrollComponentDto[]> {
        const response = await api.get(`${this.endpoint}/type/${componentType}`);
        return response.data;
    }

    async activate(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/activate`);
    }

    async deactivate(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/deactivate`);
    }
}

// Payroll Entry Service
class PayrollEntryService extends GenericService<PayrollEntryDto, CreatePayrollEntryDto, UpdatePayrollEntryDto> {
    constructor() {
        super('/HR/payroll-entries');
    }

    async getByEmployee(employeeId: number): Promise<PayrollEntryDto[]> {
        const response = await api.get(`${this.endpoint}/employee/${employeeId}`);
        return response.data;
    }

    async getByPeriod(periodId: number): Promise<PayrollEntryDto[]> {
        const response = await api.get(`${this.endpoint}/period/${periodId}`);
        return response.data;
    }

    async getUnprocessed(): Promise<PayrollEntryDto[]> {
        const response = await api.get(`${this.endpoint}/unprocessed`);
        return response.data;
    }

    async processEntry(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/process`);
    }

    async bulkProcess(entries: number[]): Promise<void> {
        await api.put(`${this.endpoint}/bulk-process`, { entryIds: entries });
    }
}

// Payroll Period Service
class PayrollPeriodService extends GenericService<PayrollPeriodDto, CreatePayrollPeriodDto, UpdatePayrollPeriodDto> {
    constructor() {
        super('/HR/payroll-periods');
    }

    async getOpen(): Promise<PayrollPeriodDto[]> {
        const response = await api.get(`${this.endpoint}/open`);
        return response.data;
    }

    async closePeriod(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/close`);
    }

    async calculateTotals(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/calculate-totals`);
    }

    async getPayrollSummary(periodId: number): Promise<PayrollCalculationResultDto[]> {
        const response = await api.get(`${this.endpoint}/${periodId}/summary`);
        return response.data;
    }
}

// Performance Review Service
class PerformanceReviewService {
    private endpoint = '/HR/performance-reviews';

    async getAll(): Promise<any[]> {
        const response = await api.get(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<any> {
        const response = await api.get(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getByEmployee(employeeId: number): Promise<any[]> {
        const response = await api.get(`${this.endpoint}/employee/${employeeId}`);
        return response.data;
    }

    async create(dto: any): Promise<any> {
        const response = await api.post(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: any): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async submit(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/submit`);
    }

    async approve(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/approve`);
    }

    async reject(id: number, comments: string): Promise<void> {
        await api.put(`${this.endpoint}/${id}/reject`, { comments });
    }
}

export const employeeService = new EmployeeService();
export const payrollService = new PayrollService();
export const attendanceService = new EmployeeAttendanceService();
export const leaveRequestService = new LeaveRequestService();
export const leaveBalanceService = new LeaveBalanceService();
export const payrollComponentService = new PayrollComponentService();
export const payrollEntryService = new PayrollEntryService();
export const payrollPeriodService = new PayrollPeriodService();
export const performanceReviewService = new PerformanceReviewService();
