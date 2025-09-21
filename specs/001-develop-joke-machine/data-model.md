# Data Model: Joke Machine

**Date**: 2025-09-21  
**Feature**: Random Joke Retrieval System

## Core Entities

### Joke
**Purpose**: Represents a joke retrieved from external APIs  
**Lifecycle**: Request → Response → Display → Discard

**Fields**:
- `Id` (string): Unique identifier for the joke
- `Content` (string): The joke text content
- `Setup` (string, optional): Setup portion for two-part jokes
- `Punchline` (string, optional): Punchline portion for two-part jokes
- `Source` (string): API source identifier
- `Category` (string, optional): Joke category if available
- `CreatedAt` (DateTime): When joke was retrieved

**Validation Rules**:
- Content OR (Setup + Punchline) must be present
- Content must be non-empty and max 1000 characters
- Source must be one of: "official-joke-api", "icanhazdadjoke"

**State Transitions**:
- Created → Displayed → Replaced (by next joke)

### JokeApiResponse
**Purpose**: Standardized response from external APIs  
**Lifecycle**: API Call → Parse → Transform to Joke

**Fields**:
- `Success` (bool): Whether API call succeeded
- `Content` (string): Raw joke content
- `Setup` (string, optional): Setup for structured jokes
- `Punchline` (string, optional): Punchline for structured jokes
- `ErrorMessage` (string, optional): Error details if failed
- `Source` (string): Which API responded

**Validation Rules**:
- If Success = true, Content OR (Setup + Punchline) required
- If Success = false, ErrorMessage required

### PageRender
**Purpose**: Tracks page render timestamps for footer display  
**Lifecycle**: Page Load → Button Click → Update

**Fields**:
- `Timestamp` (DateTime): Current render time
- `FormattedDisplay` (string): User-friendly format

**Validation Rules**:
- Timestamp must be current UTC time
- FormattedDisplay follows format: "Last updated: MM/dd/yyyy HH:mm:ss"

## API Contracts

### External API Schemas

#### Official Joke API Response
**Endpoint**: `GET https://official-joke-api.appspot.com/jokes/random`  
**Headers**: None required
```json
{
  "type": "string",      // Joke category (required)
  "setup": "string",     // First part of joke (required)  
  "punchline": "string", // Second part of joke (required)
  "id": number           // Numeric identifier (required)
}
```
**Example**:
```json
{
  "type": "general",
  "setup": "What is a vampire's favorite fruit?",
  "punchline": "A blood orange.",
  "id": 241
}
```

#### icanhazdadjoke API Response  
**Endpoint**: `GET https://icanhazdadjoke.com/`  
**Required Headers**:
- `Accept: application/json` 
- `User-Agent: Joke-Machine-Dev (https://github.com/joke-machine)`
```json
{
  "id": "string",      // Alphanumeric identifier (required)
  "joke": "string",    // Complete joke text (required)
  "status": number     // HTTP status code (required, always 200)
}
```
**Example**:
```json
{
  "id": "ZvPfFQukVvc", 
  "joke": "The word queue is ironic. It's just q with a bunch of silent letters waiting in line.",
  "status": 200
}
```

### API Error Responses

#### Network/Timeout Errors
- Connection timeout (>5 seconds)
- DNS resolution failures  
- Network unreachable

#### HTTP Error Responses
- **4xx**: Client errors (malformed requests)
- **5xx**: Server errors (API downtime)
- **Non-200 status**: Unexpected response codes

#### Malformed Response Errors
- Invalid JSON structure
- Missing required fields
- Incorrect data types

## Entity Relationships

```
JokeApiResponse → transforms to → Joke
PageRender → updates on → Joke retrieval
```

## Domain Rules

1. **Single Joke Display**: Only one joke visible at a time
2. **Source Rotation**: Alternate between APIs for variety
3. **Error Handling**: Failed API calls don't update display
4. **Timestamp Accuracy**: Footer updates on every successful joke retrieval
5. **Content Safety**: No content validation beyond length (external APIs trusted)

---

**Validation**: All entities map to functional requirements FR-001 through FR-011