import axios from 'axios';
import config from '../config';

// Only log in development mode
if (import.meta.env.DEV) {
    console.log('API Base URL:', config.apiBaseUrl);
}

const api = axios.create({
    baseURL: config.apiBaseUrl,
    headers: {
        'Content-Type': 'application/json',
    },
});

// Request interceptor to add token
api.interceptors.request.use(
    (config) => {
        // Only log in development mode
        if (import.meta.env.DEV) {
            console.log('API Request:', config.method?.toUpperCase(), config.url);
            console.log('API Request Data:', config.data);
            // Log headers without sensitive data
            const safeHeaders = { ...config.headers };
            if (safeHeaders.Authorization) {
                safeHeaders.Authorization = '[REDACTED]';
            }
            console.log('API Request Headers:', safeHeaders);
        }
        const token = localStorage.getItem('token');
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => {
        console.error('Request Error:', error);
        return Promise.reject(error);
    }
);

// Response interceptor
api.interceptors.response.use(
    (response) => {
        // Only log in development mode
        if (import.meta.env.DEV) {
            console.log('API Response:', response.status, response.config.url);
        }
        return response;
    },
    (error) => {
        console.error('API Error:', error.response?.status, error.config?.url);
        const data = error.response?.data;

        // Handle 401 Unauthorized - redirect to login
        if (error.response?.status === 401) {
            localStorage.removeItem('token');
            localStorage.removeItem('user');
            delete api.defaults.headers.common['Authorization'];
            // Redirect to login if not already there
            if (window.location.pathname !== '/login') {
                window.location.href = '/login';
            }
        }

        if (data?.errors) {
            console.error('Validation Errors:', data.errors);
        }
        console.error('API Error:', data || error.message);
        return Promise.reject(error);
    }
);

export default api;
