# External API Integration Requirements

**Date**: 2025-09-21  
**Feature**: Joke Machine API Integration  
**Purpose**: Detailed specifications for integrating with external joke APIs

## API Integration Specifications

### 1. Official Joke API Integration

#### Endpoint Configuration
- **URL**: `https://official-joke-api.appspot.com/jokes/random`
- **Method**: `GET`
- **Protocol**: HTTPS only
- **Port**: 443 (default HTTPS)

#### Request Requirements
```http
GET /jokes/random HTTP/1.1
Host: official-joke-api.appspot.com
User-Agent: {application-name}
Accept: application/json
```

**Required Headers**: None (optional User-Agent for identification)  
**Query Parameters**: None  
**Request Body**: None (GET request)

#### Response Handling
**Success Response (200 OK)**:
```json
{
  "type": "general",           // String: Joke category
  "setup": "Question text?",   // String: First part of joke  
  "punchline": "Answer text.", // String: Second part of joke
  "id": 123                    // Number: Unique identifier
}
```

**Field Validation**:
- `type`: Non-empty string (categories: "general", "programming", "dad", etc.)
- `setup`: Non-empty string, typically ends with "?"
- `punchline`: Non-empty string, completes the joke
- `id`: Positive integer, unique per joke

**Error Scenarios**:
- **Network timeout**: Retry next API after 5 seconds
- **HTTP 500/503**: Server error, try next API
- **Invalid JSON**: Malformed response, try next API
- **Missing fields**: Incomplete data, try next API

#### Implementation Notes
- No authentication required
- No rate limiting documented
- CORS enabled (`access-control-allow-origin: *`)
- Response always JSON format
- Average response time: 200-500ms

---

### 2. icanhazdadjoke API Integration

#### Endpoint Configuration
- **URL**: `https://icanhazdadjoke.com/`
- **Method**: `GET`
- **Protocol**: HTTPS only
- **Port**: 443 (default HTTPS)

#### Request Requirements
```http
GET / HTTP/1.1
Host: icanhazdadjoke.com
Accept: application/json
User-Agent: Joke-Machine-Dev (https://github.com/joke-machine)
```

**REQUIRED Headers**:
- `Accept: application/json` - **CRITICAL**: Without this, returns HTML
- `User-Agent: <app-name> (<contact-info>)` - **REQUIRED**: API monitoring

**Query Parameters**: None  
**Request Body**: None (GET request)

#### Response Handling
**Success Response (200 OK)**:
```json
{
  "id": "ZvPfFQukVvc",                    // String: Alphanumeric ID
  "joke": "Complete joke text here.",     // String: Single-line joke
  "status": 200                           // Number: HTTP status
}
```

**Field Validation**:
- `id`: Non-empty alphanumeric string (11 characters typical)
- `joke`: Non-empty string, complete joke in one line
- `status`: Number, should always be 200 for success

**Error Scenarios**:
- **Missing Accept header**: Returns HTML instead of JSON
- **Missing User-Agent**: May be blocked or throttled
- **Network timeout**: Retry logic same as Official Joke API
- **HTTP errors**: Standard 4xx/5xx handling

#### Implementation Notes
- Authentication not required
- Rate limiting via User-Agent monitoring
- Must include proper headers for JSON response
- Alternative endpoints available but not needed
- Average response time: 300-600ms

---

## Backend Implementation Requirements

### HTTP Client Configuration
```csharp
// Configure HttpClient with proper settings
var httpClient = new HttpClient();
httpClient.Timeout = TimeSpan.FromSeconds(5);  // 5-second timeout
httpClient.DefaultRequestHeaders.Add("User-Agent", "Joke-Machine-Dev (contact@example.com)");
```

### Request Sequence Logic
1. **Primary Request**: Official Joke API (simpler, no special headers)
2. **Fallback Request**: icanhazdadjoke API (requires special headers)
3. **Error Response**: "Service Busted - Try Again Later"

### Response Transformation
#### From Official Joke API:
```csharp
// Transform to unified format
var jokeResponse = new JokeResponse
{
    Id = apiResponse.Id.ToString(),
    Content = null,  // Keep separate for two-part jokes
    Setup = apiResponse.Setup,
    Punchline = apiResponse.Punchline,
    Source = "official-joke-api",
    Category = apiResponse.Type,
    Timestamp = DateTime.UtcNow
};
```

#### From icanhazdadjoke API:
```csharp
// Transform to unified format  
var jokeResponse = new JokeResponse
{
    Id = apiResponse.Id,
    Content = apiResponse.Joke,
    Setup = null,    // Single-line jokes don't have setup
    Punchline = null,
    Source = "icanhazdadjoke", 
    Category = null, // No category provided
    Timestamp = DateTime.UtcNow
};
```

### Error Handling Strategy
```csharp
public async Task<JokeResponse> GetRandomJokeAsync()
{
    // Try Official Joke API first
    try 
    {
        var officialJoke = await GetOfficialJokeAsync();
        if (officialJoke != null) return officialJoke;
    }
    catch (Exception ex)
    {
        _logger.LogWarning($"Official Joke API failed: {ex.Message}");
    }

    // Fallback to icanhazdadjoke
    try
    {
        var dadJoke = await GetDadJokeAsync();
        if (dadJoke != null) return dadJoke;
    }
    catch (Exception ex)
    {
        _logger.LogWarning($"icanhazdadjoke API failed: {ex.Message}");
    }

    // Both APIs failed
    throw new ServiceUnavailableException("Service Busted - Try Again Later");
}
```

### Caching Strategy
- **Cache Duration**: 5 minutes per unique joke
- **Cache Key**: `joke_{source}_{id}`
- **Cache Miss**: Always fetch fresh from APIs (no stale data)
- **Memory Pressure**: LRU eviction when memory constrained

### Logging Requirements
```csharp
// Log API calls for monitoring
_logger.LogInformation($"Fetching joke from {apiSource}");
_logger.LogInformation($"Joke retrieved: {joke.Id} from {joke.Source} in {elapsed}ms");
_logger.LogWarning($"API {apiSource} failed: {error.Message}");
```

---

## Testing Requirements

### Unit Tests
- Mock HttpClient responses for both APIs
- Test successful response transformation
- Test error handling for each failure scenario
- Test timeout behavior
- Test header requirements

### Integration Tests  
- Test against live APIs (with rate limiting consideration)
- Verify response formats match documentation
- Test fallback sequence works correctly
- Measure actual response times

### Contract Tests
- Validate response schemas against OpenAPI spec
- Ensure all required fields present
- Test error response formats
- Verify HTTP status codes

---

## Monitoring & Observability

### Metrics to Track
- **Response Times**: Per API endpoint
- **Success Rates**: Percentage successful calls per API
- **Error Rates**: Types of failures encountered
- **Fallback Usage**: How often backup API is used

### Health Checks
- Periodic health checks to both APIs
- Circuit breaker pattern if sustained failures
- Health endpoint reporting API status

### Alerting
- Alert if both APIs down for >5 minutes
- Alert if response times exceed 2 seconds
- Alert if error rate exceeds 10%

---

**Implementation Priority**: Critical - Both APIs must be correctly implemented for core functionality