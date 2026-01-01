import React from 'react';
import { Shield } from 'lucide-react';
import { usePermissions } from '../hooks/use-permissions';

interface PermissionGuardProps {
    children: React.ReactNode;
    permission?: string;
    permissions?: string[];
    requireAll?: boolean; // If true, user must have ALL permissions, if false, user must have ANY permission
    fallback?: React.ReactNode;
    module?: string;
    permissionType?: string;
}

export const PermissionGuard: React.FC<PermissionGuardProps> = ({
    children,
    permission,
    permissions,
    requireAll = false,
    fallback = (
        <div className="flex items-center justify-center h-96">
            <div className="text-center">
                <Shield className="w-16 h-16 mx-auto mb-4 text-gray-400" />
                <h3 className="mb-2 text-lg font-medium text-gray-900">غير مصرح لك بالوصول</h3>
                <p className="text-gray-500">ليس لديك صلاحية لعرض هذه الصفحة</p>
            </div>
        </div>
    ),
    module,
    permissionType,
}) => {
    const { hasPermission, hasAnyPermission, hasAllPermissions, hasPermissionInModule } = usePermissions();

    let hasAccess = false;

    if (permission) {
        hasAccess = hasPermission(permission);
    } else if (permissions && permissions.length > 0) {
        hasAccess = requireAll
            ? hasAllPermissions(permissions)
            : hasAnyPermission(permissions);
    } else if (module) {
        hasAccess = hasPermissionInModule(module, permissionType);
    }

    if (!hasAccess) {
        return <>{fallback}</>;
    }

    return <>{children}</>;
};

// Convenience component for single permission
export const RequirePermission: React.FC<{
    permission: string;
    children: React.ReactNode;
    fallback?: React.ReactNode;
}> = ({ permission, children, fallback }) => (
    <PermissionGuard permission={permission} fallback={fallback}>
        {children}
    </PermissionGuard>
);

// Convenience component for module access
export const RequireModuleAccess: React.FC<{
    module: string;
    permissionType?: string;
    children: React.ReactNode;
    fallback?: React.ReactNode;
}> = ({ module, permissionType, children, fallback }) => (
    <PermissionGuard module={module} permissionType={permissionType} fallback={fallback}>
        {children}
    </PermissionGuard>
);