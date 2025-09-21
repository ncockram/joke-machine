# Quickstart Guide: Joke Machine

**Feature**: Random Joke Retrieval System  
**Target Audience**: Developers, Testers, Product Managers  
**Estimated Time**: 5-10 minutes

## Prerequisites

- .NET 8.0 SDK installed
- Node.js 18+ installed
- Modern web browser (Chrome, Firefox, Edge, Safari)
- Internet connection (for external joke APIs)

## Quick Setup & Validation

### Backend Setup (2 minutes)
```bash
# Navigate to backend directory
cd backend

# Restore packages
dotnet restore

# Run backend API
dotnet run
```
**Expected Result**: API starts on `https://localhost:5001` and `http://localhost:5000`

### Frontend Setup (2 minutes)
```bash
# Navigate to frontend directory (new terminal)
cd frontend

# Install dependencies
npm install

# Start development server
npm start
```
**Expected Result**: React app opens in browser at `http://localhost:3000`

### Validation Tests (1-2 minutes)

#### Test 1: Basic Functionality
1. **Action**: Open browser to `http://localhost:3000`
2. **Expected**: See "Welcome To Joke-Machine" centered at top
3. **Expected**: See "New Joke?" button centered below
4. **Expected**: See empty area below button
5. **Expected**: See footer with "Last updated: [timestamp]"

#### Test 2: Joke Retrieval
1. **Action**: Click "New Joke?" button
2. **Expected**: Button becomes disabled temporarily
3. **Expected**: Joke appears in previously empty area (centered)
4. **Expected**: Footer timestamp updates
5. **Expected**: Button re-enables

#### Test 3: Joke Replacement
1. **Action**: Click "New Joke?" button again
2. **Expected**: Previous joke clears
3. **Expected**: New joke appears (likely different)
4. **Expected**: Footer timestamp updates again

#### Test 4: Error Handling (Optional)
1. **Action**: Stop backend server (Ctrl+C)
2. **Action**: Click "New Joke?" button in frontend
3. **Expected**: See "Service Busted - Try Again Later" message

## API Testing (Optional)

### Health Check
```bash
curl http://localhost:5000/api/health
```
**Expected Response**:
```json
{
  "status": "healthy",
  "timestamp": "2025-09-21T10:30:00Z"
}
```

### Direct Joke API
```bash
curl http://localhost:5000/api/jokes/random
```
**Expected Response Examples**:

**From Official Joke API** (two-part format):
```json
{
  "id": "241",
  "content": null,
  "setup": "What is a vampire's favorite fruit?",
  "punchline": "A blood orange.",
  "source": "official-joke-api",
  "category": "general",
  "timestamp": "2025-09-21T10:30:00Z"
}
```

**From icanhazdadjoke API** (single-line format):
```json
{
  "id": "ZvPfFQukVvc", 
  "content": "The word queue is ironic. It's just q with a bunch of silent letters waiting in line.",
  "setup": null,
  "punchline": null,
  "source": "icanhazdadjoke",
  "category": null,
  "timestamp": "2025-09-21T10:30:00Z"
}
```

### Test External APIs Directly (Debugging)

**Official Joke API**:
```bash
curl https://official-joke-api.appspot.com/jokes/random
```
Expected: `{"type":"general","setup":"...","punchline":"...","id":123}`

**icanhazdadjoke API** (with required headers):
```bash
curl -H "Accept: application/json" -H "User-Agent: Joke-Machine-Test" https://icanhazdadjoke.com/
```
Expected: `{"id":"abc123","joke":"...","status":200}`

## Run Automated Tests

### Backend Tests
```bash
cd backend
dotnet test
```
**Expected**: All contract and unit tests pass

### Frontend Tests
```bash
cd frontend
npm test
```
**Expected**: All React component tests pass

## User Story Validation

### Primary User Story: "Get Random Jokes for Entertainment"
**Scenario**: User wants to see random jokes quickly and easily

1. **✅ Given**: User visits the application
   **When**: Page loads
   **Then**: Clean interface with welcome message and joke button visible

2. **✅ Given**: User wants a joke
   **When**: User clicks "New Joke?" button
   **Then**: Random joke appears immediately with visual feedback

3. **✅ Given**: User wants another joke
   **When**: User clicks button again
   **Then**: Previous joke clears, new joke appears

4. **✅ Given**: External APIs are down
   **When**: User clicks button
   **Then**: Clear error message displayed instead of broken experience

## Performance Validation

### Response Time Check
```bash
# Test API response time
curl -w "@curl-format.txt" -o /dev/null -s http://localhost:5000/api/jokes/random
```

**Expected**: Total time < 500ms (constitutional requirement)

### Load Testing (Optional)
```bash
# Simple concurrent requests test
for i in {1..10}; do
  curl http://localhost:5000/api/jokes/random &
done
wait
```

**Expected**: All requests complete successfully

## Troubleshooting

### Common Issues

**Issue**: "Port already in use" error  
**Solution**: Change ports in backend (launchSettings.json) or frontend (package.json)

**Issue**: CORS errors in browser  
**Solution**: Verify backend CORS configuration includes frontend URL

**Issue**: No jokes loading  
**Solution**: Check internet connection and external API availability

**Issue**: Tests failing  
**Solution**: Ensure both backend and frontend are running for integration tests

### Verification Checklist

- [ ] Backend API responds on configured port
- [ ] Frontend loads without console errors
- [ ] Welcome message displays correctly (centered)
- [ ] Button click retrieves and displays jokes
- [ ] Footer timestamp updates on each joke
- [ ] Button disables during requests
- [ ] Error handling works when backend is stopped
- [ ] All automated tests pass
- [ ] Performance requirements met (<500ms, <2s load)

## Success Criteria Met

If all validation tests pass, the implementation successfully fulfills:
- **FR-001** through **FR-011**: All functional requirements
- **Constitutional Requirements**: TDD, specification compliance
- **User Experience**: Clean, responsive, error-tolerant interface
- **Performance Goals**: Fast response times and good user feedback

---

**Next Steps**: Proceed to `/tasks` command for detailed implementation task generation