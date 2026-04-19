# API Request Guide - Understanding the IDs

## Request Structure Explained

```json
{
  "parentId": 0,           // ← ID of the parent placing the order
  "studentId": 0,          // ← ID of the student receiving the order
  "canteenId": 0,          // ← ID of the canteen fulfilling the order
  "fulfilmentDate": "2026-04-19T14:49:03.723Z",  // ← Date when order should be ready
  "items": [               // ← Array of menu items to order
    {
      "menuItemId": 0,     // ← ID of the menu item (food/drink)
      "quantity": 0        // ← How many of this item to order
    }
  ]
}
```

---

## 📊 Available IDs from Seed Data

After running the database migration, the following data is automatically seeded:

### 👨‍👩‍👧 Parent (parentId)

| ID | Name | Email | Wallet Balance |
|----|------|-------|----------------|
| **1** | John Doe | john.doe@example.com | $100.00 |

**Use:** `"parentId": 1`

---

### 👧 Student (studentId)

| ID | Name | Parent ID | Allergens |
|----|------|-----------|-----------|
| **1** | Jane Doe | 1 | nuts |

**Use:** `"studentId": 1`

**Note:** Jane is allergic to nuts, so she cannot order items containing nuts (like Peanut Butter Cookie)

---

### 🏫 Canteen (canteenId)

| ID | Name | Cut-off Time |
|----|------|--------------|
| **1** | Main Campus Canteen | 9:30 AM |

**Use:** `"canteenId": 1`

**Note:** Orders must be placed before 9:30 AM for same-day fulfillment

---

### 🍔 Menu Items (menuItemId)

| ID | Name | Price | Stock | Allergens | Notes |
|----|------|-------|-------|-----------|-------|
| **1** | Chicken Sandwich | $5.50 | 50 | gluten, dairy | ✅ Safe for Jane |
| **2** | Peanut Butter Cookie | $2.00 | 100 | nuts, gluten | ❌ Jane is allergic! |
| **3** | Apple Juice | $3.00 | 75 | None | ✅ Safe for Jane |
| **4** | Vegetarian Wrap | $6.00 | 30 | gluten | ✅ Safe for Jane |
| **5** | Fruit Salad | $4.50 | Unlimited | None | ✅ Safe for Jane |

---

## ✅ Valid Example Requests

### Example 1: Simple Order (1 item)

```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 1,
      "quantity": 1
    }
  ]
}
```

**Result:** 
- Order 1 Chicken Sandwich ($5.50)
- Total: $5.50
- Parent's new balance: $94.50

---

### Example 2: Multiple Items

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
    },
    {
      "menuItemId": 5,
      "quantity": 1
    }
  ]
}
```

**Result:**
- 2 × Chicken Sandwich = $11.00
- 1 × Apple Juice = $3.00
- 1 × Fruit Salad = $4.50
- **Total: $18.50**
- Parent's new balance: $81.50

---

### Example 3: Lunch Combo

```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 4,
      "quantity": 1
    },
    {
      "menuItemId": 3,
      "quantity": 1
    }
  ]
}
```

**Result:**
- 1 × Vegetarian Wrap = $6.00
- 1 × Apple Juice = $3.00
- **Total: $9.00**
- Parent's new balance: $91.00

---

## ❌ Invalid Example Requests (Will Fail)

### Example 1: Allergen Conflict

```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 2,  // ❌ Peanut Butter Cookie contains nuts!
      "quantity": 1
    }
  ]
}
```

**Error Response:**
```json
{
  "errorCode": "ValidationError",
  "message": "Allergen conflict: Peanut Butter Cookie contains nuts which student is allergic to"
}
```

---

### Example 2: Insufficient Wallet Balance

```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 1,
      "quantity": 25  // ❌ 25 × $5.50 = $137.50 (wallet only has $100)
    }
  ]
}
```

**Error Response:**
```json
{
  "errorCode": "ValidationError",
  "message": "Insufficient wallet balance. Required: $137.50, Available: $100.00"
}
```

---

### Example 3: Insufficient Stock

```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 4,
      "quantity": 50  // ❌ Only 30 Vegetarian Wraps in stock
    }
  ]
}
```

**Error Response:**
```json
{
  "errorCode": "ValidationError",
  "message": "Insufficient stock for Vegetarian Wrap. Requested: 50, Available: 30"
}
```

---

### Example 4: Invalid Parent ID

```json
{
  "parentId": 999,  // ❌ Parent ID 999 doesn't exist
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 1,
      "quantity": 1
    }
  ]
}
```

**Error Response:**
```json
{
  "errorCode": "ValidationError",
  "message": "Parent with ID 999 not found"
}
```

---

### Example 5: Student Doesn't Belong to Parent

```json
{
  "parentId": 1,
  "studentId": 999,  // ❌ Student 999 doesn't exist or doesn't belong to Parent 1
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {
      "menuItemId": 1,
      "quantity": 1
    }
  ]
}
```

**Error Response:**
```json
{
  "errorCode": "ValidationError",
  "message": "Student with ID 999 not found"
}
```

---

## 🔑 Understanding Each ID

### parentId
- **What it is:** The unique identifier of the parent account
- **Where it comes from:** Parents table in database
- **Purpose:** Identifies who is paying for the order
- **Validation:** Must exist in database, must have sufficient wallet balance

### studentId
- **What it is:** The unique identifier of the student
- **Where it comes from:** Students table in database
- **Purpose:** Identifies who will receive the order
- **Validation:** Must exist, must belong to the specified parent, allergen checks applied

### canteenId
- **What it is:** The unique identifier of the school canteen
- **Where it comes from:** Canteens table in database
- **Purpose:** Identifies which canteen will prepare the order
- **Validation:** Must exist, cut-off time validation applied

### menuItemId
- **What it is:** The unique identifier of a food/drink item
- **Where it comes from:** MenuItems table in database
- **Purpose:** Identifies what food/drink to order
- **Validation:** Must exist, must belong to the specified canteen, stock check, allergen check

### quantity
- **What it is:** Number of items to order
- **Type:** Integer (whole number)
- **Purpose:** Specifies how many of each item to order
- **Validation:** Must be greater than 0, sufficient stock must be available

---

## 📝 Quick Reference Table

| Field | Type | Example | Required | Notes |
|-------|------|---------|----------|-------|
| parentId | integer | 1 | ✅ Yes | Must exist in database |
| studentId | integer | 1 | ✅ Yes | Must belong to parent |
| canteenId | integer | 1 | ✅ Yes | Must exist in database |
| fulfilmentDate | date/datetime | "2026-04-19" | ✅ Yes | Order delivery date |
| items | array | [...] | ✅ Yes | At least 1 item required |
| items[].menuItemId | integer | 1 | ✅ Yes | Must exist at canteen |
| items[].quantity | integer | 2 | ✅ Yes | Must be > 0 |

---

## 🎯 Testing Scenarios

### Scenario 1: First Order of the Day
```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [{"menuItemId": 1, "quantity": 1}]
}
```
✅ Should succeed (before 9:30 AM)

---

### Scenario 2: Multiple Items Order
```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [
    {"menuItemId": 1, "quantity": 1},
    {"menuItemId": 3, "quantity": 2},
    {"menuItemId": 5, "quantity": 1}
  ]
}
```
✅ Should succeed
💰 Total: $5.50 + $6.00 + $4.50 = $16.00

---

### Scenario 3: Test Allergen Protection
```json
{
  "parentId": 1,
  "studentId": 1,
  "canteenId": 1,
  "fulfilmentDate": "2026-04-19",
  "items": [{"menuItemId": 2, "quantity": 1}]
}
```
❌ Should fail with allergen conflict error

---

### Scenario 4: Test Idempotency
**First Request:**
```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: test-123" \
  -d '{"parentId":1,"studentId":1,"canteenId":1,"fulfilmentDate":"2026-04-19","items":[{"menuItemId":3,"quantity":1}]}'
```

**Second Request (same key):**
```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: test-123" \
  -d '{"parentId":1,"studentId":1,"canteenId":1,"fulfilmentDate":"2026-04-19","items":[{"menuItemId":3,"quantity":1}]}'
```
✅ Should return the same order (no duplicate created)

---

## 💡 Pro Tips

1. **Always use ID 1** for initial testing (parent, student, canteen all use ID 1)
2. **Avoid menuItemId 2** when testing with studentId 1 (allergen conflict)
3. **Keep quantities reasonable** to avoid stock/wallet issues
4. **Use simple dates** like "2026-04-19" instead of full ISO format
5. **Test before 9:30 AM** to avoid cut-off time errors
6. **Check Swagger UI** at `https://localhost:5001/swagger` for interactive testing

---

## 🔍 How to Find Available IDs

After the database is created, you can query to see all available IDs:

### Using SQL Server Management Studio (SSMS)
```sql
-- See all parents
SELECT * FROM Parents;

-- See all students
SELECT * FROM Students;

-- See all canteens
SELECT * FROM Canteens;

-- See all menu items
SELECT * FROM MenuItems;
```

### Using Swagger UI
Once you implement GET endpoints, you can browse available data through the API.
