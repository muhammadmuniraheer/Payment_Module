# Payment Module - Flexischools Ordering API

This project implements a canteen ordering system with payment processing functionality integrated into the Payment_Module solution.

## Project Structure

```
Payment_Module/
├── Controllers/
│   ├── HomeController.cs          # MVC Home controller
│   └── OrdersController.cs        # API controller for orders
├── Domain/
│   ├── Entities/
│   │   ├── Parent.cs              # Parent entity
│   │   ├── Student.cs             # Student entity
│   │   ├── Canteen.cs             # Canteen entity
│   │   ├── MenuItem.cs            # Menu item entity
│   │   ├── Order.cs               # Order entity
│   │   ├── OrderItem.cs           # Order item entity
│   │   └── IdempotencyRecord.cs   # Idempotency tracking
│   └── Enums/
│       └── OrderStatus.cs         # Order status enum
├── DTOs/
│   ├── CreateOrderRequest.cs      # Order creation request
│   ├── OrderResponse.cs           # Order response
│   └── ErrorResponse.cs           # Error response
├── Data/
│   └── ApplicationDbContext.cs    # EF Core DbContext
├── Application/
│   ├── Commands/
│   │   ├── CreateOrderCommand.cs
│   │   └── CreateOrderCommandHandler.cs
│   └── Queries/
│       ├── GetOrderByIdQuery.cs
│       └── GetOrderByIdQueryHandler.cs
├── Models/                        # MVC models
├── Views/                         # MVC views
└── wwwroot/                       # Static files
```

## Features

### Business Logic
- **Cut-off Time Validation**: Orders must be placed before the canteen's daily cut-off time
- **Stock Management**: Validates and reduces available stock for menu items
- **Allergen Checking**: Prevents ordering items containing student allergens
- **Wallet Balance**: Validates sufficient funds before order placement
- **Idempotency**: Prevents duplicate orders using idempotency keys

### Technical Features
- **CQRS Pattern**: Separates read and write operations using MediatR
- **Clean Architecture**: Domain, Application, and Infrastructure layers
- **Entity Framework Core**: Database access with SQL Server
- **Swagger/OpenAPI**: API documentation and testing interface
- **Transaction Management**: Ensures data consistency

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or VS Code

### Installation

1. **Restore NuGet packages**:
   ```bash
   dotnet restore
   ```

2. **Update the database connection string** in `appsettings.json` if needed:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PaymentModuleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

3. **Create and apply database migrations**:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

5. **Access the application**:
   - MVC UI: `https://localhost:5001`
   - Swagger API: `https://localhost:5001/swagger`

## API Endpoints

### Create Order
**POST** `/api/orders`

Creates a new canteen order with validation.

**Headers**:
- `Idempotency-Key` (optional): Unique key to prevent duplicate orders

**Request Body**:
```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 1,
      "quantity": 2
    },
    {
      "menuItemId": 3,
      "quantity": 1
    }
  ]
}
```

**Response** (201 Created):
```json
{
  "orderId": 1,
  "parentId": 1,
  "parentName": "John Doe",
  "studentId": 1,
  "studentName": "Jane Doe",
  "canteenId": 1,
  "canteenName": "Main Campus Canteen",
  "fulfilmentDate": "2026-04-19T00:00:00",
  "totalAmount": 14.00,
  "status": "Placed",
  "createdAt": "2026-04-19T14:30:00Z",
  "items": [
    {
      "menuItemId": 1,
      "menuItemName": "Chicken Sandwich",
      "quantity": 2,
      "unitPrice": 5.50,
      "lineTotal": 11.00
    },
    {
      "menuItemId": 3,
      "menuItemName": "Apple Juice",
      "quantity": 1,
      "unitPrice": 3.00,
      "lineTotal": 3.00
    }
  ]
}
```

### Get Order by ID
**GET** `/api/orders/{id}`

Retrieves order details by ID.

**Response** (200 OK):
Same structure as Create Order response.

## Seed Data

The application includes seed data for testing:

- **Parent**: John Doe (ID: 1, Wallet: $100.00)
- **Student**: Jane Doe (ID: 1, Allergens: nuts)
- **Canteen**: Main Campus Canteen (ID: 1, Cut-off: 9:30 AM)
- **Menu Items**:
  - Chicken Sandwich ($5.50, Stock: 50)
  - Peanut Butter Cookie ($2.00, Stock: 100, Contains: nuts)
  - Apple Juice ($3.00, Stock: 75)
  - Vegetarian Wrap ($6.00, Stock: 30)
  - Fruit Salad ($4.50, Unlimited stock)

## Testing Scenarios

### Successful Order
```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "parentId": 1,
    "studentId": 1,
    "canteenId": 1,
    "fulfilmentDate": "2026-04-19",
    "items": [{"menuItemId": 1, "quantity": 1}]
  }'
```

### Allergen Conflict (Should Fail)
```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "parentId": 1,
    "studentId": 1,
    "canteenId": 1,
    "fulfilmentDate": "2026-04-19",
    "items": [{"menuItemId": 2, "quantity": 1}]
  }'
```

### Idempotency Test
```bash
# First request
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: test-key-123" \
  -d '{
    "parentId": 1,
    "studentId": 1,
    "canteenId": 1,
    "fulfilmentDate": "2026-04-19",
    "items": [{"menuItemId": 3, "quantity": 1}]
  }'

# Second request with same key (should return same order)
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: test-key-123" \
  -d '{
    "parentId": 1,
    "studentId": 1,
    "canteenId": 1,
    "fulfilmentDate": "2026-04-19",
    "items": [{"menuItemId": 3, "quantity": 1}]
  }'
```

## Database Migrations

To create a new migration after model changes:
```bash
dotnet ef migrations add MigrationName
```

To update the database:
```bash
dotnet ef database update
```

To remove the last migration:
```bash
dotnet ef migrations remove
```

## Technologies Used

- **ASP.NET Core 8.0**: Web framework
- **Entity Framework Core 8.0**: ORM
- **MediatR**: CQRS implementation
- **SQL Server**: Database
- **Swagger/OpenAPI**: API documentation

## Architecture Patterns

- **CQRS**: Command Query Responsibility Segregation
- **Repository Pattern**: Via EF Core DbContext
- **Domain-Driven Design**: Rich domain models
- **Clean Architecture**: Separation of concerns

## Notes

- The old FlexischoolsOrderingAPI folder can be deleted after verifying this implementation works correctly
- All controllers are now in the `Payment_Module/Controllers` folder
- All entities are in the `Payment_Module/Domain/Entities` folder
- The API is accessible at `/api/orders` endpoints
- The MVC UI remains accessible at the root URL
