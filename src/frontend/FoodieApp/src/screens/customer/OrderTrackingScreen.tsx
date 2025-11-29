import React from 'react';
import {View, Text, StyleSheet} from 'react-native';

const OrderTrackingScreen = () => {
  return (
    <View style={styles.container}>
      <Text>Order Tracking Screen</Text>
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

export default OrderTrackingScreen;

