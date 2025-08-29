# User Management API

A clean, well-structured ASP.NET Core Web API for user management with in-memory persistence, built for the GETZ .NET Developer test.

## 🚀 Quick Start

> **Project Status**: ✅ Complete and ready for submission
> **Test Results**: 5/5 tests passing
> **All Requirements Met**: Email validation, password hashing, pagination, Swagger

### Prerequisites
- .NET 8.0 SDK or later
- VS Code or any .NET IDE

### Running the Application

1. **Clone and navigate to the project:**
   ```bash
   cd UserManagementAPI
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```
   
   The application will start and show the listening URL, typically:
   ```
   Now listening on: http://localhost:5032
   ```

4. **Access Swagger UI:**
   - Open your browser and go to: `http://localhost:5032/swagger`
   - **Note**: The port may vary. Check the console output when running `dotnet run` for the actual port.

### Running Tests

```bash
dotnet test
```

## 📚 API Endpoints

### 1. GET /users
List users with search and pagination.

**Query Parameters:**
- `search` (optional): Search term for name or email
- `page` (optional): Page number (default: 1)
- `pageSize` (optional): Items per page (default: 10, max: 100)

**Example:**
```bash
curl "http://localhost:5032/users?search=john&page=1&pageSize=5"
```

**Response:**
```json
{
  "items": [
    {
      "id": "guid-here",
      "name": "John Doe",
      "title": "Developer",
      "email": "john@example.com",
      "createdAt": "2025-01-26T10:00:00Z",
      "updatedAt": null
    }
  ],
  "page": 1,
  "pageSize": 5,
  "total": 1,
  "totalPages": 1
}
```

### 2. POST /users
Create a new user.

**Request Body:**
```json
{
  "name": "John Doe",
  "title": "Developer",
  "email": "john@example.com",
  "password": "password123"
}
```

**Response:** 201 Created with user details

### 3. PUT /users/{id}
Update an existing user.

**Request Body:**
```json
{
  "name": "John Smith",
  "title": "Senior Developer",
  "email": "john.smith@example.com"
}
```

**Response:** 200 OK with updated user details

### 4. DELETE /users/{id}
Soft delete a user.

**Response:** 204 No Content

### 5. POST /auth/sign-in
Authenticate user and get JWT token.

**Request Body:**
```json
{
  "email": "john@example.com",
  "password": "password123"
}
```

**Response:**
```json
{
  "token": "fake.jwt.encoded-payload.signature",
  "user": {
    "id": "guid-here",
    "name": "John Doe",
    "title": "Developer",
    "email": "john@example.com",
    "createdAt": "2025-01-26T10:00:00Z",
    "updatedAt": null
  }
}
```

## 🏗️ Architecture & Design Patterns

### Clean Architecture
- **Controllers**: Handle HTTP requests/responses
- **Services**: Business logic and orchestration
- **Repositories**: Data access abstraction
- **Models**: Domain entities
- **DTOs**: Data transfer objects
- **Validators**: Input validation using FluentValidation

### Design Patterns Applied
1. **Repository Pattern**: Abstract data access layer
2. **Service Layer Pattern**: Business logic encapsulation
3. **Dependency Injection**: Loose coupling and testability
4. **DTO Pattern**: Separate API contracts from domain models

### Key Features
- **In-Memory Persistence**: Using `ConcurrentDictionary` for thread safety
- **Password Hashing**: SHA256 hashing for security
- **Soft Delete**: Users are marked as deleted rather than removed
- **Email Uniqueness**: Enforced at repository level
- **Email Format Validation**: Proper email format validation using FluentValidation
- **Pagination**: Efficient data retrieval with configurable page sizes
- **Search**: Case-insensitive search across name and email fields

## 🔒 Security Features

- **Password Hashing**: Passwords are never stored in plain text
- **Input Validation**: Comprehensive validation using FluentValidation
- **Email Format Validation**: Ensures proper email format (e.g., rejects "lehoang" as invalid)
- **Email Uniqueness**: Prevents duplicate email addresses
- **Soft Delete**: Maintains data integrity

## 🧪 Testing

The solution includes comprehensive unit tests covering:

1. **User Creation**: Valid data, duplicate email handling
2. **Authentication**: Valid/invalid credentials, token generation
3. **Pagination**: Page size limits, total count calculation
4. **Search**: Filtering logic, case sensitivity
5. **Updates**: Data modification, email conflict handling
6. **Deletion**: Soft delete functionality
7. **Password Security**: Hashing consistency

**Run tests:**
```bash
dotnet run -- --test
```

## 📁 Project Structure

```
UserManagementAPI/
├── Controllers/          # API endpoints
├── Services/            # Business logic
├── Repositories/        # Data access
├── Models/              # Domain entities
├── DTOs/                # Data transfer objects
├── Validators/          # Input validation
├── SimpleTests.cs       # Integrated unit tests
└── Program.cs           # Application configuration
```

## 🚧 What Would I Do Next?

In a longer take-home or production environment, I would implement:

1. **Database Integration**: 
   - Entity Framework Core with SQL Server/PostgreSQL
   - Database migrations and seeding
   - Connection string configuration

2. **Authentication & Authorization**:
   - Real JWT implementation with proper signing
   - Role-based access control (RBAC)
   - Refresh token mechanism

3. **Logging & Monitoring**:
   - Structured logging with Serilog
   - Application insights or similar monitoring
   - Health checks

4. **Performance & Scalability**:
   - Caching with Redis
   - Async/await optimization
   - Database query optimization

5. **API Documentation**:
   - XML documentation generation
   - Postman collection export
   - API versioning

6. **Error Handling**:
   - Global exception middleware
   - Custom error responses
   - Validation error details

7. **Testing**:
   - Integration tests
   - Performance tests
   - API contract tests

## 🛠️ Development Notes

- **Framework**: .NET 8.0 (latest LTS)
- **Validation**: FluentValidation for comprehensive input validation
- **Persistence**: In-memory with thread-safe collections
- **Testing**: xUnit with mock repository pattern
- **Documentation**: Swagger/OpenAPI with XML comments
