# Order Management System (OMS)

A complete, production-ready, full-stack Order Management System built with Angular 18, .NET 8, PostgreSQL, and Keycloak authentication.

## Architecture Overview

### Technology Stack
- **Frontend**: Angular 18.2.0 with Angular Material
- **Backend**: ASP.NET Core 9.0 Web API
- **Database**: PostgreSQL 16
- **Authentication**: Keycloak with OAuth 2.0 Authorization Code Flow with PKCE
- **Containerization**: Docker Compose

### Design Patterns
- Repository Pattern with Unit of Work
- Data Transfer Objects (DTOs) with AutoMapper
- Dependency Injection
- Global Exception Handling
- Role-Based Authorization

### Security
- JWT Bearer Token Authentication
- PKCE (Proof Key for Code Exchange) for frontend
- Role-based access control with 4 roles: `admin`, `supervisor`, `operative`, `customer`
- HTTPS enforced
- CORS configuration

## Prerequisites

Before running this application, ensure you have the following installed:

- **.NET 8 SDK** or later
- **Node.js** 18.x or later with npm
- **Docker Desktop** (for PostgreSQL and Keycloak)
- **Git** (optional)

## Project Structure

```
order-manager/
├── backend/
│   └── OrderManagement.API/          # .NET 8 Web API
│       ├── Controllers/               # REST API endpoints
│       ├── Data/                      # EF Core DbContext
│       ├── DTOs/                      # Data Transfer Objects
│       ├── Middleware/                # Global exception handler
│       ├── Models/                    # Domain entities
│       ├── Repositories/              # Repository pattern
│       └── Services/                  # Business logic
├── frontend/
│   └── src/
│       ├── app/
│       │   ├── core/                  # Guards, services, models
│       │   └── features/              # Feature modules (Orders, Users)
│       └── environments/              # Environment configs
├── docker-compose.yml                 # PostgreSQL + Keycloak
└── keycloak-realm-export.json        # Keycloak realm configuration
```

## Setup Instructions

### 1. Start Infrastructure Services

Start PostgreSQL and Keycloak using Docker Compose:

```powershell
cd c:\source\roberto\order-manager
docker-compose up -d
```

**Services:**
- PostgreSQL: `localhost:5432`
- Keycloak: `http://localhost:8080`

### 2. Configure Keycloak

#### Option A: Import Realm (Recommended)

1. Access Keycloak Admin Console: `http://localhost:8080`
2. Login with credentials:
   - Username: `admin`
   - Password: `admin`
3. Click **"Create Realm"** → **"Browse"** → Select `keycloak-realm-export.json`
4. Click **"Create"**

The realm includes:
- **Realm Name**: `OMS-Realm`
- **4 Roles**: `admin`, `supervisor`, `operative`, `customer`
- **2 Clients**:
  - `oms-frontend` (Public, PKCE enabled)
  - `oms-backend` (Bearer-only)
- **4 Test Users**:
  - `admin_user` / `admin123` (admin role)
  - `supervisor_user` / `supervisor123` (supervisor role)
  - `operative_user` / `operative123` (operative role)
  - `customer_user` / `customer123` (customer role)

#### Option B: Manual Configuration

If you prefer manual setup:

1. Create a new realm: `OMS-Realm`
2. Create realm roles: `admin`, `supervisor`, `operative`, `customer`
3. Create client `oms-frontend`:
   - Client Protocol: `openid-connect`
   - Access Type: `public`
   - Valid Redirect URIs: `http://localhost:4200/*`
   - Web Origins: `http://localhost:4200`
   - Advanced Settings → Proof Key for Code Exchange: `S256`
4. Create client `oms-backend`:
   - Access Type: `bearer-only`
5. Create users and assign roles

### 3. Configure Backend

1. Navigate to backend directory:
```powershell
cd backend\OrderManagement.API
```

2. Update `appsettings.json` (or use the template values):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=OrderManagementDB;Username=postgres;Password=postgres"
  },
  "Keycloak": {
    "Authority": "http://localhost:8080/realms/OMS-Realm",
    "Realm": "OMS-Realm",
    "Resource": "oms-backend"
  },
  "AllowedOrigins": "http://localhost:4200"
}
```

3. Apply database migration:
```powershell
dotnet ef database update
```

4. Run the backend:
```powershell
dotnet run
```

Backend will be available at: `http://localhost:5000` and `https://localhost:5001`

### 4. Configure Frontend

1. Navigate to frontend directory:
```powershell
cd ..\..\frontend
```

2. Install dependencies (if not already done):
```powershell
npm install
```

3. Verify `src/environments/environment.development.ts`:
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api',
  keycloak: {
    url: 'http://localhost:8080',
    realm: 'OMS-Realm',
    clientId: 'oms-frontend'
  }
};
```

4. Start the Angular development server:
```powershell
npm start
```

Frontend will be available at: `http://localhost:4200`

## API Endpoints

### Orders Controller (`/api/orders`)

| Method | Endpoint | Description | Required Roles |
|--------|----------|-------------|----------------|
| GET | `/api/orders` | Get all orders | All authenticated |
| GET | `/api/orders/{id}` | Get order by ID | All authenticated |
| POST | `/api/orders` | Create new order | All authenticated |
| PUT | `/api/orders/{id}` | Update order | All authenticated |
| DELETE | `/api/orders/{id}` | Delete order | `admin`, `supervisor` |
| PUT | `/api/orders/{id}/assign` | Assign order to user | `admin`, `supervisor` |
| PUT | `/api/orders/{id}/status` | Update order status | `admin`, `supervisor`, `operative` |

### Comments Controller (`/api/comments`)

| Method | Endpoint | Description | Required Roles |
|--------|----------|-------------|----------------|
| GET | `/api/comments/order/{orderId}` | Get all comments for order | All authenticated |
| POST | `/api/comments` | Add comment to order | All authenticated |

### Users Controller (`/api/users`)

| Method | Endpoint | Description | Required Roles |
|--------|----------|-------------|----------------|
| GET | `/api/users` | Get all users from Keycloak | `admin` only |
| POST | `/api/users` | Create new user in Keycloak | `admin` only |
| PUT | `/api/users/{id}/roles` | Update user roles | `admin` only |
| POST | `/api/users/{id}/enable` | Enable user | `admin` only |
| POST | `/api/users/{id}/disable` | Disable user | `admin` only |

## Permission Matrix

| Feature | Admin | Supervisor | Operative | Customer |
|---------|-------|------------|-----------|----------|
| View Orders | ✅ | ✅ | ✅ | ✅ |
| Create Order | ✅ | ✅ | ✅ | ✅ |
| Update Order | ✅ | ✅ | ✅ | ✅ |
| Delete Order | ✅ | ✅ | ❌ | ❌ |
| Assign Order | ✅ | ✅ | ❌ | ❌ |
| Change Status | ✅ | ✅ | ✅ | ❌ |
| Add Comment | ✅ | ✅ | ✅ | ✅ |
| User Management | ✅ | ❌ | ❌ | ❌ |

## Testing the Application

### 1. Login

Navigate to `http://localhost:4200` and you'll be redirected to Keycloak login.

Use one of the test users:
- **Admin**: `admin_user` / `admin123`
- **Supervisor**: `supervisor_user` / `supervisor123`
- **Operative**: `operative_user` / `operative123`
- **Customer**: `customer_user` / `customer123`

### 2. Test Features

**All Users:**
- View orders list
- Create new order
- View order details
- Add comments

**Admin/Supervisor:**
- Assign orders to users
- Delete orders

**Admin/Supervisor/Operative:**
- Change order status (New, In Progress, Completed)

**Admin Only:**
- Access User Management
- Create users
- Enable/disable users

## Logging

The backend uses Serilog for structured logging:

- **Console**: Real-time logging output
- **File**: `Logs/log-.txt` (daily rolling files)

Log levels: Information, Warning, Error

## Troubleshooting

### Backend won't start
- Ensure PostgreSQL is running: `docker ps`
- Check connection string in `appsettings.json`
- Verify Keycloak is accessible at `http://localhost:8080`

### Frontend can't authenticate
- Verify Keycloak realm `OMS-Realm` exists
- Check client `oms-frontend` configuration
- Ensure Valid Redirect URIs includes `http://localhost:4200/*`
- Check browser console for errors

### Database migration fails
- Ensure PostgreSQL container is running
- Check credentials in connection string
- Run `dotnet ef database update --verbose` for details

### 401 Unauthorized errors
- Verify user has correct roles assigned in Keycloak
- Check JWT token in browser DevTools (Application → Storage)
- Ensure backend `Keycloak:Authority` matches frontend realm URL

## Development

### Backend Development

```powershell
cd backend\OrderManagement.API
dotnet watch run
```

### Frontend Development

```powershell
cd frontend
ng serve --open
```

### Database Migrations

Create new migration:
```powershell
dotnet ef migrations add MigrationName
```

Apply migration:
```powershell
dotnet ef database update
```

## Production Deployment

### Backend
1. Update `appsettings.Production.json` with production values
2. Set `ASPNETCORE_ENVIRONMENT=Production`
3. Build: `dotnet publish -c Release`
4. Deploy to hosting service (Azure App Service, AWS, etc.)

### Frontend
1. Update `environment.ts` with production URLs
2. Build: `ng build --configuration production`
3. Deploy `dist/frontend` to web server (Nginx, IIS, etc.)

### Database
1. Use managed PostgreSQL service (Azure Database, AWS RDS)
2. Apply migrations in production environment
3. Configure connection strings securely (Azure Key Vault, AWS Secrets Manager)

### Keycloak
1. Deploy Keycloak in production mode
2. Configure proper SSL/TLS certificates
3. Update redirect URIs to production URLs
4. Enable production-ready features (clustering, database backend)

## License

This project is for educational/demonstration purposes.

## Support

For issues or questions, please check:
- Backend logs in `Logs/` directory
- Frontend console in browser DevTools
- Keycloak admin console for authentication issues
