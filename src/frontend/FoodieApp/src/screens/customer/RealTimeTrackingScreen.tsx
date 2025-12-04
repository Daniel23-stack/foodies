import React, {useEffect, useState, useRef} from 'react';
import {
  View,
  Text,
  StyleSheet,
  ActivityIndicator,
  Alert,
  TouchableOpacity,
} from 'react-native';
import MapView, {Marker, Polyline} from 'react-native-maps';
import {useRoute, useNavigation} from '@react-navigation/native';
import {deliveryService} from '../../services/api/deliveryService';
import {trackingService} from '../../services/api/trackingService';
import {trackingHub} from '../../services/signalR/trackingHub';

interface LocationData {
  latitude: number;
  longitude: number;
  timestamp: string;
  speed?: number;
  heading?: number;
}

const RealTimeTrackingScreen = () => {
  const route = useRoute();
  const navigation = useNavigation();
  const {orderId} = route.params as {orderId: string};
  const mapRef = useRef<MapView>(null);

  const [delivery, setDelivery] = useState<any>(null);
  const [driverLocation, setDriverLocation] = useState<LocationData | null>(null);
  const [locationHistory, setLocationHistory] = useState<LocationData[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isConnected, setIsConnected] = useState(false);

  useEffect(() => {
    loadDeliveryData();
    connectSignalR();

    return () => {
      disconnectSignalR();
    };
  }, [orderId]);

  const loadDeliveryData = async () => {
    try {
      setIsLoading(true);
      const deliveryResponse = await deliveryService.getDeliveryByOrderId(orderId);
      const deliveryData = deliveryResponse.data;
      setDelivery(deliveryData);

      // Load location history if delivery exists
      if (deliveryData?.id) {
        const historyResponse = await trackingService.getDeliveryLocationHistory(
          deliveryData.id,
        );
        const history = historyResponse.data || [];
        setLocationHistory(
          history.map((loc: any) => ({
            latitude: loc.latitude,
            longitude: loc.longitude,
            timestamp: loc.timestamp,
            speed: loc.speed,
            heading: loc.heading,
          })),
        );

        // Set initial driver location
        if (history.length > 0) {
          const latest = history[history.length - 1];
          setDriverLocation({
            latitude: latest.latitude,
            longitude: latest.longitude,
            timestamp: latest.timestamp,
            speed: latest.speed,
            heading: latest.heading,
          });
        }
      }
    } catch (error: any) {
      Alert.alert('Error', error.message || 'Failed to load delivery data');
    } finally {
      setIsLoading(false);
    }
  };

  const connectSignalR = async () => {
    try {
      await trackingHub.connect();
      setIsConnected(true);

      // Join order group
      await trackingHub.joinOrderGroup(orderId);

      // Listen for location updates
      trackingHub.onLocationUpdated((data) => {
        const newLocation: LocationData = {
          latitude: data.latitude,
          longitude: data.longitude,
          timestamp: data.timestamp,
          speed: data.speed,
          heading: data.heading,
        };

        setDriverLocation(newLocation);
        setLocationHistory((prev) => [...prev, newLocation]);

        // Update map camera to follow driver
        if (mapRef.current) {
          mapRef.current.animateToRegion(
            {
              latitude: data.latitude,
              longitude: data.longitude,
              latitudeDelta: 0.01,
              longitudeDelta: 0.01,
            },
            1000,
          );
        }
      });
    } catch (error: any) {
      console.error('SignalR connection error:', error);
      Alert.alert('Connection Error', 'Failed to connect to real-time tracking');
    }
  };

  const disconnectSignalR = async () => {
    try {
      await trackingHub.leaveOrderGroup(orderId);
      await trackingHub.disconnect();
      setIsConnected(false);
    } catch (error) {
      console.error('SignalR disconnect error:', error);
    }
  };

  const getStatusColor = (status: string): string => {
    switch (status?.toLowerCase()) {
      case 'assigned':
        return '#FFA500';
      case 'pickedup':
      case 'picked_up':
        return '#2196F3';
      case 'intransit':
      case 'in_transit':
        return '#9C27B0';
      case 'delivered':
        return '#4CAF50';
      case 'cancelled':
        return '#F44336';
      default:
        return '#666';
    }
  };

  const formatStatus = (status: string): string => {
    return status
      ?.split(/(?=[A-Z])/)
      .join(' ')
      .toLowerCase()
      .replace(/\b\w/g, (l) => l.toUpperCase()) || 'Unknown';
  };

  const calculateEstimatedTime = (): string => {
    if (!delivery?.estimatedDurationMinutes) {
      return 'Calculating...';
    }
    const minutes = delivery.estimatedDurationMinutes;
    if (minutes < 60) {
      return `${minutes} min`;
    }
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return `${hours}h ${mins}m`;
  };

  if (isLoading) {
    return (
      <View style={styles.centerContainer}>
        <ActivityIndicator size="large" color="#FF6B35" />
        <Text style={styles.loadingText}>Loading tracking data...</Text>
      </View>
    );
  }

  if (!delivery) {
    return (
      <View style={styles.centerContainer}>
        <Text style={styles.errorText}>Delivery not found</Text>
        <TouchableOpacity
          style={styles.button}
          onPress={() => navigation.goBack()}>
          <Text style={styles.buttonText}>Go Back</Text>
        </TouchableOpacity>
      </View>
    );
  }

  const deliveryCoords = delivery.deliveryLatitude && delivery.deliveryLongitude
    ? {
        latitude: delivery.deliveryLatitude,
        longitude: delivery.deliveryLongitude,
      }
    : null;

  const restaurantCoords = delivery.restaurantLatitude && delivery.restaurantLongitude
    ? {
        latitude: delivery.restaurantLatitude,
        longitude: delivery.restaurantLongitude,
      }
    : null;

  const initialRegion = driverLocation
    ? {
        latitude: driverLocation.latitude,
        longitude: driverLocation.longitude,
        latitudeDelta: 0.05,
        longitudeDelta: 0.05,
      }
    : deliveryCoords
    ? {
        latitude: deliveryCoords.latitude,
        longitude: deliveryCoords.longitude,
        latitudeDelta: 0.05,
        longitudeDelta: 0.05,
      }
    : {
        latitude: 0,
        longitude: 0,
        latitudeDelta: 0.05,
        longitudeDelta: 0.05,
      };

  return (
    <View style={styles.container}>
      <MapView
        ref={mapRef}
        style={styles.map}
        initialRegion={initialRegion}
        showsUserLocation={false}
        showsMyLocationButton={false}>
        {/* Restaurant marker */}
        {restaurantCoords && (
          <Marker
            coordinate={restaurantCoords}
            title="Restaurant"
            pinColor="blue"
          />
        )}

        {/* Delivery location marker */}
        {deliveryCoords && (
          <Marker
            coordinate={deliveryCoords}
            title="Delivery Address"
            pinColor="green"
          />
        )}

        {/* Driver location marker */}
        {driverLocation && (
          <Marker
            coordinate={{
              latitude: driverLocation.latitude,
              longitude: driverLocation.longitude,
            }}
            title="Driver"
            pinColor="red"
            rotation={driverLocation.heading || 0}
          />
        )}

        {/* Route polyline */}
        {locationHistory.length > 1 && (
          <Polyline
            coordinates={locationHistory.map((loc) => ({
              latitude: loc.latitude,
              longitude: loc.longitude,
            }))}
            strokeColor="#FF6B35"
            strokeWidth={3}
          />
        )}
      </MapView>

      {/* Info Panel */}
      <View style={styles.infoPanel}>
        <View style={styles.statusRow}>
          <View
            style={[
              styles.statusBadge,
              {backgroundColor: getStatusColor(delivery.status)},
            ]}>
            <Text style={styles.statusText}>
              {formatStatus(delivery.status)}
            </Text>
          </View>
          <View style={styles.connectionIndicator}>
            <View
              style={[
                styles.connectionDot,
                {backgroundColor: isConnected ? '#4CAF50' : '#F44336'},
              ]}
            />
            <Text style={styles.connectionText}>
              {isConnected ? 'Live' : 'Offline'}
            </Text>
          </View>
        </View>

        {delivery.driver && (
          <View style={styles.driverInfo}>
            <Text style={styles.driverName}>
              Driver: {delivery.driver.firstName} {delivery.driver.lastName}
            </Text>
            <Text style={styles.driverVehicle}>
              {delivery.driver.vehicleType}
            </Text>
          </View>
        )}

        <View style={styles.deliveryInfo}>
          <Text style={styles.deliveryAddress}>
            📍 {delivery.deliveryAddress}
          </Text>
          {delivery.estimatedDurationMinutes && (
            <Text style={styles.estimatedTime}>
              ⏱ Estimated: {calculateEstimatedTime()}
            </Text>
          )}
          {delivery.estimatedDistanceKm && (
            <Text style={styles.distance}>
              📏 Distance: {delivery.estimatedDistanceKm.toFixed(2)} km
            </Text>
          )}
        </View>
      </View>
    </View>
  );
};

const styles = StyleSheet.create({
  container: {
    flex: 1,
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
  errorText: {
    fontSize: 18,
    color: '#F44336',
    marginBottom: 20,
  },
  map: {
    flex: 1,
  },
  infoPanel: {
    position: 'absolute',
    bottom: 0,
    left: 0,
    right: 0,
    backgroundColor: '#fff',
    padding: 15,
    borderTopLeftRadius: 20,
    borderTopRightRadius: 20,
    shadowColor: '#000',
    shadowOffset: {width: 0, height: -2},
    shadowOpacity: 0.25,
    shadowRadius: 3.84,
    elevation: 5,
  },
  statusRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 12,
  },
  statusBadge: {
    paddingHorizontal: 12,
    paddingVertical: 6,
    borderRadius: 12,
  },
  statusText: {
    color: '#fff',
    fontSize: 12,
    fontWeight: '600',
  },
  connectionIndicator: {
    flexDirection: 'row',
    alignItems: 'center',
  },
  connectionDot: {
    width: 8,
    height: 8,
    borderRadius: 4,
    marginRight: 6,
  },
  connectionText: {
    fontSize: 12,
    color: '#666',
  },
  driverInfo: {
    marginBottom: 12,
    paddingBottom: 12,
    borderBottomWidth: 1,
    borderBottomColor: '#e0e0e0',
  },
  driverName: {
    fontSize: 16,
    fontWeight: '600',
    color: '#333',
    marginBottom: 4,
  },
  driverVehicle: {
    fontSize: 14,
    color: '#666',
  },
  deliveryInfo: {
    marginTop: 8,
  },
  deliveryAddress: {
    fontSize: 14,
    color: '#333',
    marginBottom: 6,
  },
  estimatedTime: {
    fontSize: 14,
    color: '#666',
    marginBottom: 4,
  },
  distance: {
    fontSize: 14,
    color: '#666',
  },
  button: {
    backgroundColor: '#FF6B35',
    paddingHorizontal: 30,
    paddingVertical: 12,
    borderRadius: 8,
  },
  buttonText: {
    color: '#fff',
    fontSize: 16,
    fontWeight: '600',
  },
});

export default RealTimeTrackingScreen;

