# Complete API Endpoints Guide

## 🎯 Overview

The Payment Module API now includes discovery endpoints that allow clients to browse available data before creating orders. No more hardcoded IDs!

---

## 📋 All Available Endpoints

### Parents API
- `GET /api/parents` - List all parents (with optional email filter)
- `GET /api/parents/{id}` - Get parent details
- `GET /api/parents/{id}/students` - Get students for a parent

### Students API
- `GET /api/students` - List all students
- `GET /api/students/{id}` - Get student details
- `GET /api/students/{id}/allergens` - Get student allergen information
- `GET /api/students/{id}/safe-menu` - Get safe menu items for student

### Canteens API
- `GET /api/canteens` - List all canteens
- `GET /api/canteens/{id}` - Get canteen details
- `GET /api/canteens/{id}/menu` - Get menu items (with optional student allergen check)

### Orders API
- `POST /api/orders` - Create a new order
- `GET /api/orders/{id}` - Get order details

---

## 🔍 Discovery Flow (Recommended)

### Step 1: Find Parent by Email

**Request:**
```http
GET /api/parents?email=john.doe@example.com
```

**Response:**
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "email": "john.doe@example.com",
    "walletBalance": 100.00,
    "studentCount": 1
  }
]
```

---

### Step 2: Get Parent's Students

**Request:**
```http
GET /api/parents/1/students
```

**Response:**
```json
[
  {
    "id": 1,
    "name": "Jane Doe",
    "parentId": 1,
    "allergens": ["nuts"],
    "hasAllergens": true,
    "orderCount": 0
  }
]
```

---

### Step 3: Browse Available Canteens

**Request:**
```http
GET /api/canteens
```

**Response:**
```json
[
  {
    "id": 1,
    "name": "Main Campus Canteen",
    "cutOffTime": "09:30",
    "isOpen": true,
    "timeUntilCutOff": "02:15",
    "menuItemCount": 5
  }
]
```

---

### Step 4: View Menu with Allergen Safety Check

**Request:**
```http
GET /api/canteens/1/menu?studentId=1
```

**Response:**
```json
[
  {
    "id": 1,
    "name": "Chicken Sandwich",
    "price": 5.50,
    "availableStock": 50,
    "isUnlimitedStock": false,
    "inStock": true,
    "allergens": ["gluten", "dairy"],
    "hasAllergens": true,
    "safeForStudent": true,
    "allergenWarning": null
  },
  {
    "id": 2,
    "name": "Peanut Butter Cookie",
    "price": 2.00,
    "availableStock": 100,
    "isUnlimitedStock": false,
    "inStock": true,
    "allergens": ["nuts", "gluten"],
    "hasAllergens": true,
    "safeForStudent": false,
    "allergenWarning": "⚠️ Contains nuts - Student is allergic!"
  },
  {
    "id": 3,
    "name": "Apple Juice",
    "price": 3.00,
    "availableStock": 75,
    "isUnlimitedStock": false,
    "inStock": true,
    "allergens": [],
    "hasAllergens": false,
    "safeForStudent": true,
    "allergenWarning": null
  }
]
```

---

### Step 5: Create Order (Now with Context!)

**Request:**
```http
POST /api/orders
Content-Type: application/json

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

**Response:**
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
  "createdAt": "2026-04-19T15:30:00Z",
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

---

## 📖 Detailed Endpoint Documentation

### Parents Endpoints

#### GET /api/parents
Get all parents or filter by email.

**Query Parameters:**
- `email` (optional): Filter by email address

**Example:**
```bash
# Get all parents
curl https://localhost:5001/api/parents

# Find parent by email
curl https://localhost:5001/api/parents?email=john.doe@example.com
```

---

#### GET /api/parents/{id}
Get detailed information about a specific parent including their students.

**Example:**
```bash
curl https://localhost:5001/api/parents/1
```

**Response:**
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john.doe@example.com",
  "walletBalance": 100.00,
  "students": [
    {
      "id": 1,
      "name": "Jane Doe",
      "allergens": ["nuts"]
    }
  ]
}
```

---

#### GET /api/parents/{id}/students
Get all students belonging to a parent.

**Example:**
```bash
curl https://localhost:5001/api/parents/1/students
```

---

### Students Endpoints

#### GET /api/students
Get all students in the system.

**Example:**
```bash
curl https://localhost:5001/api/students
```

**Response:**
```json
[
  {
    "id": 1,
    "name": "Jane Doe",
    "parentId": 1,
    "parentName": "John Doe",
    "parentEmail": "john.doe@example.com",
    "allergens": ["nuts"],
    "hasAllergens": true,
    "orderCount": 0
  }
]
```

---

#### GET /api/students/{id}
Get detailed information about a specific student.

**Example:**
```bash
curl https://localhost:5001/api/students/1
```

**Response:**
```json
{
  "id": 1,
  "name": "Jane Doe",
  "parentId": 1,
  "parentName": "John Doe",
  "parentEmail": "john.doe@example.com",
  "allergens": ["nuts"],
  "hasAllergens": true,
  "orderCount": 0,
  "recentOrders": []
}
```

---

#### GET /api/students/{id}/allergens
Get allergen information for a student.

**Example:**
```bash
curl https://localhost:5001/api/students/1/allergens
```

**Response:**
```json
{
  "id": 1,
  "name": "Jane Doe",
  "allergens": ["nuts"],
  "hasAllergens": true,
  "allergenCount": 1
}
```

---

#### GET /api/students/{id}/safe-menu
Get menu items that are safe for a student (no allergen conflicts).

**Query Parameters:**
- `canteenId` (optional): Filter by specific canteen

**Example:**
```bash
# All safe items
curl https://localhost:5001/api/students/1/safe-menu

# Safe items from specific canteen
curl https://localhost:5001/api/students/1/safe-menu?canteenId=1
```

**Response:**
```json
{
  "studentId": 1,
  "studentName": "Jane Doe",
  "studentAllergens": ["nuts"],
  "safeMenuItems": [
    {
      "id": 1,
      "name": "Chicken Sandwich",
      "price": 5.50,
      "canteenId": 1,
      "canteenName": "Main Campus Canteen",
      "availableStock": 50,
      "isUnlimitedStock": false,
      "allergens": ["gluten", "dairy"]
    },
    {
      "id": 3,
      "name": "Apple Juice",
      "price": 3.00,
      "canteenId": 1,
      "canteenName": "Main Campus Canteen",
      "availableStock": 75,
      "isUnlimitedStock": false,
      "allergens": []
    }
  ],
  "safeItemCount": 2
}
```

---

### Canteens Endpoints

#### GET /api/canteens
Get all canteens with their current status.

**Example:**
```bash
curl https://localhost:5001/api/canteens
```

**Response:**
```json
[
  {
    "id": 1,
    "name": "Main Campus Canteen",
    "cutOffTime": "09:30",
    "isOpen": true,
    "timeUntilCutOff": "02:15",
    "menuItemCount": 5
  }
]
```

---

#### GET /api/canteens/{id}
Get details about a specific canteen.

**Example:**
```bash
curl https://localhost:5001/api/canteens/1
```

---

#### GET /api/canteens/{id}/menu
Get menu items for a canteen with optional allergen safety check.

**Query Parameters:**
- `studentId` (optional): Check allergen compatibility for specific student

**Example:**
```bash
# Get menu without allergen check
curl https://localhost:5001/api/canteens/1/menu

# Get menu with allergen safety check for student
curl https://localhost:5001/api/canteens/1/menu?studentId=1
```

---

### Orders Endpoints

#### POST /api/orders
Create a new order.

**Headers:**
- `Content-Type: application/json`
- `Idempotency-Key: <unique-key>` (optional)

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
    }
  ]
}
```

---

#### GET /api/orders/{id}
Get order details by ID.

**Example:**
```bash
curl https://localhost:5001/api/orders/1
```

---

## 🎨 UI/UX Flow Example

### Typical User Journey:

1. **Login Screen**
   - User enters email
   - Call: `GET /api/parents?email={email}`
   - Store parent ID

2. **Select Student Screen**
   - Call: `GET /api/parents/{parentId}/students`
   - Display list of students with allergen badges
   - User selects student

3. **Select Canteen Screen**
   - Call: `GET /api/canteens`
   - Show canteens with open/closed status
   - User selects canteen

4. **Browse Menu Screen**
   - Call: `GET /api/canteens/{canteenId}/menu?studentId={studentId}`
   - Display menu items
   - Mark unsafe items with ⚠️ warning
   - Disable ordering for unsafe items
   - User adds items to cart

5. **Review & Confirm Screen**
   - Show cart summary
   - Display total amount
   - Show parent's wallet balance
   - User confirms order

6. **Place Order**
   - Call: `POST /api/orders`
   - Show success message with order ID

7. **Order Confirmation Screen**
   - Call: `GET /api/orders/{orderId}`
   - Display order details

---

## 🧪 Testing Examples

### PowerShell Examples

```powershell
# Get all canteens
Invoke-RestMethod -Uri "https://localhost:5001/api/canteens" -Method GET

# Get menu with allergen check
Invoke-RestMethod -Uri "https://localhost:5001/api/canteens/1/menu?studentId=1" -Method GET

# Get safe menu for student
Invoke-RestMethod -Uri "https://localhost:5001/api/students/1/safe-menu" -Method GET

# Create order
$order = @{
    parentId = 1
    studentId = 1
    canteenId = 1
    fulfilmentDate = "2026-04-19"
    items = @(
        @{ menuItemId = 1; quantity = 2 }
    )
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/orders" `
    -Method POST `
    -ContentType "application/json" `
    -Body $order
```

---

### cURL Examples

```bash
# Get parent by email
curl "https://localhost:5001/api/parents?email=john.doe@example.com"

# Get students for parent
curl "https://localhost:5001/api/parents/1/students"

# Get canteens
curl "https://localhost:5001/api/canteens"

# Get menu with allergen check
curl "https://localhost:5001/api/canteens/1/menu?studentId=1"

# Get safe menu for student
curl "https://localhost:5001/api/students/1/safe-menu?canteenId=1"

# Create order
curl -X POST "https://localhost:5001/api/orders" \
  -H "Content-Type: application/json" \
  -d '{"parentId":1,"studentId":1,"canteenId":1,"fulfilmentDate":"2026-04-19","items":[{"menuItemId":1,"quantity":2}]}'
```

---

## 📊 Response Field Explanations

### Common Fields

| Field | Type | Description |
|-------|------|-------------|
| `id` | integer | Unique identifier |
| `name` | string | Display name |
| `allergens` | array | List of allergen strings |
| `hasAllergens` | boolean | Quick check if allergens exist |
| `safeForStudent` | boolean | True if no allergen conflicts |
| `allergenWarning` | string | Warning message if unsafe |
| `isOpen` | boolean | True if before cut-off time |
| `inStock` | boolean | True if item is available |
| `isUnlimitedStock` | boolean | True if no stock limit |

---

## 🚀 Quick Start

1. **Start the application:**
   ```bash
   dotnet run
   ```

2. **Open Swagger UI:**
   ```
   https://localhost:5001/swagger
   ```

3. **Try the discovery flow:**
   - GET /api/parents
   - GET /api/parents/1/students
   - GET /api/canteens
   - GET /api/canteens/1/menu?studentId=1
   - POST /api/orders

---

## 💡 Best Practices

1. **Always check allergen safety** before displaying menu items to users
2. **Use the safe-menu endpoint** to filter items automatically
3. **Check canteen isOpen status** before allowing orders
4. **Validate stock availability** shown in menu response
5. **Use idempotency keys** for order creation to prevent duplicates
6. **Cache parent/student data** after login to reduce API calls
7. **Show allergen warnings prominently** in the UI

---

## 🔒 Security Considerations

For production, you should:
1. Add authentication (JWT/OAuth)
2. Implement rate limiting
3. Add authorization checks (parent can only see their own students)
4. Validate all input data
5. Use HTTPS only
6. Implement CORS properly
7. Add API versioning

---

## 📈 Performance Tips

1. **Use query parameters** to filter data at the API level
2. **Cache frequently accessed data** (canteens, menu items)
3. **Paginate large result sets** (add pagination to GET endpoints)
4. **Use ETags** for caching
5. **Implement response compression**
6. **Add database indexes** on frequently queried fields

---

## 🎯 Summary

With these discovery endpoints, clients can now:
- ✅ Find parents by email instead of knowing IDs
- ✅ Browse available students, canteens, and menu items
- ✅ Check allergen safety before ordering
- ✅ See real-time stock and canteen status
- ✅ Build intuitive user interfaces
- ✅ Avoid hardcoded database IDs

The API is now much more user-friendly and production-ready!
