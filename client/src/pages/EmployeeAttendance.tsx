import React, { useState, useEffect } from 'react';
import { attendanceService, employeeService } from '../services/hrService';
import type { EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto } from '../services/hrService';
import { DataGrid, type Column } from '../components/DataGrid';
import { Modal } from '../components/Modal';
import { EntityForm, type FieldConfig } from '../components/EntityForm';
import { GlassCard } from '../components/GlassCard';

const EmployeeAttendance: React.FC = () => {
    const [attendance, setAttendance] = useState<EmployeeAttendanceDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedAttendance, setSelectedAttendance] = useState<EmployeeAttendanceDto | null>(null);
    const [showCheckInModal, setShowCheckInModal] = useState(false);
    const [showCheckOutModal, setShowCheckOutModal] = useState(false);
    const [showReportModal, setShowReportModal] = useState(false);
    const [reportData, setReportData] = useState<EmployeeAttendanceDto[]>([]);
    const [dateRange, setDateRange] = useState({
        startDate: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
        endDate: new Date().toISOString().split('T')[0]
    });
    const [selectedDate, setSelectedDate] = useState(new Date().toISOString().split('T')[0]);
    const [employees, setEmployees] = useState<any[]>([]);

    useEffect(() => {
        loadAttendance();
        loadEmployees();
    }, []);

    const loadEmployees = async () => {
        try {
            const data = await employeeService.getAll();
            setEmployees(data);
        } catch (error) {
            console.error('Error loading employees:', error);
        }
    };

    const loadAttendance = async () => {
        try {
            setLoading(true);
            const data = await attendanceService.getAll();
            setAttendance(data);
        } catch (error) {
            console.error('Error loading attendance:', error);
        } finally {
            setLoading(false);
        }
    };

    const loadAttendanceByDate = async (date: string) => {
        try {
            setLoading(true);
            const data = await attendanceService.getByDate(date);
            setAttendance(data);
        } catch (error) {
            console.error('Error loading attendance by date:', error);
        } finally {
            setLoading(false);
        }
    };

    const handleCheckIn = async (data: CreateEmployeeAttendanceDto) => {
        try {
            // Ensure checkInTime is in the correct format
            const formattedData = {
                ...data,
                checkInTime: (data.checkInTime && data.checkInTime.trim() !== '') ? data.checkInTime : undefined
            };
            await attendanceService.checkIn(formattedData);
            setShowCheckInModal(false);
            loadAttendance();
        } catch (error) {
            console.error('Error checking in:', error);
        }
    };



    const handleUpdate = async (data: UpdateEmployeeAttendanceDto) => {
        if (!selectedAttendance) return;
        try {
            await attendanceService.update(selectedAttendance.id, data);
            setShowCheckOutModal(false);
            setSelectedAttendance(null);
            loadAttendance();
        } catch (error) {
            console.error('Error updating attendance:', error);
        }
    };

    const generateReport = async () => {
        try {
            const data = await attendanceService.getByDateRange(dateRange.startDate, dateRange.endDate);
            setReportData(data);
            setShowReportModal(true);
        } catch (error) {
            console.error('Error generating report:', error);
        }
    };

    const columns: Column<EmployeeAttendanceDto>[] = [
        { header: 'الرقم', accessor: (item) => item.id },
        { header: 'اسم الموظف', accessor: (item) => item.employeeName },
        { header: 'وقت الحضور', accessor: (item) => new Date(item.checkInTime).toLocaleString('ar-SA') },
        { header: 'وقت الانصراف', accessor: (item) => item.checkOutTime ? new Date(item.checkOutTime).toLocaleString('ar-SA') : 'لم ينصرف بعد' },
        { header: 'ساعات العمل', accessor: (item) => item.workingHours },
        { header: 'نوع الحضور', accessor: (item) => item.attendanceType },
        { header: 'حاضر', accessor: (item) => item.isPresent ? 'نعم' : 'لا' },
        { header: 'متأخر', accessor: (item) => item.isLate ? 'نعم' : 'لا' },
        { header: 'انصراف مبكر', accessor: (item) => item.isEarlyDeparture ? 'نعم' : 'لا' }
    ];

    const checkInFields: FieldConfig[] = [
        {
            name: 'employeeId',
            label: 'الموظف',
            type: 'select',
            required: true,
            options: employees.map(emp => ({
                value: emp.id,
                label: `${emp.employeeNameAR} (${emp.employeeCode})`
            }))
        },
        { name: 'checkInTime', label: 'وقت الحضور (اتركه فارغاً لاستخدام الوقت الحالي)', type: 'text', placeholder: '2025-12-28T09:00' },
        { name: 'attendanceType', label: 'نوع الحضور', type: 'select', options: [
            { value: 'Regular', label: 'منتظم' },
            { value: 'Overtime', label: 'إضافي' },
            { value: 'Leave', label: 'إجازة' }
        ] },
        { name: 'notes', label: 'ملاحظات', type: 'textarea' }
    ];

    const checkOutFields: FieldConfig[] = [
        { name: 'checkOutTime', label: 'وقت الانصراف', type: 'text', required: true },
        { name: 'attendanceType', label: 'نوع الحضور', type: 'select', options: [
            { value: 'Regular', label: 'منتظم' },
            { value: 'Overtime', label: 'إضافي' },
            { value: 'Leave', label: 'إجازة' }
        ] },
        { name: 'notes', label: 'ملاحظات', type: 'textarea' }
    ];

    return (
        <div className="p-6">
            <GlassCard>
                <div className="flex items-center justify-between mb-6">
                    <h1 className="text-2xl font-bold text-white">إدارة حضور الموظفين</h1>
                    <div className="flex gap-2">
                        <button
                            onClick={() => setShowCheckInModal(true)}
                            className="px-4 py-2 text-white transition-colors bg-green-600 rounded hover:bg-green-700"
                        >
                            تسجيل حضور
                        </button>
                        <button
                            onClick={generateReport}
                            className="px-4 py-2 text-white transition-colors bg-blue-600 rounded hover:bg-blue-700"
                        >
                            تقرير الحضور
                        </button>
                    </div>
                </div>

                {/* Date Range Filter */}
                <div className="flex items-center gap-4 mb-4">
                    <label className="text-white">من:</label>
                    <input
                        type="date"
                        value={dateRange.startDate}
                        onChange={(e) => setDateRange(prev => ({ ...prev, startDate: e.target.value }))}
                        className="px-3 py-2 text-white bg-gray-700 rounded"
                    />
                    <label className="text-white">إلى:</label>
                    <input
                        type="date"
                        value={dateRange.endDate}
                        onChange={(e) => setDateRange(prev => ({ ...prev, endDate: e.target.value }))}
                        className="px-3 py-2 text-white bg-gray-700 rounded"
                    />
                    <label className="text-white">تاريخ محدد:</label>
                    <input
                        type="date"
                        value={selectedDate}
                        onChange={(e) => setSelectedDate(e.target.value)}
                        className="px-3 py-2 text-white bg-gray-700 rounded"
                    />
                    <button
                        onClick={() => loadAttendanceByDate(selectedDate)}
                        className="px-4 py-2 text-white transition-colors bg-purple-600 rounded hover:bg-purple-700"
                    >
                        بحث بتاريخ
                    </button>
                </div>

                <DataGrid
                    data={attendance}
                    columns={columns}
                    isLoading={loading}
                    onEdit={(record) => {
                        setSelectedAttendance(record);
                        setShowCheckOutModal(true);
                    }}
                />
            </GlassCard>

            {/* Check In Modal */}
            <Modal
                isOpen={showCheckInModal}
                onClose={() => setShowCheckInModal(false)}
                title="تسجيل حضور"
            >
                <EntityForm
                    fields={checkInFields}
                    onSubmit={handleCheckIn}
                    onCancel={() => setShowCheckInModal(false)}
                    submitLabel="تسجيل الحضور"
                />
            </Modal>

            {/* Check Out Modal */}
            <Modal
                isOpen={showCheckOutModal}
                onClose={() => {
                    setShowCheckOutModal(false);
                    setSelectedAttendance(null);
                }}
                title="تسجيل انصراف"
            >
                <EntityForm
                    fields={checkOutFields}
                    initialData={selectedAttendance}
                    onSubmit={handleUpdate}
                    onCancel={() => {
                        setShowCheckOutModal(false);
                        setSelectedAttendance(null);
                    }}
                    submitLabel="تسجيل الانصراف"
                />
            </Modal>

            {/* Report Modal */}
            <Modal
                isOpen={showReportModal}
                onClose={() => setShowReportModal(false)}
                title={`تقرير الحضور من ${dateRange.startDate} إلى ${dateRange.endDate}`}
                maxWidth="4xl"
            >
                <DataGrid
                    data={reportData}
                    columns={columns}
                    isLoading={false}
                />
                <div className="flex justify-between mt-4 text-white">
                    <div>إجمالي السجلات: {reportData.length}</div>
                    <div>الحضور: {reportData.filter(r => r.isPresent).length}</div>
                    <div>المتأخرون: {reportData.filter(r => r.isLate).length}</div>
                    <div>الانصراف المبكر: {reportData.filter(r => r.isEarlyDeparture).length}</div>
                </div>
            </Modal>
        </div>
    );
};

export default EmployeeAttendance;




