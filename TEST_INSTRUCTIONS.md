# Test Instructions

## Running the Application

1. **Build the project:**
   ```bash
   dotnet build
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

3. **Access Swagger UI:**
   - Open your browser and go to: `http://localhost:5032/swagger`
   - This will show you all available API endpoints with documentation

## Testing the API

### 1. Create a User
```bash
curl -X POST "http://localhost:5032/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "title": "Software Developer",
    "email": "john.doe@example.com",
    "password": "password123"
  }'
```

### 2. Get All Users
```bash
curl -X GET "http://localhost:5032/users"
```

### 3. Get Users with Search and Pagination
```bash
curl -X GET "http://localhost:5032/users?search=john&page=1&pageSize=5"
```

### 4. Sign In
```bash
curl -X POST "http://localhost:5032/auth/sign-in" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "password123"
  }'
```

### 5. Update User
```bash
# Replace {userId} with the actual user ID from step 1
curl -X PUT "http://localhost:5032/users/{userId}" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Smith",
    "title": "Senior Developer",
    "email": "john.smith@example.com"
  }'
```

### 6. Delete User
```bash
# Replace {userId} with the actual user ID
curl -X DELETE "http://localhost:5032/users/{userId}"
```

## Running Tests

The project includes simple tests in the `SimpleTests.cs` file. To run them:

```bash
dotnet test
```

## Expected Behavior

- **Password Security**: Passwords are hashed using SHA256 and never stored in plain text
- **Email Uniqueness**: Creating a user with an existing email returns 409 Conflict
- **Soft Delete**: Deleting a user marks them as deleted but keeps the data
- **Pagination**: Returns items, page, pageSize, total, and totalPages
- **Search**: Case-insensitive search across name and email fields
- **Validation**: Input validation using FluentValidation with meaningful error messages

## API Response Examples

### Successful User Creation (201 Created)
```json
{
  "id": "guid-here",
  "name": "John Doe",
  "title": "Software Developer",
  "email": "john.doe@example.com",
  "createdAt": "2025-01-26T10:00:00Z",
  "updatedAt": null
}
```

### Paginated Response
```json
{
  "items": [...],
  "page": 1,
  "pageSize": 10,
  "total": 15,
  "totalPages": 2
}
```

### Error Response (409 Conflict)
```json
{
  "error": "Email already exists"
}
```

## Notes

- The API uses in-memory storage, so data is lost when the application restarts
- All timestamps are in UTC
- The JWT token is a simplified implementation for demo purposes
- The API supports CORS and is ready for frontend integration
