import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

// Enums
export const EmployeeStatus = {
    Active: 0,
    Inactive: 1,
    Terminated: 2,
    OnLeave: 3,
    Suspended: 4
} as const;
export type EmployeeStatusNum = typeof EmployeeStatus[keyof typeof EmployeeStatus];

export const PayrollPaymentStatus = {
    Pending: 0,
    Paid: 1,
    OnHold: 2,
    Deducted: 3
} as const;
export type PayrollPaymentStatusNum = typeof PayrollPaymentStatus[keyof typeof PayrollPaymentStatus];

// Interfaces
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
    status: EmployeeStatusNum;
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

export interface UpdateEmployeeDto {
    employeeNameAR: string;
    employeeNameEN?: string;
    position?: string;
    department?: string;
    basicSalary: number;
    bankAccountNumber?: string;
    costCenterId?: number;
}

export interface PayrollDto {
    id?: number;
    employeeId?: number;
    payrollDate: string;
    basicSalary: number;
    allowances: number;
    deductions: number;
    netSalary: number;
    paymentMethod?: string;
    paymentStatus?: PayrollPaymentStatusNum;
}

class EmployeeService extends GenericService<Employee, CreateEmployeeDto, UpdateEmployeeDto> {
    constructor() {
        super('/Employees');
    }

    // عمليات إدارة الموظفين
    async processPayroll(employeeId: number, payrollDto: PayrollDto) {
        return api.post(`${this.endpoint}/${employeeId}/process-payroll`, payrollDto);
    }

    async terminate(id: number, reason: string) {
        return api.post(`${this.endpoint}/${id}/terminate`, { reason });
    }

    async suspend(id: number, reason: string) {
        return api.post(`${this.endpoint}/${id}/suspend`, { reason });
    }

    async reactivate(id: number) {
        return api.post(`${this.endpoint}/${id}/reactivate`);
    }

    async putOnLeave(id: number, startDate: string, endDate: string) {
        return api.post(`${this.endpoint}/${id}/put-on-leave`, { startDate, endDate });
    }

    async getDetails(id: number) {
        return api.get(`${this.endpoint}/${id}/details`);
    }

    async getPayrollHistory(employeeId: number) {
        return api.get(`${this.endpoint}/${employeeId}/payroll-history`);
    }

    // إنشاء قيد الراتب
    async generatePayrollJournal(payrollId: number) {
        return api.post(`${this.endpoint}/payrolls/${payrollId}/generate-journal`);
    }
}

const employeeService = new EmployeeService();
export default employeeService;
