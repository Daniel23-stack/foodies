import apiClient from './apiClient';

export const deliveryService = {
  async getDeliveryByOrderId(orderId: string) {
    return apiClient.get(`/delivery/deliveries/order/${orderId}`);
  },

  async getDelivery(deliveryId: string) {
    return apiClient.get(`/delivery/deliveries/${deliveryId}`);
  },
};

