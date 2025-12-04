import * as signalR from '@microsoft/signalr';
import AsyncStorage from '@react-native-async-storage/async-storage';

const API_BASE_URL = __DEV__
  ? 'http://localhost:5000'
  : 'https://api.foodieplatform.com';

class TrackingHubService {
  private connection: signalR.HubConnection | null = null;

  async connect(): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) {
      return;
    }

    const token = await AsyncStorage.getItem('authToken');

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${API_BASE_URL}/trackinghub`, {
        accessTokenFactory: () => token || '',
      })
      .withAutomaticReconnect()
      .build();

    this.connection.onreconnecting(() => {
      console.log('SignalR reconnecting...');
    });

    this.connection.onreconnected(() => {
      console.log('SignalR reconnected');
    });

    this.connection.onclose((error) => {
      console.log('SignalR connection closed', error);
    });

    try {
      await this.connection.start();
      console.log('SignalR connected');
    } catch (error) {
      console.error('SignalR connection error:', error);
      throw error;
    }
  }

  async disconnect(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
    }
  }

  async joinOrderGroup(orderId: string): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) {
      await this.connection.invoke('JoinOrderGroup', orderId);
    }
  }

  async leaveOrderGroup(orderId: string): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) {
      await this.connection.invoke('LeaveOrderGroup', orderId);
    }
  }

  onLocationUpdated(callback: (data: {
    driverId: string;
    latitude: number;
    longitude: number;
    timestamp: string;
    speed?: number;
    heading?: number;
  }) => void): void {
    if (this.connection) {
      this.connection.on('LocationUpdated', callback);
    }
  }

  offLocationUpdated(callback: (data: any) => void): void {
    if (this.connection) {
      this.connection.off('LocationUpdated', callback);
    }
  }

  getConnectionState(): signalR.HubConnectionState {
    return this.connection?.state || signalR.HubConnectionState.Disconnected;
  }
}

export const trackingHub = new TrackingHubService();

