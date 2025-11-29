import React, {useEffect} from 'react';
import {View, Text, StyleSheet, FlatList} from 'react-native';
import {useDispatch, useSelector} from 'react-redux';
import {fetchRestaurants} from '../../store/slices/restaurantSlice';
import {RootState} from '../../store';

const RestaurantListScreen = () => {
  const dispatch = useDispatch();
  const {restaurants, isLoading} = useSelector(
    (state: RootState) => state.restaurants,
  );

  useEffect(() => {
    dispatch(fetchRestaurants());
  }, [dispatch]);

  if (isLoading) {
    return (
      <View style={styles.container}>
        <Text>Loading restaurants...</Text>
      </View>
    );
  }

  return (
    <View style={styles.container}>
      <FlatList
        data={restaurants}
        keyExtractor={item => item.id}
        renderItem={({item}) => (
          <View style={styles.restaurantCard}>
            <Text style={styles.restaurantName}>{item.name}</Text>
            <Text style={styles.restaurantAddress}>{item.address}</Text>
            <Text style={styles.restaurantRating}>Rating: {item.rating}/5</Text>
          </View>
        )}
        ListEmptyComponent={
          <Text style={styles.emptyText}>No restaurants available</Text>
        }
      />
    </View>
  );
};

const styles = StyleSheet.create({
  container: {
    flex: 1,
    padding: 15,
  },
  restaurantCard: {
    backgroundColor: '#fff',
    padding: 15,
    marginBottom: 10,
    borderRadius: 8,
    borderWidth: 1,
    borderColor: '#ddd',
  },
  restaurantName: {
    fontSize: 18,
    fontWeight: 'bold',
    marginBottom: 5,
  },
  restaurantAddress: {
    fontSize: 14,
    color: '#666',
    marginBottom: 5,
  },
  restaurantRating: {
    fontSize: 14,
    color: '#FF6B35',
  },
  emptyText: {
    textAlign: 'center',
    marginTop: 50,
    fontSize: 16,
    color: '#666',
  },
});

export default RestaurantListScreen;

