import apiClient from './apiClient';

export const restaurantService = {
  async getRestaurants() {
    return apiClient.get('/restaurants');
  },

  async getRestaurantById(id: string) {
    return apiClient.get(`/restaurants/${id}`);
  },

  async getRestaurantMenu(restaurantId: string, lang?: string) {
    const params = lang ? {lang} : {};
    return apiClient.get(`/restaurants/${restaurantId}/menu`, {params});
  },
};

