# eCommerce Products API - Logging & Exception Handling

## Features Added

### 1. Global Exception Handling Middleware
- **Location**: `Middleware/GlobalExceptionHandlingMiddleware.cs`
- **Purpose**: Catches all unhandled exceptions and returns consistent error responses
- **Features**:
  - Logs all exceptions with trace IDs
  - Maps specific exception types to appropriate HTTP status codes
  - Returns JSON error responses with consistent format
  - Includes trace ID for request correlation

### 2. Application Logger Service
- **Location**: `Services/ApplicationLogger.cs`
- **Purpose**: Provides structured logging for all business operations
- **Features**:
  - Product lifecycle logging (create, update, delete, retrieve)
  - Performance tracking with operation timing
  - Validation error logging
  - Database error logging
  - Search operation logging

### 3. Serilog Integration
- **Configuration**: Enhanced logging with Serilog
- **Features**:
  - Console and file logging
  - Structured logging with properties
  - Different log levels for development and production
  - Rolling file logs by day
  - Request correlation with trace IDs

### 4. Enhanced Endpoints
All product endpoints now include:
- Operation start/completion logging
- Performance timing
- Error handling and logging
- Validation error logging
- Structured logging with request parameters

## Log Locations
- **Console**: Real-time logging during development
- **Files**: `logs/ecommerceproducts-*.log` (daily rotation)

## Configuration
- **Production**: `appsettings.json` - Information level logging
- **Development**: `appsettings.Development.json` - Debug level logging

## Usage Examples

### Successful Operations
```
[10:30:15 INF] Starting operation: CreateProduct with parameters: {"ProductName": "Test Product", "Category": "Test"}
[10:30:15 INF] Product created successfully. ProductId: 123e4567-e89b-12d3-a456-426614174000, ProductName: Test Product
[10:30:15 DBG] Completed operation: CreateProduct in 45.2ms
```

### Error Scenarios
```
[10:30:15 WRN] Product not found. ProductId: 123e4567-e89b-12d3-a456-426614174000
[10:30:15 ERR] An unhandled exception occurred while processing the request. TraceId: 0HMVBQ6Q7N123
```

### Validation Errors
```
[10:30:15 WRN] Validation error in CreateProduct. Errors: {"ProductName": ["ProductName is required."]}
```

## Exception Handling
The global exception middleware handles:
- `ArgumentNullException` ? 400 Bad Request
- `ArgumentException` ? 400 Bad Request  
- `KeyNotFoundException` ? 404 Not Found
- `UnauthorizedAccessException` ? 401 Unauthorized
- `InvalidOperationException` ? 400 Bad Request
- All other exceptions ? 500 Internal Server Error

All errors return a consistent JSON format:
```json
{
  "statusCode": 400,
  "message": "Invalid request parameters.",
  "traceId": "0HMVBQ6Q7N123"
}
```