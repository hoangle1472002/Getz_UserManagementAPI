# cURL Examples for User Management API

This file contains cURL examples for testing all API endpoints.

## Base URL
```bash
BASE_URL="https://localhost:7248"
```

## 1. Get Users (Paginated)

### Get all users (default pagination)
```bash
curl -X GET "$BASE_URL/users"
```

### Get users with search and pagination
```bash
curl -X GET "$BASE_URL/users?search=john&page=1&pageSize=5"
```

### Get users by page
```bash
curl -X GET "$BASE_URL/users?page=2&pageSize=10"
```

## 2. Get User by ID

```bash
# Replace {userId} with actual user ID
curl -X GET "$BASE_URL/users/{userId}"
```

## 3. Create User

```bash
curl -X POST "$BASE_URL/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "title": "Software Developer",
    "email": "john.doe@example.com",
    "password": "password123"
  }'
```

### Create another user
```bash
curl -X POST "$BASE_URL/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Jane Smith",
    "title": "Product Manager",
    "email": "jane.smith@example.com",
    "password": "password456"
  }'
```

## 4. Update User

```bash
# Replace {userId} with actual user ID
curl -X PUT "$BASE_URL/users/{userId}" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Smith",
    "title": "Senior Software Developer",
    "email": "john.smith@example.com"
  }'
```

## 5. Delete User

```bash
# Replace {userId} with actual user ID
curl -X DELETE "$BASE_URL/users/{userId}"
```

## 6. Sign In

```bash
curl -X POST "$BASE_URL/auth/sign-in" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "password123"
  }'
```

## Complete Workflow Example

Here's a complete workflow to test the API:

### 1. Create a user
```bash
CREATE_RESPONSE=$(curl -s -X POST "$BASE_URL/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test User",
    "title": "Developer",
    "email": "test@example.com",
    "password": "testpass123"
  }')

echo "Created user: $CREATE_RESPONSE"
```

### 2. Extract user ID (requires jq)
```bash
USER_ID=$(echo $CREATE_RESPONSE | jq -r '.id')
echo "User ID: $USER_ID"
```

### 3. Get the created user
```bash
curl -X GET "$BASE_URL/users/$USER_ID"
```

### 4. Update the user
```bash
curl -X PUT "$BASE_URL/users/$USER_ID" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Updated Test User",
    "title": "Senior Developer",
    "email": "updated.test@example.com"
  }'
```

### 5. Sign in with the user
```bash
curl -X POST "$BASE_URL/auth/sign-in" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "updated.test@example.com",
    "password": "testpass123"
  }'
```

### 6. Get all users to see the updated user
```bash
curl -X GET "$BASE_URL/users"
```

### 7. Delete the user
```bash
curl -X DELETE "$BASE_URL/users/$USER_ID"
```

### 8. Verify user is deleted (should return 404)
```bash
curl -X GET "$BASE_URL/users/$USER_ID"
```

## Error Testing

### Test duplicate email creation
```bash
# Create first user
curl -X POST "$BASE_URL/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "User 1",
    "title": "Developer",
    "email": "duplicate@example.com",
    "password": "pass123"
  }'

# Try to create second user with same email (should fail)
curl -X POST "$BASE_URL/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "User 2",
    "title": "Manager",
    "email": "duplicate@example.com",
    "password": "pass456"
  }'
```

### Test invalid email format
```bash
curl -X POST "$BASE_URL/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Invalid User",
    "title": "Developer",
    "email": "invalid-email",
    "password": "pass123"
  }'
```

### Test short password
```bash
curl -X POST "$BASE_URL/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Short Pass User",
    "title": "Developer",
    "email": "short@example.com",
    "password": "123"
  }'
```

## Notes

- The API uses HTTPS by default. If you get SSL errors, you can use `-k` flag to skip SSL verification
- Replace `{userId}` placeholders with actual user IDs returned from create operations
- The API returns JSON responses with appropriate HTTP status codes
- All timestamps are in UTC format
- Passwords are hashed using SHA256 before storage
