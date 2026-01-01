import React from 'react';

interface GlassCardProps {
    children: React.ReactNode;
    className?: string;
    title?: string;
    subtitle?: string;
    extra?: React.ReactNode;
}

export const GlassCard = ({ children, className = '', title, subtitle, extra }: GlassCardProps) => {
    return (
        <div className={`glass-card rounded-3xl p-6 lg:p-8 animate-in fade-in zoom-in-95 duration-500 ${className}`}>
            {(title || extra) && (
                <div className="flex items-center justify-between mb-8">
                    <div>
                        {title && <h2 className="text-xl font-bold tracking-tight text-gray-900">{title}</h2>}
                        {subtitle && <p className="text-sm text-gray-400 mt-1 font-medium">{subtitle}</p>}
                    </div>
                    {extra && <div>{extra}</div>}
                </div>
            )}
            {children}
        </div>
    );
};
