import {createSlice, createAsyncThunk} from '@reduxjs/toolkit';
import {restaurantService} from '../../services/api/restaurantService';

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
  isLoading: boolean;
  error: string | null;
}

const initialState: RestaurantState = {
  restaurants: [],
  selectedRestaurant: null,
  isLoading: false,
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

const restaurantSlice = createSlice({
  name: 'restaurants',
  initialState,
  reducers: {
    clearSelectedRestaurant: state => {
      state.selectedRestaurant = null;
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
      });
  },
});

export const {clearSelectedRestaurant} = restaurantSlice.actions;
export default restaurantSlice.reducer;

