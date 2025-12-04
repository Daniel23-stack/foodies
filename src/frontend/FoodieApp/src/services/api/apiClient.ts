import axios from 'axios';
import AsyncStorage from '@react-native-async-storage/async-storage';

const API_BASE_URL = __DEV__
  ? 'http://localhost:5000/api/v1'
  : 'https://api.foodieplatform.com/api/v1';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request interceptor to add auth token
apiClient.interceptors.request.use(
  async config => {
    const token = await AsyncStorage.getItem('authToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  error => {
    return Promise.reject(error);
  },
);

// Response interceptor for error handling and ApiResponse unwrapping
apiClient.interceptors.response.use(
  response => {
    // Unwrap ApiResponse<T> structure
    if (response.data && typeof response.data === 'object' && 'success' in response.data) {
      if (response.data.success && response.data.data !== undefined) {
        // Return the unwrapped data
        return {...response, data: response.data.data};
      } else if (!response.data.success) {
        // Handle API error response
        const error = new Error(response.data.message || 'API request failed');
        (error as any).response = {
          ...response,
          data: response.data,
          status: response.status,
        };
        return Promise.reject(error);
      }
    }
    return response;
  },
  async error => {
    if (error.response?.status === 401) {
      // Handle unauthorized - clear token and redirect to login
      await AsyncStorage.removeItem('authToken');
    }
    // Unwrap ApiResponse error if present
    if (error.response?.data && typeof error.response.data === 'object' && 'success' in error.response.data) {
      const apiError = error.response.data;
      if (!apiError.success) {
        error.message = apiError.message || error.message;
        error.errors = apiError.errors;
      }
    }
    return Promise.reject(error);
  },
);

export default apiClient;

