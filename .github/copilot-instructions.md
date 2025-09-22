# joke-machine Development Guidelines

Auto-generated from all feature plans. Last updated: 2025-09-22

## Active Technologies
- C# (.NET 8.0) for backend, JavaScript/TypeScript (React 18+) for frontend + ASP.NET Core Web API, Entity Framework Core, HttpClient, React, Axios, React Router (001-develop-joke-machine)
- **Backend**: Microsoft.Extensions.Http.Polly for retry policies, xUnit + Moq for testing, Swagger/OpenAPI
- **Frontend**: Jest + React Testing Library for testing, ESLint for linting
- **Integration**: CORS, middleware pipeline, memory caching, external API integration

## Project Structure
```
backend/
├── src/
│   ├── Controllers/        # API controllers (JokesController, HealthController)
│   ├── Services/          # Business logic (JokeService, CacheService)
│   ├── Models/            # Data models (Joke, JokeResponse, ErrorResponse)
│   └── Middleware/        # Custom middleware (Logging, ErrorHandling)
├── tests/
│   ├── Contract/          # Contract tests
│   ├── Unit/              # Unit tests
│   └── Integration/       # Integration tests
└── Program.cs             # Application entry point with DI, CORS, middleware

frontend/
├── src/
│   ├── components/        # React components (Joke, JokeButton, Footer)
│   ├── services/          # API service layer
│   └── tests/            # Component tests
├── public/               # Static assets
└── package.json          # Dependencies and scripts
```

## Implementation Status
**Current Phase**: Phase 3.5 Polish COMPLETED (T001-T040 ✅)
**Status**: PRODUCTION READY

### Completed Features
- ✅ Backend API with joke retrieval from multiple external APIs
- ✅ React frontend with button-click joke display
- ✅ Error handling and retry logic with Polly
- ✅ Request/response logging middleware
- ✅ Memory caching for API responses
- ✅ CORS configuration for frontend-backend communication
- ✅ Comprehensive test suite (contract, unit, integration, performance)
- ✅ Professional documentation (README files)
- ✅ Modern CSS design system with responsive layout
- ✅ Code refactoring with eliminated duplication and centralized utilities

### External API Integration
- **Official Joke API**: `https://official-joke-api.appspot.com/random_joke`
- **icanhazdadjoke**: `https://icanhazdadjoke.com/` (requires Accept/User-Agent headers)

## Commands
Backend: `dotnet build`, `dotnet run`, `dotnet test`
Frontend: `npm start`, `npm test`, `npm run lint`

## Code Style
- **C# (.NET 8.0)**: Follow standard .NET conventions, async/await patterns
- **React/JavaScript**: Functional components with hooks, modern ES6+ syntax
- **Testing**: TDD approach - tests written before implementation

## Recent Changes
- 001-develop-joke-machine: Implemented complete joke machine with constitutional development approach
- Added Polly retry policies for resilient external API calls
- Implemented middleware pipeline with logging and error handling
- Created caching layer for improved performance
- Established frontend-backend integration with CORS
- Completed Phase 3.5 polish with comprehensive testing, documentation, styling, and refactoring
- Production-ready codebase with all constitutional requirements satisfied

<!-- MANUAL ADDITIONS START -->
<!-- MANUAL ADDITIONS END -->