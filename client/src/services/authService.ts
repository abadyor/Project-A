import api from '../lib/axios';

export interface LoginRequest {
    username: string;
    password: string;
}

export interface LoginResponse {
    token: string;
    refreshToken: string;
    expiresAt: string;
    user: User;
}

export interface User {
    id: number;
    username: string;
    email: string;
    firstName: string;
    lastName: string;
    phoneNumber?: string;
    isActive: boolean;
    lastLoginDate?: string;
    roles: Role[];
    permissions?: Permission[];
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

export interface RegisterRequest {
    username: string;
    email: string;
    password: string;
    firstName: string;
    lastName: string;
    phoneNumber?: string;
}

export interface ChangePasswordRequest {
    currentPassword: string;
    newPassword: string;
}

class AuthService {
    private readonly endpoint = '/Auth';

    login = async (request: LoginRequest): Promise<LoginResponse> => {
        const response = await api.post<LoginResponse>(`${this.endpoint}/login`, request);
        const { token } = response.data;

        // Store token
        localStorage.setItem('token', token);
        localStorage.setItem('user', JSON.stringify(response.data.user));

        // Set default authorization header
        api.defaults.headers.common['Authorization'] = `Bearer ${token}`;

        return response.data;
    };

    register = async (request: RegisterRequest): Promise<User> => {
        const response = await api.post<User>(`${this.endpoint}/register`, request);
        return response.data;
    };

    changePassword = async (userId: number, request: ChangePasswordRequest): Promise<void> => {
        await api.post(`${this.endpoint}/change-password?userId=${userId}`, request);
    };

    validateToken = async (token: string): Promise<boolean> => {
        const response = await api.post<boolean>(`${this.endpoint}/validate-token`, token);
        return response.data;
    };

    logout = (): void => {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        delete api.defaults.headers.common['Authorization'];
    };

    getCurrentUser = (): User | null => {
        const userStr = localStorage.getItem('user');
        if (!userStr) return null;
        try {
            return JSON.parse(userStr);
        } catch {
            return null;
        }
    };

    getToken = (): string | null => {
        return localStorage.getItem('token');
    };

    isAuthenticated = (): boolean => {
        return !!this.getToken();
    };
}

export default new AuthService();

