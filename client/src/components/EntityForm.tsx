import React from 'react';

export interface FieldConfig {
    name: string;
    label: string;
    type: 'text' | 'number' | 'date' | 'email' | 'password' | 'select' | 'multiselect' | 'textarea' | 'checkbox';
    options?: { value: any; label: string }[];
    placeholder?: string;
    required?: boolean;
    disabled?: boolean;
    hideWhenEditing?: boolean;
    defaultValue?: any;
}

interface EntityFormProps {
    fields: FieldConfig[];
    initialData?: any;
    onSubmit: (data: any) => void;
    onCancel: () => void;
    isLoading?: boolean;
    submitLabel?: string;
}

export const EntityForm = ({
    fields,
    initialData = {},
    onSubmit,
    onCancel,
    isLoading,
    submitLabel = 'حفظ التغييرات'
}: EntityFormProps) => {
    const [formData, setFormData] = React.useState(() => {
        const data = initialData || {};
        // Apply default values for fields that don't have values
        fields.forEach(field => {
            if (field.defaultValue !== undefined && data[field.name] === undefined) {
                data[field.name] = field.defaultValue;
            }
        });
        return data;
    });
    
    const isEditing = !!initialData?.id;

    // Sync with initialData when it changes
    React.useEffect(() => {
        setFormData(initialData || {});
    }, [initialData]);

    const handleChange = (name: string, value: any) => {
        setFormData((prev: any) => ({ ...prev, [name]: value }));
    };

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        onSubmit(formData);
    };

    return (
        <form onSubmit={handleSubmit} className="space-y-6">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-6">
                {fields.map((field) => {
                    // Hide field if hideWhenEditing is true and we're editing
                    if (field.hideWhenEditing && isEditing) {
                        return null;
                    }
                    
                    return (
                    <div key={field.name} className={`flex flex-col gap-2 ${field.type === 'textarea' ? 'md:col-span-2' : ''} ${field.type === 'multiselect' ? 'md:col-span-2' : ''}`}>
                        <label className="text-sm font-bold text-gray-700 px-1">
                            {field.label}
                            {field.required && <span className="text-red-500 mr-1">*</span>}
                        </label>

                        {field.type === 'multiselect' ? (
                            <select
                                multiple
                                value={Array.isArray(formData?.[field.name]) ? formData[field.name].map(String) : []}
                                onChange={(e) => {
                                    const selected = Array.from(e.target.selectedOptions, option => {
                                        const val = option.value;
                                        return isNaN(Number(val)) ? val : Number(val);
                                    });
                                    handleChange(field.name, selected);
                                }}
                                className="w-full px-4 py-3 bg-gray-50 border border-gray-100 focus:border-blue-500/30 focus:bg-white rounded-2xl outline-none transition-all font-medium text-sm premium-shadow min-h-[100px]"
                                required={field.required}
                                disabled={field.disabled}
                            >
                                {field.options?.map((opt, idx) => (
                                    <option key={`${field.name}-${opt.value}-${idx}`} value={opt.value}>{opt.label}</option>
                                ))}
                            </select>
                        ) : field.type === 'select' ? (
                            <select
                                value={formData?.[field.name] ?? ''}
                                onChange={(e) => {
                                    const val = e.target.value;
                                    // Try to see if this should be a number
                                    handleChange(field.name, val === '' ? null : (isNaN(Number(val)) ? val : Number(val)));
                                }}
                                className="w-full px-4 py-3 bg-gray-50 border border-gray-100 focus:border-blue-500/30 focus:bg-white rounded-2xl outline-none transition-all font-medium text-sm premium-shadow disabled:opacity-50 disabled:cursor-not-allowed"
                                required={field.required}
                                disabled={field.disabled}
                            >
                                <option value="">اختر...</option>
                                {field.options?.map((opt, idx) => (
                                    <option key={`${field.name}-${opt.value}-${idx}`} value={opt.value}>{opt.label}</option>
                                ))}
                            </select>
                        ) : field.type === 'checkbox' ? (
                            <div className="flex items-center h-[50px] px-1">
                                <label className="relative inline-flex items-center cursor-pointer">
                                    <input
                                        type="checkbox"
                                        className="sr-only peer"
                                        checked={!!formData?.[field.name]}
                                        onChange={(e) => handleChange(field.name, e.target.checked)}
                                    />
                                    <div className="w-11 h-6 bg-gray-200 peer-focus:outline-none peer-focus:ring-4 peer-focus:ring-blue-300 rounded-full peer peer-checked:after:translate-x-full peer-checked:after:border-white after:content-[''] after:absolute after:top-[2px] after:left-[2px] after:bg-white after:border-gray-300 after:border after:rounded-full after:h-5 after:w-5 after:transition-all peer-checked:bg-blue-600"></div>
                                    <span className="mr-3 text-sm font-medium text-gray-700">{field.label}</span>
                                </label>
                            </div>
                        ) : field.type === 'textarea' ? (
                            <textarea
                                value={formData?.[field.name] ?? ''}
                                onChange={(e) => handleChange(field.name, e.target.value)}
                                placeholder={field.placeholder}
                                className="w-full px-4 py-3 bg-gray-50 border border-gray-100 focus:border-blue-500/30 focus:bg-white rounded-2xl outline-none transition-all font-medium text-sm premium-shadow min-h-[100px]"
                                required={field.required}
                            />
                        ) : (
                            <input
                                type={field.type === 'email' ? 'email' : field.type === 'password' ? 'password' : field.type}
                                value={formData?.[field.name] ?? ''}
                                onChange={(e) => {
                                    const val = e.target.value;
                                    if (field.type === 'number') {
                                        handleChange(field.name, val === '' ? null : Number(val));
                                    } else {
                                        handleChange(field.name, val);
                                    }
                                }}
                                placeholder={field.placeholder}
                                className="w-full px-4 py-3 bg-gray-50 border border-gray-100 focus:border-blue-500/30 focus:bg-white rounded-2xl outline-none transition-all font-medium text-sm premium-shadow disabled:opacity-50 disabled:cursor-not-allowed"
                                required={field.required}
                                disabled={field.disabled}
                            />
                        )}
                    </div>
                    );
                })}
            </div>

            <div className="flex items-center justify-end gap-3 pt-4">
                <button
                    type="button"
                    onClick={onCancel}
                    className="px-6 py-3 text-gray-500 font-bold hover:bg-gray-100 rounded-2xl transition-colors"
                >
                    إلغاء
                </button>
                <button
                    type="submit"
                    disabled={isLoading}
                    className="px-8 py-3 bg-blue-600 text-white font-bold rounded-2xl shadow-lg shadow-blue-100 hover:bg-blue-700 active:scale-[0.98] transition-all disabled:opacity-50"
                >
                    {isLoading ? (
                        <div className="flex items-center gap-2">
                            <span className="w-4 h-4 border-2 border-white/30 border-t-white rounded-full animate-spin" />
                            جاري الحفظ...
                        </div>
                    ) : submitLabel}
                </button>
            </div>
        </form>
    );
};
