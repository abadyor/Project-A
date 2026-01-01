import React, { useMemo } from 'react';
import { ChevronRight, ChevronLeft, Filter } from 'lucide-react';
import { useSearch } from '../context/SearchContext';

export interface Column<T> {
    header: string;
    accessor: (item: T) => React.ReactNode;
    className?: string;
    searchKey?: string; // Optional field to specify what to search for in this column
}

export interface DataGridProps<T> {
    columns: Column<T>[];
    data: T[];
    isLoading?: boolean;
    onEdit?: (item: T) => void;
    onDelete?: (id: any) => void;
    className?: string;
    actions?: (item: T) => React.ReactNode;
}

export function DataGrid<T extends { id: any;[key: string]: any }>({
    columns,
    data,
    isLoading,
    onEdit,
    onDelete,
    className = '',
    actions
}: DataGridProps<T>) {
    const { searchTerm } = useSearch();

    const filteredData = useMemo(() => {
        if (!searchTerm) return data;

        const lowerSearch = searchTerm.toLowerCase();
        return data.filter(item => {
            const itemKeys = Object.keys(item);
            return itemKeys.some(key => {
                const val = item[key];
                return (typeof val === 'string' || typeof val === 'number') &&
                    val.toString().toLowerCase().includes(lowerSearch);
            });
        });
    }, [data, searchTerm, columns]);

    return (
        <div className={`flex flex-col h-full ${className}`}>
            {/* Table Toolbar */}
            <div className="flex items-center justify-between mb-6 gap-4">
                <div className="flex items-center gap-2">
                    <p className="text-sm text-gray-400 font-medium">
                        {searchTerm ? (
                            <>نتائج البحث عن "<span className="text-blue-600 font-bold">{searchTerm}</span>": </>
                        ) : (
                            "السجلات المتاحة: "
                        )}
                        <span className="text-gray-900">{filteredData.length}</span> سجل
                    </p>
                </div>
                <button className="p-3 bg-white border border-border rounded-xl text-gray-500 hover:bg-accent transition-colors premium-shadow">
                    <Filter size={18} />
                </button>
            </div>

            {/* Grid Container */}
            <div className="relative overflow-x-auto rounded-2xl border border-gray-100 bg-white/30">
                <table className="w-full text-right border-collapse">
                    <thead>
                        <tr className="bg-gray-50/50 text-gray-400 text-xs font-bold uppercase tracking-widest border-b border-gray-100">
                            {columns.map((col, idx) => (
                                <th key={idx} className={`px-6 py-4 font-bold ${col.className || ''}`}>
                                    {col.header}
                                </th>
                            ))}
                            {(onEdit || onDelete || actions) && <th className="px-6 py-4 font-bold text-left">العمليات</th>}
                        </tr>
                    </thead>
                    <tbody className="divide-y divide-gray-50">
                        {isLoading ? (
                            [...Array(5)].map((_, i) => (
                                <tr key={i} className="animate-pulse">
                                    {columns.map((_, j) => (
                                        <td key={j} className="px-6 py-4"><div className="h-4 bg-gray-100 rounded-full w-2/3 mx-auto" /></td>
                                    ))}
                                    {(onEdit || onDelete || actions) && <td className="px-6 py-4"><div className="h-4 bg-gray-100 rounded-full w-1/2" /></td>}
                                </tr>
                            ))
                        ) : filteredData.length === 0 ? (
                            <tr>
                                <td colSpan={columns.length + ((onEdit || onDelete || actions) ? 1 : 0)} className="px-6 py-12 text-center text-gray-400 font-medium">
                                    {searchTerm ? "لا توجد نتائج تطابق بحثك" : "لا توجد بيانات متاحة حالياً"}
                                </td>
                            </tr>
                        ) : (
                            filteredData.map((item) => (
                                <tr
                                    key={item.id}
                                    onClick={() => onEdit?.(item)}
                                    className={`group hover:bg-blue-50/30 transition-colors cursor-pointer ${onEdit ? 'active:scale-[0.99] transition-transform duration-75' : ''}`}
                                >
                                    {columns.map((col, idx) => (
                                        <td key={idx} className={`px-6 py-4 whitespace-nowrap text-sm text-gray-700 ${col.className || ''}`}>
                                            {col.accessor(item)}
                                        </td>
                                    ))}
                                    {(onEdit || onDelete || actions) && (
                                        <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium space-x-2 flex justify-end gap-2 items-center">
                                            {actions && actions(item)}
                                            {onEdit && (
                                                <button
                                                    onClick={(e) => {
                                                        e.stopPropagation();
                                                        onEdit(item);
                                                    }}
                                                    className="text-blue-600 hover:text-blue-900"
                                                >
                                                    تعديل
                                                </button>
                                            )}
                                            {onDelete && (
                                                <button
                                                    onClick={(e) => {
                                                        e.stopPropagation();
                                                        if (confirm('هل أنت متأكد من الحذف؟')) {
                                                            onDelete(item.id);
                                                        }
                                                    }}
                                                    className="text-red-600 hover:text-red-900"
                                                >
                                                    حذف
                                                </button>
                                            )}
                                        </td>
                                    )}
                                </tr>
                            ))
                        )}
                    </tbody>
                </table>
            </div>

            {/* Pagination Container */}
            <div className="mt-6 flex items-center justify-between px-2">
                <p className="text-sm text-gray-400 font-medium">عرض <span className="text-gray-900">{filteredData.length}</span> سجل</p>
                <div className="flex gap-2">
                    <button className="w-10 h-10 flex items-center justify-center rounded-xl border border-border hover:bg-accent transition-colors">
                        <ChevronRight size={18} />
                    </button>
                    <button className="w-10 h-10 flex items-center justify-center rounded-xl bg-blue-600 text-white shadow-lg shadow-blue-100 transition-transform active:scale-95">
                        1
                    </button>
                    <button className="w-10 h-10 flex items-center justify-center rounded-xl border border-border hover:bg-accent transition-colors">
                        <ChevronLeft size={18} />
                    </button>
                </div>
            </div>
        </div>
    );
}
