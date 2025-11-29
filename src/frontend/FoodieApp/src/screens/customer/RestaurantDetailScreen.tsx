import React from 'react';
import {View, Text, StyleSheet} from 'react-native';

const RestaurantDetailScreen = () => {
  return (
    <View style={styles.container}>
      <Text>Restaurant Detail Screen</Text>
    </View>
  );
};

const styles = StyleSheet.create({
  container: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
  },
});

export default RestaurantDetailScreen;

