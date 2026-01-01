import React, { useState, useEffect } from 'react';
import { attendanceService, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto } from '../services/hrService';
import DataGrid from '../components/DataGrid';
import Modal from '../components/Modal';
import EntityForm from '../components/EntityForm';
import GlassCard from '../components/GlassCard';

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

    useEffect(() => {
        loadAttendance();
    }, []);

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

    const handleCheckIn = async (data: CreateEmployeeAttendanceDto) => {
        try {
            await attendanceService.checkIn(data);
            setShowCheckInModal(false);
            loadAttendance();
        } catch (error) {
            console.error('Error checking in:', error);
        }
    };

    const handleCheckOut = async (data: UpdateEmployeeAttendanceDto) => {
        if (!selectedAttendance) return;
        try {
            await attendanceService.checkOut(selectedAttendance.id, data);
            setShowCheckOutModal(false);
            setSelectedAttendance(null);
            loadAttendance();
        } catch (error) {
            console.error('Error checking out:', error);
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

    const columns = [
        { key: 'id', title: 'الرقم', width: 80 },
        { key: 'employeeName', title: 'اسم الموظف', width: 150 },
        { key: 'checkInTime', title: 'وقت الحضور', width: 150, format: (value: string) => new Date(value).toLocaleString('ar-SA') },
        { key: 'checkOutTime', title: 'وقت الانصراف', width: 150, format: (value: string) => value ? new Date(value).toLocaleString('ar-SA') : 'لم ينصرف بعد' },
        { key: 'workingHours', title: 'ساعات العمل', width: 100 },
        { key: 'attendanceType', title: 'نوع الحضور', width: 120 },
        { key: 'isPresent', title: 'حاضر', width: 80, render: (value: boolean) => value ? 'نعم' : 'لا' },
        { key: 'isLate', title: 'متأخر', width: 80, render: (value: boolean) => value ? 'نعم' : 'لا' },
        { key: 'isEarlyDeparture', title: 'انصراف مبكر', width: 80, render: (value: boolean) => value ? 'نعم' : 'لا' }
    ];

    const checkInFields = [
        { name: 'employeeId', label: 'رقم الموظف', type: 'number', required: true },
        { name: 'checkInTime', label: 'وقت الحضور', type: 'datetime-local', required: true },
        { name: 'attendanceType', label: 'نوع الحضور', type: 'select', options: [
            { value: 'Regular', label: 'منتظم' },
            { value: 'Overtime', label: 'إضافي' },
            { value: 'Leave', label: 'إجازة' }
        ] },
        { name: 'notes', label: 'ملاحظات', type: 'textarea' }
    ];

    const checkOutFields = [
        { name: 'checkOutTime', label: 'وقت الانصراف', type: 'datetime-local', required: true },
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
                <div className="flex justify-between items-center mb-6">
                    <h1 className="text-2xl font-bold text-white">إدارة حضور الموظفين</h1>
                    <div className="flex gap-2">
                        <button
                            onClick={() => setShowCheckInModal(true)}
                            className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700 transition-colors"
                        >
                            تسجيل حضور
                        </button>
                        <button
                            onClick={generateReport}
                            className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 transition-colors"
                        >
                            تقرير الحضور
                        </button>
                    </div>
                </div>

                {/* Date Range Filter */}
                <div className="mb-4 flex gap-4 items-center">
                    <label className="text-white">من:</label>
                    <input
                        type="date"
                        value={dateRange.startDate}
                        onChange={(e) => setDateRange(prev => ({ ...prev, startDate: e.target.value }))}
                        className="px-3 py-2 bg-gray-700 text-white rounded"
                    />
                    <label className="text-white">إلى:</label>
                    <input
                        type="date"
                        value={dateRange.endDate}
                        onChange={(e) => setDateRange(prev => ({ ...prev, endDate: e.target.value }))}
                        className="px-3 py-2 bg-gray-700 text-white rounded"
                    />
                </div>

                <DataGrid
                    data={attendance}
                    columns={columns}
                    loading={loading}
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
                size="large"
            >
                <DataGrid
                    data={reportData}
                    columns={columns}
                    loading={false}
                />
                <div className="mt-4 flex justify-between text-white">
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




