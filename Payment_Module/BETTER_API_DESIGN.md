# Better API Design - Alternatives to Hardcoded IDs

## 🚫 Problem with Current Approach

The current API requires clients to know database IDs:
```json
{
  "parentId": 1,        // ❌ How does the client know this?
  "studentId": 1,       // ❌ How does the client know this?
  "canteenId": 1,       // ❌ How does the client know this?
  "menuItemId": 1       // ❌ How does the client know this?
}
```

This is problematic because:
- Clients must query the database or documentation to find IDs
- IDs can change between environments (dev, staging, production)
- Not user-friendly or intuitive
- Tight coupling between client and database structure

---

## ✅ Better Approaches

### Option 1: Add Discovery Endpoints (Recommended for Current Implementation)

Add GET endpoints so clients can discover available data:

#### New Endpoints to Add:

```
GET /api/parents                    - List all parents
GET /api/parents/{id}/students      - List students for a parent
GET /api/canteens                   - List all canteens
GET /api/canteens/{id}/menu         - List menu items for a canteen
GET /api/students/{id}/allergens    - Get student allergen info
```

#### Example Flow:

**Step 1: Get Parent Info**
```http
GET /api/parents?email=john.doe@example.com
```
Response:
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john.doe@example.com",
  "walletBalance": 100.00
}
```

**Step 2: Get Parent's Students**
```http
GET /api/parents/1/students
```
Response:
```json
[
  {
    "id": 1,
    "name": "Jane Doe",
    "allergens": ["nuts"]
  }
]
```

**Step 3: Get Available Canteens**
```http
GET /api/canteens
```
Response:
```json
[
  {
    "id": 1,
    "name": "Main Campus Canteen",
    "cutOffTime": "09:30:00",
    "isOpen": true
  }
]
```

**Step 4: Get Menu Items**
```http
GET /api/canteens/1/menu
```
Response:
```json
[
  {
    "id": 1,
    "name": "Chicken Sandwich",
    "price": 5.50,
    "availableStock": 50,
    "allergens": ["gluten", "dairy"],
    "safeForStudent": true
  },
  {
    "id": 2,
    "name": "Peanut Butter Cookie",
    "price": 2.00,
    "availableStock": 100,
    "allergens": ["nuts", "gluten"],
    "safeForStudent": false  // ⚠️ Contains allergen
  }
]
```

**Step 5: Create Order (Now with Context)**
```http
POST /api/orders
```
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

### Option 2: Use Natural Keys Instead of IDs

Replace database IDs with business identifiers:

#### Before (ID-based):
```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1
}
```

#### After (Natural key-based):
```json
{
  "parentEmail": "john.doe@example.com",
  "studentName": "Jane Doe",
  "canteenName": "Main Campus Canteen",
  "items": [
    {
      "menuItemName": "Chicken Sandwich",
      "quantity": 2
    }
  ]
}
```

**Pros:**
- More intuitive and readable
- No need to look up IDs
- Self-documenting

**Cons:**
- Names can change
- Potential for duplicates
- Slower lookups (unless indexed)
- More complex validation

---

### Option 3: Hybrid Approach (Best Practice)

Combine both approaches - use natural keys for input, return IDs in response:

#### Request (User-Friendly):
```json
{
  "parent": {
    "email": "john.doe@example.com"
  },
  "student": {
    "name": "Jane Doe"
  },
  "canteen": {
    "name": "Main Campus Canteen"
  },
  "items": [
    {
      "name": "Chicken Sandwich",
      "quantity": 2
    }
  ]
}
```

#### Response (Includes IDs for Reference):
```json
{
  "orderId": 1,
  "parent": {
    "id": 1,
    "name": "John Doe",
    "email": "john.doe@example.com"
  },
  "student": {
    "id": 1,
    "name": "Jane Doe"
  },
  "canteen": {
    "id": 1,
    "name": "Main Campus Canteen"
  },
  "items": [
    {
      "id": 1,
      "name": "Chicken Sandwich",
      "quantity": 2,
      "unitPrice": 5.50
    }
  ]
}
```

---

### Option 4: Authentication-Based Context

Use authentication to automatically determine parent/student:

#### With JWT/Session Authentication:
```http
POST /api/orders
Authorization: Bearer <token>
```

```json
{
  "studentName": "Jane Doe",  // From authenticated parent's children
  "canteenName": "Main Campus Canteen",
  "items": [
    {
      "name": "Chicken Sandwich",
      "quantity": 2
    }
  ]
}
```

The API automatically:
- Identifies parent from auth token
- Validates student belongs to parent
- Looks up IDs internally

---

### Option 5: GraphQL Approach

Use GraphQL for flexible querying:

```graphql
mutation CreateOrder {
  createOrder(input: {
    parent: { email: "john.doe@example.com" }
    student: { name: "Jane Doe" }
    canteen: { name: "Main Campus Canteen" }
    items: [
      { name: "Chicken Sandwich", quantity: 2 }
    ]
  }) {
    id
    totalAmount
    status
    items {
      name
      quantity
      price
    }
  }
}
```

---

## 🎯 Recommended Implementation Plan

### Phase 1: Add Discovery Endpoints (Quick Win)

Add these controllers to make the current API more usable:

1. **ParentsController.cs**
```csharp
[HttpGet]
public async Task<IActionResult> GetParents([FromQuery] string? email)

[HttpGet("{id}/students")]
public async Task<IActionResult> GetStudents(int id)
```

2. **CanteensController.cs**
```csharp
[HttpGet]
public async Task<IActionResult> GetCanteens()

[HttpGet("{id}/menu")]
public async Task<IActionResult> GetMenu(int id, [FromQuery] int? studentId)
```

3. **StudentsController.cs**
```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetStudent(int id)
```

### Phase 2: Add Alternative Endpoints

Create new endpoints that accept natural keys:

```csharp
[HttpPost("by-name")]
public async Task<IActionResult> CreateOrderByName([FromBody] CreateOrderByNameRequest request)
```

### Phase 3: Add Authentication

Implement JWT/OAuth to automatically identify users:

```csharp
[Authorize]
[HttpPost]
public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
{
    var parentId = User.FindFirst("ParentId").Value;
    // Use authenticated parent ID
}
```

---

## 📝 Implementation Examples

### Example 1: Discovery Endpoints

**ParentsController.cs:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class ParentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    [HttpGet]
    public async Task<IActionResult> GetParents([FromQuery] string? email)
    {
        var query = _context.Parents.AsQueryable();
        
        if (!string.IsNullOrEmpty(email))
            query = query.Where(p => p.Email == email);
            
        var parents = await query
            .Select(p => new {
                p.Id,
                p.Name,
                p.Email,
                p.WalletBalance
            })
            .ToListAsync();
            
        return Ok(parents);
    }

    [HttpGet("{id}/students")]
    public async Task<IActionResult> GetStudents(int id)
    {
        var students = await _context.Students
            .Where(s => s.ParentId == id)
            .Select(s => new {
                s.Id,
                s.Name,
                Allergens = s.Allergens != null 
                    ? s.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    : new string[0]
            })
            .ToListAsync();
            
        return Ok(students);
    }
}
```

**CanteensController.cs:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class CanteensController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    [HttpGet]
    public async Task<IActionResult> GetCanteens()
    {
        var canteens = await _context.Canteens
            .Select(c => new {
                c.Id,
                c.Name,
                c.CutOffTime,
                IsOpen = DateTime.Now.TimeOfDay < c.CutOffTime
            })
            .ToListAsync();
            
        return Ok(canteens);
    }

    [HttpGet("{id}/menu")]
    public async Task<IActionResult> GetMenu(int id, [FromQuery] int? studentId)
    {
        var menuItems = await _context.MenuItems
            .Where(m => m.CanteenId == id)
            .ToListAsync();

        Student? student = null;
        if (studentId.HasValue)
        {
            student = await _context.Students.FindAsync(studentId.Value);
        }

        var result = menuItems.Select(m => new {
            m.Id,
            m.Name,
            m.Price,
            AvailableStock = m.DailyStock,
            Allergens = m.Allergens != null 
                ? m.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                : new string[0],
            SafeForStudent = student == null || !HasAllergenConflict(m, student)
        });

        return Ok(result);
    }

    private bool HasAllergenConflict(MenuItem item, Student student)
    {
        if (string.IsNullOrEmpty(item.Allergens) || string.IsNullOrEmpty(student.Allergens))
            return false;

        var itemAllergens = item.Allergens.Split(',').Select(a => a.Trim().ToLower());
        var studentAllergens = student.Allergens.Split(',').Select(a => a.Trim().ToLower());

        return itemAllergens.Intersect(studentAllergens).Any();
    }
}
```

---

## 🎨 UI/UX Flow with Discovery Endpoints

### Step-by-Step User Experience:

1. **Login** → Get parent info
2. **Select Student** → GET /api/parents/{id}/students
3. **Select Canteen** → GET /api/canteens
4. **Browse Menu** → GET /api/canteens/{id}/menu?studentId={studentId}
   - Items with allergens are marked as unsafe
5. **Add to Cart** → Client-side
6. **Place Order** → POST /api/orders

---

## 📊 Comparison Table

| Approach | Pros | Cons | Complexity |
|----------|------|------|------------|
| **Current (IDs only)** | Fast, simple backend | Poor UX, requires documentation | Low |
| **Discovery Endpoints** | Good UX, flexible | More endpoints to maintain | Medium |
| **Natural Keys** | Very intuitive | Slower, duplicate handling | Medium |
| **Hybrid** | Best of both worlds | More complex DTOs | Medium-High |
| **Authentication** | Secure, automatic context | Requires auth system | High |
| **GraphQL** | Ultimate flexibility | Learning curve, tooling | High |

---

## 🚀 Quick Win: Add These 3 Endpoints

To immediately improve the API without major refactoring:

1. **GET /api/canteens** - List all canteens
2. **GET /api/canteens/{id}/menu** - Get menu with allergen info
3. **GET /api/parents/{id}/students** - Get parent's students

This allows clients to discover data before creating orders.

---

## 💡 Best Practice Recommendation

**For Production:**
1. Implement discovery endpoints (Phase 1)
2. Add authentication to auto-identify parent
3. Create a hybrid endpoint that accepts both IDs and natural keys
4. Version your API (v1, v2) to support both approaches

**Example:**
```
POST /api/v1/orders          - Accepts IDs (current)
POST /api/v2/orders          - Accepts natural keys (new)
GET  /api/v2/canteens/menu   - Discovery endpoint (new)
```
