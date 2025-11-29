import apiClient from './apiClient';

export const orderService = {
  async createOrder(orderData: {
    restaurantId: string;
    items: Array<{menuItemId: string; quantity: number; price: number}>;
    deliveryAddress: string;
  }) {
    return apiClient.post('/orders', orderData);
  },

  async getOrders() {
    return apiClient.get('/orders');
  },

  async getOrderById(id: string) {
    return apiClient.get(`/orders/${id}`);
  },

  async cancelOrder(id: string, reason?: string) {
    return apiClient.put(`/orders/${id}/cancel`, {reason});
  },
};

