import apiClient from './apiClient';

export const trackingService = {
  async getDeliveryLocationHistory(deliveryId: string) {
    return apiClient.get(`/tracking/delivery/${deliveryId}/history`);
  },

  async getLatestLocation(driverId: string) {
    return apiClient.get(`/tracking/driver/${driverId}/latest`);
  },
};

