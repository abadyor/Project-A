// Test API Connection
import api from '../lib/axios';

// Test function to verify API connection
export const testApiConnection = async () => {
    try {
        console.log('Testing API connection...');
        const response = await api.get('/Reports/available');
        console.log('API Connection successful:', response.data);
        return response.data;
    } catch (error) {
        console.error('API Connection failed:', error);
        throw error;
    }
};
