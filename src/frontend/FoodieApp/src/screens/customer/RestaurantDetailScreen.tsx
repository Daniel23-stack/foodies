import React, {useEffect} from 'react';
import {
  View,
  Text,
  StyleSheet,
  ScrollView,
  TouchableOpacity,
  ActivityIndicator,
  Alert,
} from 'react-native';
import {useRoute, useNavigation} from '@react-navigation/native';
import {useDispatch, useSelector} from 'react-redux';
import {RootState} from '../../store';
import {
  fetchRestaurantById,
  fetchRestaurantMenu,
} from '../../store/slices/restaurantSlice';
import {addItem} from '../../store/slices/cartSlice';
import {MenuItem} from '../../types';

const RestaurantDetailScreen = () => {
  const route = useRoute();
  const navigation = useNavigation();
  const dispatch = useDispatch();
  const {restaurantId} = route.params as {restaurantId: string};

  const {selectedRestaurant, currentMenu, isLoading, isLoadingMenu} =
    useSelector((state: RootState) => state.restaurants);

  useEffect(() => {
    if (restaurantId) {
      dispatch(fetchRestaurantById(restaurantId));
      dispatch(fetchRestaurantMenu(restaurantId));
    }
  }, [restaurantId, dispatch]);

  useEffect(() => {
    if (selectedRestaurant) {
      navigation.setOptions({
        title: selectedRestaurant.name,
      });
    }
  }, [selectedRestaurant, navigation]);

  const handleAddToCart = (item: MenuItem) => {
    if (!item.isAvailable) {
      Alert.alert('Not Available', 'This item is currently not available');
      return;
    }

    const itemName = item.name['en'] || item.name[Object.keys(item.name)[0]];
    const itemDescription =
      item.description['en'] || item.description[Object.keys(item.description)[0]];

    dispatch(
      addItem({
        item: {
          menuItemId: item.id,
          name: itemName,
          price: item.price,
          quantity: 1,
          imageUrl: item.imageUrl,
        },
        restaurantId: restaurantId,
      }),
    );

    Alert.alert('Added to Cart', `${itemName} added to cart`);
  };

  const getLocalizedText = (
    textObj: Record<string, string>,
    lang: string = 'en',
  ): string => {
    return textObj[lang] || textObj[Object.keys(textObj)[0]] || '';
  };

  if (isLoading || !selectedRestaurant) {
    return (
      <View style={styles.centerContainer}>
        <ActivityIndicator size="large" color="#FF6B35" />
        <Text style={styles.loadingText}>Loading restaurant...</Text>
      </View>
    );
  }

  return (
    <ScrollView style={styles.container}>
      {/* Restaurant Info */}
      <View style={styles.restaurantInfo}>
        <Text style={styles.restaurantName}>{selectedRestaurant.name}</Text>
        <Text style={styles.restaurantAddress}>{selectedRestaurant.address}</Text>
        <View style={styles.ratingContainer}>
          <Text style={styles.rating}>
            ⭐ {selectedRestaurant.rating.toFixed(1)} / 5.0
          </Text>
        </View>
      </View>

      {/* Menu Section */}
      <View style={styles.menuSection}>
        <Text style={styles.menuTitle}>Menu</Text>
        {isLoadingMenu ? (
          <View style={styles.centerContainer}>
            <ActivityIndicator size="small" color="#FF6B35" />
            <Text style={styles.loadingText}>Loading menu...</Text>
          </View>
        ) : currentMenu && currentMenu.categories.length > 0 ? (
          currentMenu.categories.map(category => (
            <View key={category.id} style={styles.categorySection}>
              <Text style={styles.categoryName}>
                {getLocalizedText(category.name)}
              </Text>
              {category.items.map(item => (
                <View key={item.id} style={styles.menuItem}>
                  {item.imageUrl && (
                    <View style={styles.menuItemImagePlaceholder}>
                      <Text style={styles.imagePlaceholderText}>📷</Text>
                    </View>
                  )}
                  <View style={styles.menuItemInfo}>
                    <View style={styles.menuItemHeader}>
                      <Text style={styles.menuItemName}>
                        {getLocalizedText(item.name)}
                      </Text>
                      {!item.isAvailable && (
                        <Text style={styles.unavailableLabel}>Unavailable</Text>
                      )}
                    </View>
                    {getLocalizedText(item.description) && (
                      <Text style={styles.menuItemDescription}>
                        {getLocalizedText(item.description)}
                      </Text>
                    )}
                    <View style={styles.menuItemFooter}>
                      <Text style={styles.menuItemPrice}>
                        ${item.price.toFixed(2)}
                      </Text>
                      {item.preparationTimeMinutes > 0 && (
                        <Text style={styles.prepTime}>
                          ⏱ {item.preparationTimeMinutes} min
                        </Text>
                      )}
                    </View>
                  </View>
                  <TouchableOpacity
                    style={[
                      styles.addButton,
                      !item.isAvailable && styles.addButtonDisabled,
                    ]}
                    onPress={() => handleAddToCart(item)}
                    disabled={!item.isAvailable}>
                    <Text style={styles.addButtonText}>+</Text>
                  </TouchableOpacity>
                </View>
              ))}
            </View>
          ))
        ) : (
          <View style={styles.emptyMenu}>
            <Text style={styles.emptyMenuText}>No menu available</Text>
          </View>
        )}
      </View>
    </ScrollView>
  );
};

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f5f5f5',
  },
  centerContainer: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
    padding: 20,
  },
  loadingText: {
    marginTop: 10,
    color: '#666',
  },
  restaurantInfo: {
    backgroundColor: '#fff',
    padding: 20,
    borderBottomWidth: 1,
    borderBottomColor: '#e0e0e0',
  },
  restaurantName: {
    fontSize: 24,
    fontWeight: 'bold',
    color: '#333',
    marginBottom: 8,
  },
  restaurantAddress: {
    fontSize: 16,
    color: '#666',
    marginBottom: 12,
  },
  ratingContainer: {
    flexDirection: 'row',
    alignItems: 'center',
  },
  rating: {
    fontSize: 16,
    color: '#FF6B35',
    fontWeight: '600',
  },
  menuSection: {
    padding: 15,
  },
  menuTitle: {
    fontSize: 22,
    fontWeight: 'bold',
    color: '#333',
    marginBottom: 15,
  },
  categorySection: {
    marginBottom: 25,
  },
  categoryName: {
    fontSize: 20,
    fontWeight: '600',
    color: '#333',
    marginBottom: 12,
    paddingBottom: 8,
    borderBottomWidth: 2,
    borderBottomColor: '#FF6B35',
  },
  menuItem: {
    backgroundColor: '#fff',
    borderRadius: 8,
    padding: 15,
    marginBottom: 12,
    flexDirection: 'row',
    shadowColor: '#000',
    shadowOffset: {width: 0, height: 1},
    shadowOpacity: 0.1,
    shadowRadius: 2,
    elevation: 2,
  },
  menuItemImagePlaceholder: {
    width: 80,
    height: 80,
    backgroundColor: '#f0f0f0',
    borderRadius: 8,
    justifyContent: 'center',
    alignItems: 'center',
    marginRight: 12,
  },
  imagePlaceholderText: {
    fontSize: 24,
  },
  menuItemInfo: {
    flex: 1,
  },
  menuItemHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    marginBottom: 4,
  },
  menuItemName: {
    fontSize: 18,
    fontWeight: '600',
    color: '#333',
    flex: 1,
  },
  unavailableLabel: {
    fontSize: 12,
    color: '#ff4444',
    fontWeight: '600',
    marginLeft: 8,
  },
  menuItemDescription: {
    fontSize: 14,
    color: '#666',
    marginBottom: 8,
    lineHeight: 20,
  },
  menuItemFooter: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  menuItemPrice: {
    fontSize: 18,
    fontWeight: 'bold',
    color: '#FF6B35',
  },
  prepTime: {
    fontSize: 12,
    color: '#999',
  },
  addButton: {
    width: 40,
    height: 40,
    borderRadius: 20,
    backgroundColor: '#FF6B35',
    justifyContent: 'center',
    alignItems: 'center',
    marginLeft: 10,
  },
  addButtonDisabled: {
    backgroundColor: '#ccc',
  },
  addButtonText: {
    color: '#fff',
    fontSize: 24,
    fontWeight: 'bold',
  },
  emptyMenu: {
    padding: 40,
    alignItems: 'center',
  },
  emptyMenuText: {
    fontSize: 16,
    color: '#999',
  },
});

export default RestaurantDetailScreen;
