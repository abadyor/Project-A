import { GenericService, type BaseEntity } from './genericService';

export interface Permission extends BaseEntity {
    permissionName: string;
    description?: string;
    module: string;
    permissionType: string;
    resource?: string;
}

export interface CreatePermissionDto {
    permissionName: string;
    description?: string;
    module: string;
    permissionType: string;
    resource?: string;
}

export interface UpdatePermissionDto {
    permissionName: string;
    description?: string;
    module: string;
    permissionType: string;
    resource?: string;
}

class PermissionService extends GenericService<Permission, CreatePermissionDto, UpdatePermissionDto> {
    constructor() {
        super('/Permissions');
    }
}

export default new PermissionService();









