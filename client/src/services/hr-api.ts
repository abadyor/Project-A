// HR Services using existing axios setup
import api from '../lib/axios';

// Types
export interface Employee {
  id: number;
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

export interface EmployeeAttendance {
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

export interface CreateEmployeeAttendance {
  employeeId: number;
  checkInTime: string;
  checkOutTime?: string;
  attendanceType?: string;
  notes?: string;
}

export interface UpdateEmployeeAttendance {
  checkOutTime?: string;
  attendanceType?: string;
  notes?: string;
}

// Attendance Service
export const attendanceService = {
  getAll: async () => (await api.get<EmployeeAttendance[]>('/HR/attendance')).data,
  getById: async (id: number) => (await api.get<EmployeeAttendance>(`/HR/attendance/${id}`)).data,
  getByEmployee: async (employeeId: number) =>
    (await api.get<EmployeeAttendance[]>(`/HR/employees/${employeeId}/attendance`)).data,
  getByDateRange: async (startDate: string, endDate: string) =>
    (await api.get<EmployeeAttendance[]>(`/HR/attendance/date-range?startDate=${startDate}&endDate=${endDate}`)).data,
  checkIn: async (data: CreateEmployeeAttendance) =>
    (await api.post<EmployeeAttendance>('/HR/attendance/check-in', data)).data,
  checkOut: async (id: number, data: UpdateEmployeeAttendance) =>
    (await api.put(`/HR/attendance/${id}/check-out`, data)).data,
  update: async (id: number, data: UpdateEmployeeAttendance) =>
    (await api.put(`/HR/attendance/${id}`, data)).data,
  delete: async (id: number) => (await api.delete(`/HR/attendance/${id}`)).data,
  getReport: async (employeeId?: number, startDate?: string, endDate?: string) => {
    const params = new URLSearchParams();
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (startDate) params.append('startDate', startDate);
    if (endDate) params.append('endDate', endDate);
    return (await api.get<EmployeeAttendance[]>(`/HR/attendance/report?${params}`)).data;
  },
  getMonthlyReport: async (year: number, month: number) =>
    (await api.get<EmployeeAttendance[]>(`/HR/attendance/monthly-report/${year}/${month}`)).data,
};

// Employee Service
export const employeeService = {
  getAll: async () => (await api.get<Employee[]>('/HR/employees')).data,
  getById: async (id: number) => (await api.get<Employee>(`/HR/employees/${id}`)).data,
  create: async (data: Partial<Employee>) =>
    (await api.post<Employee>('/HR/employees', data)).data,
  update: async (id: number, data: Partial<Employee>) =>
    (await api.put(`/HR/employees/${id}`, data)).data,
  delete: async (id: number) => (await api.delete(`/HR/employees/${id}`)).data,
};
