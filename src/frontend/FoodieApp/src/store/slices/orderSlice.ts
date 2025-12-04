import {createSlice, createAsyncThunk} from '@reduxjs/toolkit';
import {orderService} from '../../services/api/orderService';

interface Order {
  id: string;
  customerId: string;
  restaurantId: string;
  status: string;
  totalAmount: number;
  createdAt: string;
  deliveryAddress: string;
}

interface OrderState {
  orders: Order[];
  currentOrder: Order | null;
  isLoading: boolean;
  error: string | null;
}

const initialState: OrderState = {
  orders: [],
  currentOrder: null,
  isLoading: false,
  error: null,
};

export const createOrder = createAsyncThunk(
  'orders/create',
  async (orderData: {
    restaurantId: string;
    items: Array<{menuItemId: string; quantity: number; price: number}>;
    deliveryAddress: string;
  }) => {
    const response = await orderService.createOrder(orderData);
    return response.data;
  },
);

export const fetchOrders = createAsyncThunk('orders/fetchAll', async () => {
  const response = await orderService.getOrders();
  return response.data;
});

const orderSlice = createSlice({
  name: 'orders',
  initialState,
  reducers: {
    setCurrentOrder: (state, action) => {
      state.currentOrder = action.payload;
    },
  },
  extraReducers: builder => {
    builder
      .addCase(createOrder.pending, state => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(createOrder.fulfilled, (state, action) => {
        state.isLoading = false;
        state.currentOrder = action.payload;
        state.orders.unshift(action.payload);
      })
      .addCase(createOrder.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.error.message || 'Failed to create order';
      })
      .addCase(fetchOrders.pending, state => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchOrders.fulfilled, (state, action) => {
        state.isLoading = false;
        state.orders = action.payload;
      })
      .addCase(fetchOrders.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.error.message || 'Failed to fetch orders';
      });
  },
});

export const {setCurrentOrder} = orderSlice.actions;
export default orderSlice.reducer;

