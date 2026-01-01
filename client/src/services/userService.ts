import { GenericService, type BaseEntity } from './genericService';
import api from '../lib/axios';

export interface User extends BaseEntity {
    username: string;
    email: string;
    firstName: string;
    lastName: string;
    phoneNumber?: string;
    isActive: boolean;
    lastLoginDate?: string;
    roles: Role[];
    companyIds: number[];
}

export interface Role {
    id: number;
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

export interface CreateUserDto {
    username: string;
    email: string;
    password: string;
    firstName: string;
    lastName: string;
    phoneNumber?: string;
    roleIds: number[];
    companyIds: number[];
}

export interface UpdateUserDto {
    email: string;
    firstName: string;
    lastName: string;
    phoneNumber?: string;
    isActive: boolean;
    roleIds: number[];
    companyIds: number[];
}

class UserService extends GenericService<User, CreateUserDto, UpdateUserDto> {
    constructor() {
        super('/Users');
    }

    assignRoles = async (userId: number, roleIds: number[]): Promise<void> => {
        await api.post(`/Users/${userId}/assign-roles`, roleIds);
    };

    assignCompanies = async (userId: number, companyIds: number[]): Promise<void> => {
        await api.post(`/Users/${userId}/assign-companies`, companyIds);
    };
}

export default new UserService();


