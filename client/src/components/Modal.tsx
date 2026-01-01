import React from 'react';
import { X } from 'lucide-react';

interface ModalProps {
    isOpen: boolean;
    onClose: () => void;
    title: string;
    children: React.ReactNode;
    footer?: React.ReactNode;
    maxWidth?: 'sm' | 'md' | 'lg' | 'xl' | '2xl' | '4xl';
}

export const Modal = ({
    isOpen,
    onClose,
    title,
    children,
    footer,
    maxWidth = 'lg'
}: ModalProps) => {
    if (!isOpen) return null;

    const maxWidthClasses = {
        sm: 'max-w-sm',
        md: 'max-w-md',
        lg: 'max-w-lg',
        xl: 'max-w-xl',
        '2xl': 'max-w-2xl',
        '4xl': 'max-w-4xl',
    };

    return (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
            {/* Backdrop */}
            <div
                className="absolute inset-0 bg-gray-900/40 backdrop-blur-sm animate-in fade-in duration-300"
                onClick={onClose}
            />

            {/* Modal Content */}
            <div className={`
        relative bg-white w-full ${maxWidthClasses[maxWidth]} rounded-[2.5rem] shadow-2xl p-8
        animate-in zoom-in-95 slide-in-from-bottom-8 duration-500 premium-shadow
      `}>
                <div className="flex items-center justify-between mb-8">
                    <h2 className="text-2xl font-black text-gray-900">{title}</h2>
                    <button
                        onClick={onClose}
                        className="p-2.5 hover:bg-gray-100 rounded-2xl text-gray-400 transition-colors"
                    >
                        <X size={20} />
                    </button>
                </div>

                <div className="max-h-[70vh] overflow-y-auto pr-1">
                    {children}
                </div>

                {footer && (
                    <div className="mt-8 flex items-center justify-end gap-3 pt-6 border-t border-gray-100">
                        {footer}
                    </div>
                )}
            </div>
        </div>
    );
};
