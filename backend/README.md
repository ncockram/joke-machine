# Joke Machine Backend API

A robust .NET 8.0 Web API that fetches random jokes from multiple external APIs with comprehensive error handling, retry policies, and caching.

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Running the API
```bash
cd backend
dotnet restore
dotnet run
```

The API will be available at: `http://localhost:5092`

### Health Check
Verify the API is running:
```bash
curl http://localhost:5092/Health
```

## 📋 API Documentation

### Endpoints

#### GET /api/jokes
Retrieves a random joke from external joke APIs with fallback support.

**Response Format:**
```json
{
  "setup": "Why did the chicken cross the road?",
  "punchline": "To get to the other side!",
  "source": "official-joke-api"
}
```

**Status Codes:**
- `200 OK` - Successfully retrieved joke
- `500 Internal Server Error` - All external APIs failed
- `503 Service Unavailable` - Temporary service issues

#### GET /Health
Health check endpoint for monitoring and load balancer status.

**Response:**
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**Status Codes:**
- `200 OK` - Service is healthy

## 🏗️ Architecture

### Project Structure
```
backend/
├── src/
│   ├── Controllers/
│   │   ├── JokesController.cs    # Main API controller
│   │   └── HealthController.cs   # Health check endpoint
│   ├── Services/
│   │   ├── JokeService.cs        # Business logic for joke retrieval
│   │   └── CacheService.cs       # Memory caching implementation
│   ├── Models/
│   │   ├── Joke.cs              # Core joke model
│   │   ├── JokeResponse.cs      # API response model
│   │   └── ErrorResponse.cs     # Error handling model
│   └── Middleware/
│       ├── RequestLoggingMiddleware.cs  # Request/response logging
│       └── GlobalExceptionMiddleware.cs # Global error handling
├── tests/
│   ├── Unit/                    # Unit tests
│   ├── Integration/             # Integration tests
│   ├── Contract/                # Contract tests
│   └── Performance/             # Performance tests
└── Program.cs                   # Application entry point
```

### Core Components

#### JokeService
- **Primary Responsibility**: Orchestrate joke retrieval from external APIs
- **Features**: 
  - Multi-API fallback support
  - Polly retry policies with exponential backoff
  - Circuit breaker pattern for failing APIs
  - Memory caching for improved performance
- **External APIs**:
  - Official Joke API: `https://official-joke-api.appspot.com/random_joke`
  - icanhazdadjoke: `https://icanhazdadjoke.com/`

#### Middleware Pipeline
1. **Request Logging**: Logs all incoming requests with correlation IDs
2. **Global Exception Handling**: Catches and formats all unhandled exceptions
3. **CORS**: Configured for frontend integration
4. **Response Caching**: Adds appropriate cache headers

#### Caching Strategy
- **Type**: In-memory caching using IMemoryCache
- **TTL**: 5 minutes for joke responses
- **Benefits**: Reduces external API calls and improves response times

## 🛠️ Development

### Building the Project
```bash
dotnet build
```

### Running Tests
```bash
# Run all tests
dotnet test

# Run specific test category
dotnet test --filter Category=Unit
dotnet test --filter Category=Integration
dotnet test --filter Category=Performance
```

### Test Coverage
- **Unit Tests**: Controllers, Services, Models (90%+ coverage)
- **Integration Tests**: End-to-end API testing
- **Contract Tests**: External API contract validation
- **Performance Tests**: Response time and load testing

### Code Quality Tools
- **StyleCop**: Code style analysis
- **SonarAnalyzer**: Code quality and security analysis
- **xUnit**: Testing framework
- **Moq**: Mocking framework for unit tests

## 🔧 Configuration

### Application Settings
Configure the application via `appsettings.json` or environment variables:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "HttpClientSettings": {
    "TimeoutSeconds": 30,
    "RetryCount": 3
  },
  "CacheSettings": {
    "DefaultTtlMinutes": 5
  }
}
```

### Environment Variables
- `ASPNETCORE_ENVIRONMENT`: Development/Production/Staging
- `ASPNETCORE_URLS`: Override default port binding
- `JOKE_API_TIMEOUT`: Override HTTP client timeout (seconds)

## 🚦 Error Handling

### Error Response Format
```json
{
  "error": "Service temporarily unavailable",
  "details": "All external joke APIs are currently unavailable",
  "timestamp": "2024-01-15T10:30:00Z",
  "correlationId": "abc123-def456-ghi789"
}
```

### Common Error Scenarios
- **External API Failures**: Graceful fallback between multiple APIs
- **Network Timeouts**: Configurable timeout with retry logic
- **Rate Limiting**: Exponential backoff when APIs return 429
- **Malformed Responses**: Validation and sanitization of external data

## 📊 Monitoring & Observability

### Logging
- **Framework**: Microsoft.Extensions.Logging
- **Correlation IDs**: Track requests across components
- **Structured Logging**: JSON format for production environments

### Metrics
- Request/response times
- External API success rates
- Cache hit/miss ratios
- Error rates by category

### Health Checks
- **Endpoint**: `/Health`
- **Checks**: 
  - Application status
  - External API connectivity (optional)
  - Database connectivity (if applicable)

## 🔒 Security

### CORS Configuration
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

### Rate Limiting
- Consider implementing rate limiting for production use
- Use middleware like AspNetCoreRateLimit
- Configure based on user/IP/API key

### API Security Best Practices
- Input validation on all endpoints
- Sanitization of external API responses
- Secure headers in responses
- No sensitive data in logs

## 🚀 Deployment

### Production Considerations
1. **Environment Configuration**: Use production appsettings
2. **HTTPS**: Enable HTTPS in production
3. **Load Balancing**: Use health check endpoint
4. **Monitoring**: Implement application insights
5. **Scaling**: Consider horizontal scaling for high load

### Docker Support
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY . .
EXPOSE 80
ENTRYPOINT ["dotnet", "JokeMachine.Api.dll"]
```

### Performance Benchmarks
- **Response Time**: < 500ms (95th percentile)
- **Throughput**: > 100 requests/second
- **Availability**: 99.9% uptime target
- **Cache Hit Rate**: > 80% for repeated requests

## 🤝 Contributing

1. Follow .NET coding conventions
2. Write unit tests for new features
3. Update documentation for API changes
4. Run full test suite before committing
5. Use conventional commit messages

## 📜 License

This project is part of the joke-machine application developed using constitutional development principles.