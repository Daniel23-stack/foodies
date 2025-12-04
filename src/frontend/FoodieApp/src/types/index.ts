// Menu Types (matching backend MenuDocument structure)
export interface MenuDocument {
  id: string;
  restaurantId: string;
  categories: MenuCategory[];
  createdAt: string;
  updatedAt: string;
}

export interface MenuCategory {
  id: string;
  name: Record<string, string>; // Multi-language support
  items: MenuItem[];
}

export interface MenuItem {
  id: string;
  name: Record<string, string>; // Multi-language support
  description: Record<string, string>; // Multi-language support
  price: number;
  imageUrl?: string;
  isAvailable: boolean;
  preparationTimeMinutes: number;
}

// Order Types (matching backend OrderResponse structure)
export interface OrderResponse {
  id: string;
  customerId: string;
  restaurantId: string;
  status: string;
  totalAmount: number;
  deliveryAddress: string;
  deliveryLatitude?: number;
  deliveryLongitude?: number;
  createdAt: string;
  updatedAt?: string;
  driverId?: string;
  items: OrderItemResponse[];
}

export interface OrderItemResponse {
  id: string;
  menuItemId: string;
  itemName: string;
  quantity: number;
  price: number;
}

// Restaurant Types
export interface Restaurant {
  id: string;
  vendorId: string;
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  status: string;
  rating: number;
  totalReviews: number;
  createdAt: string;
  hours?: RestaurantHours[];
}

export interface RestaurantHours {
  dayOfWeek: number;
  openTime: string;
  closeTime: string;
  isClosed: boolean;
}

