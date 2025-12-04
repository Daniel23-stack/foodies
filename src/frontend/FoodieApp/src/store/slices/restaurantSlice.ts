import {createSlice, createAsyncThunk} from '@reduxjs/toolkit';
import {restaurantService} from '../../services/api/restaurantService';
import {MenuDocument} from '../../types';

interface Restaurant {
  id: string;
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  status: string;
  rating: number;
}

interface RestaurantState {
  restaurants: Restaurant[];
  selectedRestaurant: Restaurant | null;
  currentMenu: MenuDocument | null;
  isLoading: boolean;
  isLoadingMenu: boolean;
  error: string | null;
}

const initialState: RestaurantState = {
  restaurants: [],
  selectedRestaurant: null,
  currentMenu: null,
  isLoading: false,
  isLoadingMenu: false,
  error: null,
};

export const fetchRestaurants = createAsyncThunk(
  'restaurants/fetchAll',
  async () => {
    const response = await restaurantService.getRestaurants();
    return response.data;
  },
);

export const fetchRestaurantById = createAsyncThunk(
  'restaurants/fetchById',
  async (id: string) => {
    const response = await restaurantService.getRestaurantById(id);
    return response.data;
  },
);

export const fetchRestaurantMenu = createAsyncThunk(
  'restaurants/fetchMenu',
  async (restaurantId: string) => {
    const response = await restaurantService.getRestaurantMenu(restaurantId);
    return response.data;
  },
);

const restaurantSlice = createSlice({
  name: 'restaurants',
  initialState,
  reducers: {
    clearSelectedRestaurant: state => {
      state.selectedRestaurant = null;
      state.currentMenu = null;
    },
  },
  extraReducers: builder => {
    builder
      .addCase(fetchRestaurants.pending, state => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchRestaurants.fulfilled, (state, action) => {
        state.isLoading = false;
        state.restaurants = action.payload;
      })
      .addCase(fetchRestaurants.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.error.message || 'Failed to fetch restaurants';
      })
      .addCase(fetchRestaurantById.fulfilled, (state, action) => {
        state.selectedRestaurant = action.payload;
      })
      .addCase(fetchRestaurantMenu.pending, state => {
        state.isLoadingMenu = true;
        state.error = null;
      })
      .addCase(fetchRestaurantMenu.fulfilled, (state, action) => {
        state.isLoadingMenu = false;
        state.currentMenu = action.payload;
      })
      .addCase(fetchRestaurantMenu.rejected, (state, action) => {
        state.isLoadingMenu = false;
        state.error = action.error.message || 'Failed to fetch menu';
      });
  },
});

export const {clearSelectedRestaurant} = restaurantSlice.actions;
export default restaurantSlice.reducer;

