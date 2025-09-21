# Tasks: Joke Machine - Random Joke Retrieval System

**Input**: Design documents from `/specs/001-develop-joke-machine/`
**Prerequisites**: plan.md (required), research.md, data-model.md, contracts/

## Execution Flow (main)
```
1. Load plan.md from feature directory
   → If not found: ERROR "No implementation plan found"
   → Extract: tech stack, libraries, structure
2. Load optional design documents:
   → data-model.md: Extract entities → model tasks
   → contracts/: Each file → contract test task
   → research.md: Extract decisions → setup tasks
3. Generate tasks by category:
   → Setup: project init, dependencies, linting
   → Tests: contract tests, integration tests
   → Core: models, services, CLI commands
   → Integration: DB, middleware, logging
   → Polish: unit tests, performance, docs
4. Apply task rules:
   → Different files = mark [P] for parallel
   → Same file = sequential (no [P])
   → Tests before implementation (TDD)
5. Number tasks sequentially (T001, T002...)
6. Generate dependency graph
7. Create parallel execution examples
8. Validate task completeness:
   → All contracts have tests?
   → All entities have models?
   → All endpoints implemented?
9. Return: SUCCESS (tasks ready for execution)
```

## Format: `[ID] [P?] Description`
- **[P]**: Can run in parallel (different files, no dependencies)
- Include exact file paths in descriptions

## Path Conventions
- **Web app**: `backend/src/`, `frontend/src/`
- Structure based on plan.md: Option 2 (Web application)

## Phase 3.1: Setup
- [ ] T001 Create backend project structure in backend/src/
- [ ] T002 Create frontend project structure in frontend/src/
- [ ] T003 [P] Initialize .NET 8.0 Web API project with dependencies in backend/
- [ ] T004 [P] Initialize React 18+ project with dependencies in frontend/
- [ ] T005 [P] Configure backend linting and formatting in backend/.editorconfig
- [ ] T006 [P] Configure frontend linting (ESLint) in frontend/.eslintrc.js

## Phase 3.2: Tests First (TDD) ⚠️ MUST COMPLETE BEFORE 3.3
**CRITICAL: These tests MUST be written and MUST FAIL before ANY implementation**
- [ ] T007 [P] Backend contract tests in backend/tests/Contract/JokeApiContractTests.cs
- [ ] T008 [P] Frontend contract tests in frontend/src/tests/JokeMachineFrontendContractTests.test.js
- [ ] T009 [P] Backend health endpoint tests in backend/tests/Contract/HealthCheckContractTests.cs
- [ ] T010 [P] Frontend component unit tests in frontend/src/components/__tests__/
- [ ] T011 [P] Backend joke service unit tests in backend/tests/Unit/JokeServiceTests.cs
- [ ] T012 [P] External API integration tests in backend/tests/Integration/ExternalApiTests.cs

## Phase 3.3: Core Implementation (ONLY after tests are failing)
- [ ] T013 [P] Joke model in backend/src/Models/Joke.cs
- [ ] T014 [P] JokeResponse model in backend/src/Models/JokeResponse.cs
- [ ] T015 [P] ErrorResponse model in backend/src/Models/ErrorResponse.cs
- [ ] T016 [P] React Joke component in frontend/src/components/Joke.js
- [ ] T017 [P] React JokeButton component in frontend/src/components/JokeButton.js
- [ ] T018 [P] React Footer component in frontend/src/components/Footer.js
- [ ] T019 IJokeService interface in backend/src/Services/IJokeService.cs
- [ ] T020 JokeService implementation in backend/src/Services/JokeService.cs
- [ ] T021 JokesController in backend/src/Controllers/JokesController.cs
- [ ] T022 HealthController in backend/src/Controllers/HealthController.cs
- [ ] T023 Main App component in frontend/src/App.js
- [ ] T024 API service layer in frontend/src/services/api.js

## Phase 3.4: Integration
- [ ] T025 Configure HttpClient with retry policies in backend/src/Program.cs
- [ ] T026 Configure CORS for frontend in backend/src/Program.cs
- [ ] T027 Add request/response logging middleware in backend/src/Middleware/LoggingMiddleware.cs
- [ ] T028 Configure error handling middleware in backend/src/Middleware/ErrorHandlingMiddleware.cs
- [ ] T029 Implement caching for external API responses in backend/src/Services/CacheService.cs
- [ ] T030 Connect frontend to backend API in frontend/src/services/api.js
- [ ] T031 Add loading states and error handling in frontend/src/components/

## Phase 3.5: Polish
- [ ] T032 [P] Backend unit tests for models in backend/tests/Unit/ModelTests.cs
- [ ] T033 [P] Backend unit tests for controllers in backend/tests/Unit/ControllerTests.cs
- [ ] T034 [P] Frontend unit tests for services in frontend/src/services/__tests__/
- [ ] T035 [P] Performance tests for API response times in backend/tests/Performance/
- [ ] T036 [P] Update backend README.md with API documentation
- [ ] T037 [P] Update frontend README.md with component documentation
- [ ] T038 [P] Add CSS styling for responsive design in frontend/src/styles/
- [ ] T039 Remove code duplication and refactor
- [ ] T040 Run quickstart.md validation tests

## Dependencies
**Critical Dependency Rules**:
- Setup (T001-T006) must complete before any other tasks
- Tests (T007-T012) must complete and FAIL before implementation (T013-T031)
- Models (T013-T015) must complete before services (T019-T020)
- Services (T019-T020) must complete before controllers (T021-T022)
- Backend API (T021-T022) must be functional before frontend integration (T030-T031)
- Core implementation (T013-T031) must complete before polish (T032-T040)

**Specific Dependencies**:
- T013-T015 (Models) block T019-T020 (Services)
- T019-T020 (Services) block T021-T022 (Controllers)
- T021-T022 (Controllers) block T030 (Frontend API integration)
- T025-T029 (Backend integration) block T030-T031 (Frontend integration)

## Parallel Execution Groups

### Group 1: Setup (can run in parallel)
```bash
T003: Initialize .NET 8.0 Web API project with dependencies in backend/
T004: Initialize React 18+ project with dependencies in frontend/
T005: Configure backend linting and formatting in backend/.editorconfig
T006: Configure frontend linting (ESLint) in frontend/.eslintrc.js
```

### Group 2: Contract Tests (must fail before implementation)
```bash
T007: Backend contract tests in backend/tests/Contract/JokeApiContractTests.cs
T008: Frontend contract tests in frontend/src/tests/JokeMachineFrontendContractTests.test.js
T009: Backend health endpoint tests in backend/tests/Contract/HealthCheckContractTests.cs
T010: Frontend component unit tests in frontend/src/components/__tests__/
T011: Backend joke service unit tests in backend/tests/Unit/JokeServiceTests.cs
T012: External API integration tests in backend/tests/Integration/ExternalApiTests.cs
```

### Group 3: Models (can run in parallel)
```bash
T013: Joke model in backend/src/Models/Joke.cs
T014: JokeResponse model in backend/src/Models/JokeResponse.cs
T015: ErrorResponse model in backend/src/Models/ErrorResponse.cs
T016: React Joke component in frontend/src/components/Joke.js
T017: React JokeButton component in frontend/src/components/JokeButton.js
T018: React Footer component in frontend/src/components/Footer.js
```

### Group 4: Polish Tasks (can run in parallel)
```bash
T032: Backend unit tests for models in backend/tests/Unit/ModelTests.cs
T033: Backend unit tests for controllers in backend/tests/Unit/ControllerTests.cs
T034: Frontend unit tests for services in frontend/src/services/__tests__/
T035: Performance tests for API response times in backend/tests/Performance/
T036: Update backend README.md with API documentation
T037: Update frontend README.md with component documentation
T038: Add CSS styling for responsive design in frontend/src/styles/
```

## External API Integration Requirements
Based on api-integration-requirements.md:

### Official Joke API Integration
- **Endpoint**: `https://official-joke-api.appspot.com/jokes/random`
- **Headers**: None required
- **Response**: `{"type":"string","setup":"string","punchline":"string","id":number}`

### icanhazdadjoke API Integration  
- **Endpoint**: `https://icanhazdadjoke.com/`
- **Required Headers**: 
  - `Accept: application/json`
  - `User-Agent: Joke-Machine-Dev (contact@example.com)`
- **Response**: `{"id":"string","joke":"string","status":number}`

## Validation Checklist
*GATE: Checked before task execution*

- [x] All contracts have corresponding tests (T007-T012)
- [x] All entities have model tasks (T013-T015)
- [x] All tests come before implementation (T007-T012 before T013-T031)
- [x] Parallel tasks truly independent (different files)
- [x] Each task specifies exact file path
- [x] No task modifies same file as another [P] task
- [x] External API requirements documented
- [x] TDD approach enforced (tests must fail first)

## Constitutional Compliance
- **Specification-First**: Tasks implement FR-001 through FR-011 from spec.md
- **Test-Driven Development**: All tests written before implementation (Phase 3.2 before 3.3)
- **Template-Driven Workflow**: Following tasks template structure
- **Constitution Compliance**: All gates passed in plan.md
- **Technology Agnostic**: Supporting specified .NET/React stack

---

**Status**: Ready for execution - 40 tasks generated following TDD approach