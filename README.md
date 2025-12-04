083 896 0006# Multi-Vendor Food Delivery Platform

A comprehensive food delivery platform built with React Native frontend and .NET Core 9 microservices architecture.

## Architecture

- **Frontend:** React Native (iOS/Android) with TypeScript
- **Backend:** .NET Core 9 Web API microservices
- **Message Queue:** RabbitMQ for async communication
- **Database:** PostgreSQL (relational) + MongoDB (document store)
- **Authentication:** ASP.NET Core Identity with JWT
- **AI/ML:** ML.NET for recommendation engine
- **Deployment:** Docker containers with docker-compose

## Project Structure

```
foodie/
├── src/
│   ├── frontend/FoodieApp/          # React Native app
│   ├── backend/                      # .NET microservices
│   │   ├── ApiGateway/              # YARP API Gateway
│   │   ├── IdentityService/         # Authentication & Authorization
│   │   ├── RestaurantService/       # Restaurant management
│   │   ├── OrderService/            # Order processing
│   │   ├── DeliveryService/         # Driver & delivery management
│   │   ├── TrackingService/         # Real-time GPS tracking
│   │   ├── RecommendationService/   # AI recommendations
│   │   ├── NotificationService/     # Push notifications
│   │   └── Shared/                  # Shared libraries
│   └── infrastructure/               # Docker Compose setup
├── tests/                           # Unit & integration tests
└── docs/                            # Documentation
```

## Getting Started

### Prerequisites

- .NET 9 SDK
- Node.js 18+
- Docker & Docker Compose
- PostgreSQL 15
- MongoDB 7
- RabbitMQ 3.12

### Running the Infrastructure

1. Start all infrastructure services:
```bash
cd src/infrastructure
docker-compose up -d
```

This will start:
- PostgreSQL on port 5432
- MongoDB on port 27017
- RabbitMQ on port 5672 (Management UI on 15672)
- Redis on port 6379

### Running Backend Services

1. Navigate to backend directory:
```bash
cd src/backend
```

2. Restore packages:
```bash
dotnet restore
```

3. Run migrations for Identity Service:
```bash
cd FoodiePlatform.IdentityService
dotnet ef migrations add InitialCreate
dotnet ef database update
```

4. Run migrations for Restaurant Service:
```bash
cd ../FoodiePlatform.RestaurantService
dotnet ef migrations add InitialCreate
dotnet ef database update
```

5. Run services (in separate terminals):
```bash
# API Gateway (port 5000)
dotnet run --project FoodiePlatform.ApiGateway

# Identity Service (port 5001)
dotnet run --project FoodiePlatform.IdentityService

# Restaurant Service (port 5002)
dotnet run --project FoodiePlatform.RestaurantService
```

### Running Frontend

1. Navigate to frontend directory:
```bash
cd src/frontend/FoodieApp
```

2. Install dependencies:
```bash
npm install
```

3. Run on iOS:
```bash
npm run ios
```

4. Run on Android:
```bash
npm run android
```

## API Endpoints

### Identity Service (via Gateway: `/api/v1/identity/auth`)
- `POST /register` - Register new user
- `POST /login` - User login
- `GET /me` - Get current user info

### Restaurant Service (via Gateway: `/api/v1/restaurants`)
- `GET /` - Get all restaurants (with optional location filter)
- `GET /{id}` - Get restaurant by ID
- `POST /` - Create restaurant (Vendor/Admin only)
- `PUT /{id}/approve` - Approve restaurant (Admin only)
- `GET /{id}/menu` - Get restaurant menu
- `POST /{id}/menu` - Create/update menu (Vendor/Admin only)

## Features Implemented

### Phase 1: Foundation ✅
- [x] Project structure setup
- [x] Docker Compose configuration
- [x] Identity Service with .NET Identity
- [x] API Gateway with YARP
- [x] React Native project setup with navigation

### Phase 2: Core Features ✅
- [x] Restaurant Service with CRUD operations
- [x] Order Service with basic order flow
- [x] Frontend: Restaurant listing with navigation
- [x] Frontend: Restaurant detail screen with menu display
- [x] Frontend: Cart screen with quantity management
- [x] Frontend: Checkout functionality
- [x] Frontend: Order tracking screen
- [x] Frontend: Enhanced home screen with featured restaurants

### Phase 3: Delivery & Tracking ✅
- [x] Delivery Service with driver management
- [x] Tracking Service with SignalR
- [x] Route optimization algorithm
- [x] Frontend: Real-time tracking screen

### Phase 4: Advanced Features (Pending)
- [ ] Recommendation Service with ML.NET
- [ ] Multi-language support
- [ ] Vendor onboarding workflow
- [ ] Notification Service

## Technology Stack

### Backend
- ASP.NET Core 9 Web API
- Entity Framework Core 9
- PostgreSQL 15
- MongoDB 7
- RabbitMQ 3.12
- SignalR (for real-time)
- ML.NET (for recommendations)
- JWT Authentication

### Frontend
- React Native 0.73
- TypeScript
- Redux Toolkit
- React Navigation
- Axios
- SignalR Client

## Development Notes

- All services use JWT authentication
- RabbitMQ events are published for cross-service communication
- MongoDB is used for document storage (menus, location history)
- PostgreSQL is used for relational data (users, restaurants, orders)
- API Gateway routes requests to appropriate microservices

## License

MIT

