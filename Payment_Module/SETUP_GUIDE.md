# Payment Module - Complete Setup Guide

## 1. Required NuGet Packages

The following packages are already configured in `Payment_Module.csproj`:

```xml
<PackageReference Include="MediatR" Version="12.2.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
```

### Installation Commands

Navigate to the project directory and run:

```bash
cd "C:\Users\rabian\OneDrive - Joblogic\Documents\Rabia - Work\M-work\Payment_Module\Payment_Module\Payment_Module"

# Restore all packages
dotnet restore

# Or install individually if needed
dotnet add package MediatR --version 12.2.0
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package Swashbuckle.AspNetCore --version 6.5.0
```

---

## 2. Database Connection String

### For Windows Authentication (Recommended)

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=PaymentModuleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

### Alternative Connection Strings

**For LocalDB (Default):**
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PaymentModuleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

**For Named SQL Server Instance:**
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=PaymentModuleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False"
```

**For SQL Server with Username/Password:**
```json
"DefaultConnection": "Server=localhost;Database=PaymentModuleDb;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False"
```

**For Remote SQL Server:**
```json
"DefaultConnection": "Server=YOUR_SERVER_NAME;Database=PaymentModuleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False"
```

---

## 3. Database Migrations

### Step-by-Step Migration Commands

```bash
# Navigate to project directory
cd "C:\Users\rabian\OneDrive - Joblogic\Documents\Rabia - Work\M-work\Payment_Module\Payment_Module\Payment_Module"

# 1. Create initial migration
dotnet ef migrations add InitialCreate

# 2. Apply migration to database (creates database and tables)
dotnet ef database update

# 3. Verify migration was successful
dotnet ef migrations list
```

### Additional Migration Commands

```bash
# Add a new migration after model changes
dotnet ef migrations add MigrationName

# Update database to latest migration
dotnet ef database update

# Rollback to a specific migration
dotnet ef database update PreviousMigrationName

# Remove last migration (if not applied to database)
dotnet ef migrations remove

# Drop database (careful!)
dotnet ef database drop

# Generate SQL script from migrations
dotnet ef migrations script
```

---

## 4. Running the Application

```bash
# Build the project
dotnet build

# Run the application
dotnet run

# Run with specific environment
dotnet run --environment Development

# Run with watch (auto-reload on changes)
dotnet watch run
```

---

## 5. Application URLs

After running `dotnet run`, the application will be available at:

### Main URLs
- **HTTPS**: `https://localhost:5001`
- **HTTP**: `http://localhost:5000`

### Specific Pages

#### MVC Pages (Web UI)
- **Home Page**: `https://localhost:5001/`
- **Privacy Page**: `https://localhost:5001/Home/Privacy`
- **Error Page**: `https://localhost:5001/Home/Error`

#### API Endpoints

**Swagger UI (API Documentation & Testing)**
- **Swagger**: `https://localhost:5001/swagger`
- **Swagger JSON**: `https://localhost:5001/swagger/v1/swagger.json`

**Orders API**
- **Create Order (POST)**: `https://localhost:5001/api/orders`
- **Get Order by ID (GET)**: `https://localhost:5001/api/orders/{id}`
  - Example: `https://localhost:5001/api/orders/1`

---

## 6. Testing the API

### Using Swagger UI (Easiest Method)

1. Navigate to `https://localhost:5001/swagger`
2. Click on the endpoint you want to test
3. Click "Try it out"
4. Fill in the request body
5. Click "Execute"

### Using cURL

**Create an Order:**
```bash
curl -X POST https://localhost:5001/api/orders ^
  -H "Content-Type: application/json" ^
  -d "{\"parentId\":1,\"studentId\":1,\"canteenId\":1,\"fulfilmentDate\":\"2026-04-19\",\"items\":[{\"menuItemId\":1,\"quantity\":2},{\"menuItemId\":3,\"quantity\":1}]}"
```

**Get Order by ID:**
```bash
curl -X GET https://localhost:5001/api/orders/1
```

**Create Order with Idempotency Key:**
```bash
curl -X POST https://localhost:5001/api/orders ^
  -H "Content-Type: application/json" ^
  -H "Idempotency-Key: unique-key-123" ^
  -d "{\"parentId\":1,\"studentId\":1,\"canteenId\":1,\"fulfilmentDate\":\"2026-04-19\",\"items\":[{\"menuItemId\":1,\"quantity\":1}]}"
```

### Using PowerShell

**Create an Order:**
```powershell
$body = @{
    parentId = 1
    studentId = 1
    canteenId = 1
    fulfilmentDate = "2026-04-19"
    items = @(
        @{ menuItemId = 1; quantity = 2 },
        @{ menuItemId = 3; quantity = 1 }
    )
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/orders" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body
```

**Get Order by ID:**
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/orders/1" -Method GET
```

### Using Postman

1. **Create Order**
   - Method: `POST`
   - URL: `https://localhost:5001/api/orders`
   - Headers: `Content-Type: application/json`
   - Body (raw JSON):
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

2. **Get Order**
   - Method: `GET`
   - URL: `https://localhost:5001/api/orders/1`

---

## 7. Sample Request/Response

### Create Order Request

**Endpoint:** `POST /api/orders`

**Request Body:**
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

**Success Response (201 Created):**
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

**Error Response (400 Bad Request):**
```json
{
  "errorCode": "ValidationError",
  "message": "Insufficient wallet balance. Required: $20.00, Available: $14.00",
  "validationErrors": null,
  "timestamp": "2026-04-19T14:30:00Z"
}
```

---

## 8. Seed Data Available

The database is seeded with test data:

### Parent
- **ID**: 1
- **Name**: John Doe
- **Email**: john.doe@example.com
- **Wallet Balance**: $100.00

### Student
- **ID**: 1
- **Name**: Jane Doe
- **Parent ID**: 1
- **Allergens**: nuts

### Canteen
- **ID**: 1
- **Name**: Main Campus Canteen
- **Cut-off Time**: 9:30 AM

### Menu Items
| ID | Name | Price | Stock | Allergens |
|----|------|-------|-------|-----------|
| 1 | Chicken Sandwich | $5.50 | 50 | gluten, dairy |
| 2 | Peanut Butter Cookie | $2.00 | 100 | nuts, gluten |
| 3 | Apple Juice | $3.00 | 75 | None |
| 4 | Vegetarian Wrap | $6.00 | 30 | gluten |
| 5 | Fruit Salad | $4.50 | Unlimited | None |

---

## 9. Complete Setup Checklist

- [ ] Install .NET 8.0 SDK
- [ ] Install SQL Server or SQL Server Express
- [ ] Navigate to project directory
- [ ] Run `dotnet restore`
- [ ] Update connection string in `appsettings.json`
- [ ] Run `dotnet ef migrations add InitialCreate`
- [ ] Run `dotnet ef database update`
- [ ] Run `dotnet build`
- [ ] Run `dotnet run`
- [ ] Open browser to `https://localhost:5001/swagger`
- [ ] Test API endpoints

---

## 10. Troubleshooting

### Common Issues

**Issue: "Unable to connect to database"**
- Check SQL Server is running
- Verify connection string
- Check Windows Authentication permissions

**Issue: "Migration failed"**
- Delete Migrations folder
- Run `dotnet ef migrations add InitialCreate` again
- Check for syntax errors in entities

**Issue: "Port already in use"**
- Change port in `Properties/launchSettings.json`
- Or kill process using the port

**Issue: "Package restore failed"**
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Run `dotnet restore` again

---

## 11. Quick Start Commands (Copy & Paste)

```bash
# Navigate to project
cd "C:\Users\rabian\OneDrive - Joblogic\Documents\Rabia - Work\M-work\Payment_Module\Payment_Module\Payment_Module"

# Restore packages
dotnet restore

# Create migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update

# Run application
dotnet run
```

Then open: `https://localhost:5001/swagger`
