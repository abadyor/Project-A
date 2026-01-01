import { GenericService, type BaseEntity } from './genericService';

export interface Role extends BaseEntity {
    roleName: string;
    description?: string;
    isSystemRole: boolean;
    permissions?: Permission[];
}

export interface Permission {
    id: number;
    permissionName: string;
    description?: string;
    module: string;
    permissionType: string;
    resource?: string;
}

export interface CreateRoleDto {
    roleName: string;
    description?: string;
    permissionIds: number[];
}

export interface UpdateRoleDto {
    roleName: string;
    description?: string;
    permissionIds: number[];
}

class RoleService extends GenericService<Role, CreateRoleDto, UpdateRoleDto> {
    constructor() {
        super('/Roles');
    }
}

export default new RoleService();









