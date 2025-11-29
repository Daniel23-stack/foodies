import {createSlice, PayloadAction} from '@reduxjs/toolkit';

interface CartItem {
  menuItemId: string;
  name: string;
  price: number;
  quantity: number;
  imageUrl?: string;
}

interface CartState {
  items: CartItem[];
  restaurantId: string | null;
}

const initialState: CartState = {
  items: [],
  restaurantId: null,
};

const cartSlice = createSlice({
  name: 'cart',
  initialState,
  reducers: {
    addItem: (state, action: PayloadAction<{item: CartItem; restaurantId: string}>) => {
      if (state.restaurantId && state.restaurantId !== action.payload.restaurantId) {
        // Clear cart if adding from different restaurant
        state.items = [];
      }
      state.restaurantId = action.payload.restaurantId;

      const existingItem = state.items.find(
        item => item.menuItemId === action.payload.item.menuItemId,
      );
      if (existingItem) {
        existingItem.quantity += action.payload.item.quantity;
      } else {
        state.items.push(action.payload.item);
      }
    },
    removeItem: (state, action: PayloadAction<string>) => {
      state.items = state.items.filter(item => item.menuItemId !== action.payload);
    },
    updateQuantity: (
      state,
      action: PayloadAction<{menuItemId: string; quantity: number}>,
    ) => {
      const item = state.items.find(item => item.menuItemId === action.payload.menuItemId);
      if (item) {
        if (action.payload.quantity <= 0) {
          state.items = state.items.filter(
            item => item.menuItemId !== action.payload.menuItemId,
          );
        } else {
          item.quantity = action.payload.quantity;
        }
      }
    },
    clearCart: state => {
      state.items = [];
      state.restaurantId = null;
    },
  },
});

export const {addItem, removeItem, updateQuantity, clearCart} = cartSlice.actions;
export default cartSlice.reducer;

