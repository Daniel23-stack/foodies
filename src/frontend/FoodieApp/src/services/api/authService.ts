import apiClient from './apiClient';
import AsyncStorage from '@react-native-async-storage/async-storage';

export const authService = {
  async login(email: string, password: string) {
    const response = await apiClient.post('/identity/auth/login', {
      email,
      password,
    });
    if (response.data.success && response.data.data.token) {
      await AsyncStorage.setItem('authToken', response.data.data.token);
      await AsyncStorage.setItem('refreshToken', response.data.data.refreshToken);
    }
    return response;
  },

  async register(userData: {
    email: string;
    password: string;
    firstName: string;
    lastName: string;
    userType: string;
    phoneNumber?: string;
  }) {
    const response = await apiClient.post('/identity/auth/register', userData);
    if (response.data.success && response.data.data.token) {
      await AsyncStorage.setItem('authToken', response.data.data.token);
      await AsyncStorage.setItem('refreshToken', response.data.data.refreshToken);
    }
    return response;
  },

  async getCurrentUser() {
    return apiClient.get('/identity/auth/me');
  },

  async logout() {
    await AsyncStorage.removeItem('authToken');
    await AsyncStorage.removeItem('refreshToken');
  },
};

