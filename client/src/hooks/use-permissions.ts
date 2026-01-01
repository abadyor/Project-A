import { useAuth } from '../context/AuthContext';

export interface Permission {
    id: number;
    permissionName: string;
    description?: string;
    module: string;
    permissionType: string;
    resource?: string;
}

export const usePermissions = () => {
    const { user } = useAuth();

    const hasPermission = (permissionName: string): boolean => {
        if (!user) return false;

        // Check user-specific permissions first
        const hasUserPermission = user.permissions?.some(permission =>
            permission.permissionName === permissionName
        );

        if (hasUserPermission) return true;

        // Then check role-based permissions
        return user.roles?.some(role =>
            role.permissions?.some(permission =>
                permission.permissionName === permissionName
            )
        ) ?? false;
    };

    const hasAnyPermission = (permissionNames: string[]): boolean => {
        return permissionNames.some(permissionName => hasPermission(permissionName));
    };

    const hasAllPermissions = (permissionNames: string[]): boolean => {
        return permissionNames.every(permissionName => hasPermission(permissionName));
    };

    const hasPermissionInModule = (module: string, permissionType?: string): boolean => {
        if (!user) return false;

        // Check user-specific permissions first
        const hasUserModulePermission = user.permissions?.some(permission =>
            permission.module === module &&
            (!permissionType || permission.permissionType === permissionType)
        );

        if (hasUserModulePermission) return true;

        // Then check role-based permissions
        return user.roles?.some(role =>
            role.permissions?.some(permission =>
                permission.module === module &&
                (!permissionType || permission.permissionType === permissionType)
            )
        ) ?? false;
    };

    const getUserPermissions = (): Permission[] => {
        if (!user) return [];

        const allPermissions = new Map<number, Permission>();

        // Add user-specific permissions first
        user.permissions?.forEach(permission => {
            allPermissions.set(permission.id, permission);
        });

        // Then add role-based permissions
        user.roles?.forEach(role => {
            role.permissions?.forEach(permission => {
                allPermissions.set(permission.id, permission);
            });
        });

        return Array.from(allPermissions.values());
    };

    const getUserPermissionNames = (): string[] => {
        return getUserPermissions().map(p => p.permissionName);
    };

    return {
        hasPermission,
        hasAnyPermission,
        hasAllPermissions,
        hasPermissionInModule,
        getUserPermissions,
        getUserPermissionNames,
    };
};