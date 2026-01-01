// Next.js Page for Employee Attendance
'use client';

import React, { useState } from 'react';
import { useApi, useApiMutation } from '../hooks/use-api';
import { attendanceService, type EmployeeAttendance, type CreateEmployeeAttendance } from '../services/hr-api';

const EmployeeAttendancePage: React.FC = () => {
  const [selectedAttendance, setSelectedAttendance] = useState<EmployeeAttendance | null>(null);
  const [showCheckInModal, setShowCheckInModal] = useState(false);
  const [showCheckOutModal, setShowCheckOutModal] = useState(false);

  // Fetch attendance data
  const { data: attendances, loading, error, refetch } = useApi(
    () => attendanceService.getAll(),
    []
  );

  // Check-in mutation
  const checkInMutation = useApiMutation((data: CreateEmployeeAttendance) =>
    attendanceService.checkIn(data)
  );

  // Check-out mutation
  const checkOutMutation = useApiMutation(
    ({ id, data }: { id: number; data: any }) =>
      attendanceService.checkOut(id, data)
  );

  const handleCheckIn = async (data: CreateEmployeeAttendance) => {
    const result = await checkInMutation.mutate(data);
    if (result) {
      setShowCheckInModal(false);
      refetch();
    }
  };

  const handleCheckOut = async (id: number, data: any) => {
    const result = await checkOutMutation.mutate({ id, data });
    if (result) {
      setShowCheckOutModal(false);
      setSelectedAttendance(null);
      refetch();
    }
  };

  if (loading) return <div>Loading...</div>;
  if (error) return <div>Error: {error.message}</div>;

  return (
    <div className="container mx-auto p-4">
      <h1 className="text-2xl font-bold mb-6">Employee Attendance</h1>
      
      <div className="mb-4">
        <button
          onClick={() => setShowCheckInModal(true)}
          className="bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600"
        >
          Check In
        </button>
      </div>

      {/* Attendance Table */}
      <div className="bg-white shadow rounded-lg overflow-hidden">
        <table className="min-w-full">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Employee
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Date
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Check In
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Check Out
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Working Hours
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Status
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Actions
              </th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {attendances?.map((attendance: EmployeeAttendance) => (
              <tr key={attendance.id}>
                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">
                  {attendance.employeeName}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {new Date(attendance.attendanceDate).toLocaleDateString()}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {new Date(attendance.checkInTime).toLocaleTimeString()}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {attendance.checkOutTime 
                    ? new Date(attendance.checkOutTime).toLocaleTimeString()
                    : 'Not checked out'
                  }
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {attendance.workingHours}h
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  <span className={`px-2 inline-flex text-xs leading-5 font-semibold rounded-full ${
                    attendance.isPresent 
                      ? 'bg-green-100 text-green-800'
                      : 'bg-red-100 text-red-800'
                  }`}>
                    {attendance.isPresent ? 'Present' : 'Absent'}
                  </span>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium">
                  {!attendance.checkOutTime && (
                    <button
                      onClick={() => {
                        setSelectedAttendance(attendance);
                        setShowCheckOutModal(true);
                      }}
                      className="text-indigo-600 hover:text-indigo-900 mr-2"
                    >
                      Check Out
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Check In Modal */}
      {showCheckInModal && (
        <div className="fixed inset-0 bg-gray-600 bg-opacity-50 overflow-y-auto h-full w-full">
          <div className="relative top-20 mx-auto p-5 border w-96 shadow-lg rounded-md bg-white">
            <h3 className="text-lg font-bold text-gray-900 mb-4">Check In</h3>
            <CheckInForm
              onSubmit={handleCheckIn}
              onCancel={() => setShowCheckInModal(false)}
              loading={checkInMutation.loading}
            />
          </div>
        </div>
      )}

      {/* Check Out Modal */}
      {showCheckOutModal && selectedAttendance && (
        <div className="fixed inset-0 bg-gray-600 bg-opacity-50 overflow-y-auto h-full w-full">
          <div className="relative top-20 mx-auto p-5 border w-96 shadow-lg rounded-md bg-white">
            <h3 className="text-lg font-bold text-gray-900 mb-4">Check Out</h3>
            <CheckOutForm
              attendance={selectedAttendance}
              onSubmit={(data) => handleCheckOut(selectedAttendance.id, data)}
              onCancel={() => {
                setShowCheckOutModal(false);
                setSelectedAttendance(null);
              }}
              loading={checkOutMutation.loading}
            />
          </div>
        </div>
      )}
    </div>
  );
};

// Check In Form Component
const CheckInForm: React.FC<{
  onSubmit: (data: CreateEmployeeAttendance) => void;
  onCancel: () => void;
  loading: boolean;
}> = ({ onSubmit, onCancel, loading }) => {
  const [employeeId, setEmployeeId] = useState('');
  const [notes, setNotes] = useState('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit({
      employeeId: parseInt(employeeId),
      checkInTime: new Date().toISOString(),
      attendanceType: 'Regular',
      notes: notes || undefined,
    });
  };

  return (
    <form onSubmit={handleSubmit}>
      <div className="mb-4">
        <label className="block text-gray-700 text-sm font-bold mb-2">
          Employee ID
        </label>
        <input
          type="number"
          value={employeeId}
          onChange={(e) => setEmployeeId(e.target.value)}
          className="shadow appearance-none border rounded w-full py-2 px-3 text-gray-700 leading-tight focus:outline-none focus:shadow-outline"
          required
        />
      </div>
      <div className="mb-4">
        <label className="block text-gray-700 text-sm font-bold mb-2">
          Notes (optional)
        </label>
        <textarea
          value={notes}
          onChange={(e) => setNotes(e.target.value)}
          className="shadow appearance-none border rounded w-full py-2 px-3 text-gray-700 leading-tight focus:outline-none focus:shadow-outline"
          rows={3}
        />
      </div>
      <div className="flex justify-end">
        <button
          type="button"
          onClick={onCancel}
          className="bg-gray-500 text-white px-4 py-2 rounded mr-2 hover:bg-gray-600"
        >
          Cancel
        </button>
        <button
          type="submit"
          disabled={loading}
          className="bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600 disabled:opacity-50"
        >
          {loading ? 'Checking In...' : 'Check In'}
        </button>
      </div>
    </form>
  );
};

// Check Out Form Component
const CheckOutForm: React.FC<{
  attendance: EmployeeAttendance;
  onSubmit: (data: any) => void;
  onCancel: () => void;
  loading: boolean;
}> = ({ attendance, onSubmit, onCancel, loading }) => {
  const [notes, setNotes] = useState('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit({
      checkOutTime: new Date().toISOString(),
      notes: notes || undefined,
    });
  };

  return (
    <form onSubmit={handleSubmit}>
      <div className="mb-4">
        <p className="text-sm text-gray-600 mb-2">
          Employee: {attendance.employeeName}
        </p>
        <p className="text-sm text-gray-600 mb-2">
          Check In: {new Date(attendance.checkInTime).toLocaleTimeString()}
        </p>
      </div>
      <div className="mb-4">
        <label className="block text-gray-700 text-sm font-bold mb-2">
          Notes (optional)
        </label>
        <textarea
          value={notes}
          onChange={(e) => setNotes(e.target.value)}
          className="shadow appearance-none border rounded w-full py-2 px-3 text-gray-700 leading-tight focus:outline-none focus:shadow-outline"
          rows={3}
        />
      </div>
      <div className="flex justify-end">
        <button
          type="button"
          onClick={onCancel}
          className="bg-gray-500 text-white px-4 py-2 rounded mr-2 hover:bg-gray-600"
        >
          Cancel
        </button>
        <button
          type="submit"
          disabled={loading}
          className="bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600 disabled:opacity-50"
        >
          {loading ? 'Checking Out...' : 'Check Out'}
        </button>
      </div>
    </form>
  );
};

export default EmployeeAttendancePage;
