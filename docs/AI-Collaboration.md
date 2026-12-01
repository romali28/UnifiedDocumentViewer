# AI Collaboration Journal

## Keyloop Technical Assessment

| Property | Details |
|---|---|
| Project | Keyloop Unified Document Viewer |
| Scenario | Scenario D |
| Business Domain | Operate |
| Implementation | Backend Service |
| Framework | ASP.NET Core Web API |
| Runtime | .NET 10 |
| Programming Language | C# |
| Primary AI Tool | ChatGPT |
| Development Environment | Visual Studio Code |
| Version Control | Git and GitHub |
| Automated Tests | 123 reported passed |
| Current Stage | Code Coverage and Final Engineering Review |

---

## 1. Introduction

Generative AI was used as an essential engineering
collaborator throughout the development of the
Keyloop Unified Document Viewer.

The objective was not simply to generate code,
but to use AI strategically to understand
requirements, evaluate architectural alternatives,
implement functionality, investigate defects
and verify application behaviour.

AI-generated recommendations were treated as
engineering proposals rather than automatically
accepted solutions.

The developer remains responsible for technical
decisions, implementation correctness, verification
and final submission quality.

---

## 2. Project Objective

Build a reliable and maintainable backend service
that retrieves and consolidates vehicle-related
documents from two mocked dealership systems.

The solution demonstrates:

- REST API development.
- Lightweight Clean Architecture.
- Dependency injection.
- Concurrent asynchronous programming.
- External HTTP integration.
- Persistent database integration.
- Partial failure handling.
- Retry and timeout strategies.
- Cooperative cancellation.
- Structured logging.
- Metrics and tracing instrumentation.
- Automated unit testing.
- Automated integration testing.
- Code coverage reporting.
- Responsible AI-assisted development.

---

## 3. AI Collaboration Strategy

### 3.1 Incremental Development

The project was divided into independently
manageable development stages:

1. Requirement analysis.
2. System architecture.
3. Domain modelling.
4. Application contracts.
5. Business logic.
6. Mock external systems.
7. Infrastructure implementation.
8. Database persistence.
9. REST API integration.
10. HTTP resilience.
11. Observability.
12. Unit testing.
13. Integration testing.
14. Code coverage analysis.
15. Final engineering review.

This approach reduced the complexity of reviewing
large AI-generated implementations.

### 3.2 Prompting Strategy

AI prompts provided relevant project context,
technical constraints and implementation objectives.

Typical instructions included:

- Target .NET 10.
- Use C# and ASP.NET Core.
- Follow lightweight Clean Architecture.
- Preserve existing functionality.
- Keep external dependencies replaceable.
- Use asynchronous HTTP communication.
- Propagate CancellationToken.
- Provide complete implementations.
- Explain important engineering decisions.
- Identify failure scenarios and edge cases.
- Avoid unnecessary infrastructure.
- Provide automated verification strategies.

### 3.3 Verification Strategy

AI-generated implementations were evaluated
through the following activities:

- Requirement traceability.
- Architecture review.
- Local compilation.
- Runtime execution.
- Debugging.
- Automated unit testing.
- REST API integration testing.
- Actual SQLite integration testing.
- Actual HTTP resilience testing.
- Code coverage analysis.

Expected results suggested by AI were not
treated as actual execution evidence.

### 3.4 Developer Ownership

The developer is responsible for:

- Selecting the assessment scenario.
- Applying implementation changes.
- Understanding generated code.
- Reviewing technical decisions.
- Running build and test commands.
- Investigating application errors.
- Recording actual verification results.
- Maintaining documentation.
- Explaining the solution independently.

---

## 4. AI Tools

### 4.1 ChatGPT

ChatGPT was used for:

- Requirement analysis.
- Architecture exploration.
- Technology comparison.
- Code implementation guidance.
- Debugging assistance.
- Refactoring suggestions.
- Test case identification.
- Automated test implementation.
- Documentation preparation.
- Technical interview preparation.

### 4.2 GitHub Copilot

GitHub Copilot was identified as an optional
development assistant.

No specific implementation contribution is
attributed to GitHub Copilot unless separately
recorded and verified.

---

## 5. Development Collaboration Sessions

---

## Session 01 - Requirement Analysis and Project Setup

### Objective

Understand the technical assessment, select a
scenario and establish the initial solution.

### AI Assistance

ChatGPT assisted with:

- Comparing available assessment scenarios.
- Understanding implementation requirements.
- Selecting a backend implementation.
- Creating the .NET solution.
- Establishing project structure.
- Configuring project dependencies.
- Preparing Git version control.

### Technical Decisions

- Select Scenario D - Unified Document Viewer.
- Implement the backend service.
- Use ASP.NET Core Web API.
- Target .NET 10.
- Use controller-based endpoints.
- Follow lightweight Clean Architecture.
- Use Git and GitHub.

### Engineering Review

Scenario D provides an opportunity to demonstrate
external integration, concurrency, persistence,
reliability and maintainable backend architecture.

The backend was selected instead of a complete
frontend to focus on these responsibilities.

### Verification

- Local .NET SDK availability confirmed.
- Git availability confirmed.
- Initial solution structure established.
- Source projects created.
- Project dependencies configured.

### Outcome

The project foundation was established.

---

## Session 02 - System Design and Architecture

### Objective

Define the architecture, business requirements,
data flow and reliability strategy.

### AI Assistance

ChatGPT assisted with:

- Functional requirements.
- Non-functional requirements.
- Architecture diagrams.
- Sequence diagrams.
- Database design.
- API contract design.
- Technology comparison.
- Observability planning.
- Reliability considerations.

### Technical Decisions

- Separate API, Application, Domain and Infrastructure.
- Host mock systems separately from the main API.
- Execute external requests concurrently.
- Persist search history in SQLite.
- Retrieve external document metadata on demand.
- Preserve successful results during partial failures.
- Avoid unnecessary distributed infrastructure.

### Alternatives Considered

| Selected | Alternative |
|---|---|
| Clean Architecture | Single-project application |
| REST | GraphQL |
| SQLite | Server-based database |
| Concurrent retrieval | Sequential retrieval |
| Live retrieval | Local document duplication |
| Local deployment | Cloud deployment |

### Engineering Review

The layered architecture introduces additional
projects and abstractions.

This trade-off is justified by the ability to
independently test business logic and replace
external integrations.

### Outcome

The architectural foundation and system design
document were established.

---

## Session 03 - Domain and Application Contracts

### Objective

Define business entities, enumerations, interfaces
and data transfer objects.

### AI Assistance

ChatGPT suggested strongly typed models,
asynchronous interfaces and cancellation support.

### Implemented Components

Domain:

- VehicleDocument.
- SearchHistory.
- DocumentSource.
- SearchStatus.

Application:

- ISalesApiClient.
- IServiceApiClient.
- ISearchHistoryRepository.
- IDocumentAggregationService.
- DocumentSearchRequest.
- DocumentSearchResponse.
- DocumentDto.
- SourceResult.

### Technical Decisions

- Keep Domain independent of infrastructure.
- Define dependency interfaces in Application.
- Use strongly typed business outcomes.
- Propagate cancellation tokens.
- Expose read-only document collections.
- Separate API response models from domain entities.

### Engineering Review

Application business logic must not depend
directly on HTTP transport or EF Core.

Interface abstractions simplify dependency
replacement and automated testing.

### Outcome

Core business models and application contracts
were established.

---

## Session 04 - VIN Validation and Document Aggregation

### Objective

Implement VIN validation, normalization,
concurrent retrieval and aggregation.

### AI Assistance

ChatGPT assisted with:

- VIN format validation.
- Regular expression design.
- Input normalization.
- Task.WhenAll coordination.
- LINQ aggregation.
- Document sorting.
- Source identification.
- Independent failure handling.
- Search history construction.

### Technical Decisions

- Require 17 permitted VIN characters.
- Exclude I, O and Q.
- Normalize input to uppercase.
- Remove surrounding whitespace.
- Preserve malformed internal characters.
- Start both external requests before awaiting.
- Handle expected source failures independently.
- Preserve documents from successful sources.
- Sort documents by creation timestamp.
- Apply secondary sorting by source and ID.
- Retain duplicate IDs across different sources.

### Search Outcomes

| Failed Sources | Status |
|---:|---|
| 0 | Success |
| 1 | PartialSuccess |
| 2 | Failed |

### Engineering Review

A successful empty response must not be treated
as an external system failure.

Client cancellation must propagate rather than
being incorrectly converted into partial success.

Unexpected application errors must not be
silently hidden.

### Outcome

The core document aggregation service was
implemented and subsequently verified through
automated unit tests.

---

## Session 05 - Mock External Dealership Systems

### Objective

Implement mocked Sales and Service APIs for
local integration and failure simulation.

### AI Assistance

ChatGPT assisted with:

- Mock application structure.
- Synthetic document data.
- REST endpoints.
- Response contracts.
- Asynchronous delays.
- Failure simulation.
- Timeout simulation.

### Technical Decisions

- Create an independent MockApis project.
- Host two logical systems within one process.
- Use synthetic vehicle information.
- Return document metadata.
- Support configurable simulation modes.
- Propagate cancellation in mock endpoints.

### Simulation Modes

| Mode | Behaviour |
|---|---|
| success | Return matching documents |
| empty | Return an empty collection |
| failure | Return HTTP 503 |
| timeout | Delay response by 10 seconds |
| unsupported | Return HTTP 400 |

### Engineering Review

Mock systems make development reproducible
without requiring real dealership access.

Both logical mock systems share a process.

Independent process-level isolation is not
simulated.

### Outcome

Mock Sales and Service APIs were implemented.

---

## Session 06 - Infrastructure HTTP Clients

### Objective

Implement external HTTP communication and
response mapping.

### AI Assistance

ChatGPT assisted with:

- Typed HTTP clients.
- IHttpClientFactory integration.
- Options Pattern.
- External response DTOs.
- JSON deserialization.
- External data validation.
- Dependency registration.

### Implemented Components

- SalesApiClient.
- ServiceApiClient.
- ExternalApiSettings.
- ExternalApiOptions.
- ExternalDocumentResponse.
- DependencyInjection.

### Technical Decisions

- Use separate typed HTTP clients.
- Externalize endpoint configuration.
- Propagate CancellationToken.
- Validate HTTP response status.
- Validate document identifiers and names.
- Reject malformed JSON.
- Reject incorrect VIN metadata.
- Map external responses into Domain entities.

### Engineering Review

External client implementations remain
independent of Application business logic.

The source systems remain authoritative
for document metadata.

### Outcome

Infrastructure HTTP clients were implemented.

Successful external retrieval was later
observed during runtime execution.

---

## Session 07 - SQLite and Entity Framework Core

### Objective

Implement persistent search history storage.

### AI Assistance

ChatGPT assisted with:

- SQLite database selection.
- EF Core configuration.
- Entity mapping.
- Repository implementation.
- Database constraints.
- Migration commands.
- Connection string configuration.
- Generated file exclusions.

### Implemented Components

- AppDbContext.
- SearchHistoryConfiguration.
- SearchHistoryRepository.
- InitialCreate migration.
- Database model snapshot.

### Technical Decisions

- Persist search history instead of external documents.
- Use application-generated GUID identifiers.
- Store normalized VIN values.
- Store UTC timestamps.
- Store search outcomes and source flags.
- Index VIN values.
- Apply database integrity constraints.
- Use a scoped DbContext.
- Exclude generated database files from Git.

### Database Constraints

- VIN length equals 17.
- Document count is non-negative.
- Search duration is non-negative.
- SearchStatus contains a supported value.
- Primary keys are unique.

### Engineering Review

SQLite provides persistent storage without
requiring a separate database server.

Search history is treated as supporting
operational information.

A failed history write does not invalidate
otherwise successful document retrieval.

### Outcome

SQLite persistence was implemented and later
verified through actual database integration tests.

---

## Session 08 - REST API Integration and Debugging

### Objective

Expose the public document search API and
integrate application components.

### AI Assistance

ChatGPT assisted with:

- Controller implementation.
- REST routing.
- HTTP response mapping.
- ProblemDetails responses.
- JSON enum serialization.
- OpenAPI configuration.
- Health endpoint configuration.
- Dependency injection troubleshooting.

### Endpoint

GET /api/vehicles/{vin}/documents

### HTTP Status Mapping

| Outcome | HTTP Status |
|---|---|
| Success | 200 |
| PartialSuccess | 200 |
| Successful empty result | 200 |
| Invalid VIN | 400 |
| Both external sources fail | 503 |
| Unexpected error | 500 |

### Observed Issue

During initial API execution, an
InvalidOperationException occurred while
activating VehicleDocumentsController.

The dependency injection container could not
resolve IDocumentAggregationService.

### Investigation

The investigation focused on:

- Program.cs.
- Application service registration.
- Required namespaces.
- Project references.
- Registration before application build.
- Application restart.

### Correction

The aggregation service registration was
included in the API composition root.

ValidateScopes and ValidateOnBuild were
introduced as preventive improvements.

### Verification

A subsequent successful search returned:

- SearchStatus.Success.
- Six documents.
- Successful Sales retrieval.
- Successful Service retrieval.

This demonstrated successful controller
activation and dependency resolution.

The exact original source-code cause was
not independently established.

### Outcome

The REST API became operational.

---

## Session 09 - HTTP Resilience and Reliability

### Objective

Improve reliability using bounded HTTP retries
and timeout strategies.

### AI Assistance

ChatGPT assisted with:

- Polly resilience configuration.
- Retryable failure identification.
- Per-attempt timeouts.
- Total pipeline timeouts.
- Exponential backoff.
- Jitter.
- Retry-After support.
- Cancellation handling.
- Timeout exception translation.

### Production Configuration

| Setting | Value |
|---|---|
| Per-attempt timeout | 3 seconds |
| Total pipeline timeout | 8 seconds |
| Maximum retries | 1 |
| Initial retry delay | 200 ms |
| Backoff | Exponential |
| Jitter | Enabled |
| Retry-After support | Enabled |

### Retryable Outcomes

- HttpRequestException.
- Eligible Polly attempt timeouts.
- HTTP 408.
- HTTP 429.
- HTTP 500.
- HTTP 502.
- HTTP 503.
- HTTP 504.

### Non-Retryable Outcomes

- Permanent HTTP client errors.
- Caller cancellation.
- Malformed external JSON.
- External response validation failures.

### Engineering Review

Read-only HTTP GET operations are appropriate
for bounded retries.

Retries may increase latency and dependency load.

The eight-second timeout applies to the HTTP
resilience pipeline.

It does not guarantee an eight-second
end-to-end controller response.

### Verification

An initial successful Polly HTTP attempt was
observed during runtime execution.

Dedicated HTTP resilience integration tests
later verified retry and timeout behaviour.

### Outcome

HTTP resilience policies were implemented.

---

## Session 10 - Observability and Monitoring

### Objective

Provide diagnostic visibility into application
behaviour and external integration reliability.

### AI Assistance

ChatGPT assisted with:

- Structured JSON logging.
- Request correlation.
- Metric instrument design.
- ActivitySource instrumentation.
- Health endpoint configuration.
- Local diagnostic commands.
- Port conflict troubleshooting.

### Implemented Components

- DocumentViewerMetrics.
- DocumentViewerTracing.
- Structured JSON logging.
- X-Trace-Id response header.
- Basic health endpoint.

### Metrics

- documentviewer.search.requests.
- documentviewer.search.results.
- documentviewer.documents.retrieved.
- documentviewer.external.failures.
- documentviewer.persistence.failures.
- documentviewer.search.duration.
- documentviewer.external.duration.

### Custom Activities

- DocumentSearch.
- FetchExternalDocuments.
- PersistSearchHistory.

### Technical Decisions

- Use built-in .NET instrumentation.
- Use UTC log timestamps.
- Use bounded telemetry dimensions.
- Avoid intentionally logging full VIN values.
- Record source-specific failures.
- Record persistence failures separately.
- Avoid requiring paid monitoring infrastructure.

### Observed Runtime Measurements

| Measurement | Observed Value |
|---|---:|
| Sales operation duration | 1133 ms |
| Service operation duration | 1295 ms |
| Overall search duration | 2732 ms |
| Retrieved documents | 6 |

These measurements represent one observed execution.

They are not formal performance benchmark results.

### Development Issues

A port conflict occurred when starting an
additional MockApis process on port 5101.

A separate diagnostic connection issue occurred
while attempting to monitor the main API.

Process and port inspection were used to
identify the appropriate running process.

The developer reported completing the
troubleshooting steps.

### Limitations

- Centralized telemetry export is not configured.
- Custom activities require an interested listener.
- Health monitoring is a basic availability check.
- Framework logging requires further privacy review.
- Full diagnostic collection was not independently inspected.

### Outcome

Application observability instrumentation
was established.

---

## Session 11 - Unit Testing Foundation and VIN Validation

### Objective

Establish the automated test project and
verify VIN validation.

### AI Assistance

ChatGPT assisted with:

- xUnit project configuration.
- Moq configuration.
- Coverlet configuration.
- Parameterized tests.
- Boundary value analysis.
- Negative test scenarios.
- Test naming conventions.

### Technical Decisions

- Create a separate unit test project.
- Target .NET 10.
- Reference Application and Domain.
- Use xUnit.
- Use Moq where dependency isolation is required.
- Use Coverlet for coverage collection.
- Follow Arrange, Act, Assert.
- Exclude generated test results from Git.

### Implementation Correction

The workflow initially advanced to VIN testing
before the unit test project had been created.

The project setup was revisited before proceeding.

This highlighted the importance of confirming
actual development progress.

### Test File

VinValidatorTests.cs

### Test Coverage

| Category | Cases |
|---|---:|
| Valid VIN formats | 7 |
| Invalid lengths | 4 |
| Prohibited characters | 6 |
| Invalid characters | 10 |
| Null and whitespace | 6 |
| VIN normalization | 5 |
| Empty input normalization | 4 |
| Malformed input preservation | 1 |
| Total | 43 |

### Verification

Developer-reported results:

- Passed: 43.
- Failed: 0.

### Engineering Review

Normalization and validation have separate
responsibilities.

Malformed internal characters must not be
silently removed.

The implementation verifies VIN format only.

### Outcome

VIN validation and normalization were verified.

---

## Session 12 - Document Aggregation Unit Testing

### Objective

Verify core aggregation logic independently
of HTTP and database infrastructure.

### AI Assistance

ChatGPT assisted with:

- Moq configuration.
- Synthetic document helpers.
- Success and failure scenarios.
- Sorting assertions.
- Duplicate identifier scenarios.
- Repository interaction verification.
- Unexpected exception propagation.

### Test File

DocumentAggregationServiceTests.cs

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Both APIs succeed |
| 2 | Sales API fails |
| 3 | Service API fails |
| 4 | Both APIs fail |
| 5 | Both APIs return empty collections |
| 6 | One API returns an empty collection |
| 7 | Newest-first sorting |
| 8 | Deterministic secondary sorting |
| 9 | Duplicate IDs across sources |
| 10 | Correct source assignment |
| 11 | Invalid VIN rejection |
| 12 | Null request rejection |
| 13 | VIN normalization |
| 14 | Successful search history |
| 15 | Partial search history |
| 16 | Failed search history |
| 17 | Persistence failure tolerance |
| 18 | External timeout handling |
| 19 | Invalid JSON handling |
| 20 | Unexpected exception propagation |

### Engineering Review

Mocked dependencies make business outcomes
deterministic.

Repository interaction verification does
not prove actual SQLite persistence.

Unexpected application exceptions must
propagate instead of being hidden.

### Verification

Developer-reported results:

- New tests passed: 20.
- Cumulative tests passed: 63.
- Failed: 0.

### Outcome

Core document aggregation logic was verified.

---

## Session 13 - Concurrency and Cancellation Unit Testing

### Objective

Verify asynchronous operation ordering,
cancellation and persistence coordination.

### AI Assistance

ChatGPT assisted with:

- TaskCompletionSource.
- Controlled asynchronous operations.
- CancellationTokenSource.
- Token propagation assertions.
- Bounded test safety timeouts.
- Task cleanup.
- Persistence ordering verification.

### Technical Decisions

- Avoid fixed elapsed-time performance assertions.
- Verify both external operations start concurrently.
- Use RunContinuationsAsynchronously.
- Use a five-second safety timeout.
- Release controlled tasks in finally blocks.
- Distinguish client and external cancellation.

### Test File

DocumentAggregationConcurrencyTests.cs

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Concurrent external operation initiation |
| 2 | Sales completes first |
| 3 | Service completes first |
| 4 | Pre-cancelled request |
| 5 | Cancellation during retrieval |
| 6 | Cancellation token reaches APIs |
| 7 | Cancellation token reaches repository |
| 8 | Independent external cancellation |
| 9 | Cancellation during persistence |
| 10 | Persistence after external completion |

### Engineering Review

Task.WhenAll alone does not prove the correct
concurrency behaviour.

Controlled pending operations verify that both
dependencies start before either completes.

The test fails if execution becomes sequential.

EF Core DbContext is not thread-safe.

Persistence is coordinated after both external
operations complete.

### Verification

Developer-reported results:

- New tests passed: 10.
- Cumulative tests passed: 73.
- Failed: 0.

### Outcome

Application-layer concurrency and cooperative
cancellation were verified.

---

## Session 14 - REST API Integration Testing

### Objective

Verify the actual ASP.NET Core request pipeline
and public HTTP contract.

### AI Assistance

ChatGPT assisted with:

- Integration test project configuration.
- WebApplicationFactory.
- ConfigureTestServices.
- Dependency replacement.
- HTTP response verification.
- JSON contract assertions.
- Error handling tests.
- Test host isolation.

### Implemented Components

- CustomWebApplicationFactory.
- VehicleDocumentsControllerTests.

### Technical Decisions

- Host the real ASP.NET Core application.
- Retain the actual controller.
- Retain actual aggregation logic.
- Mock external API clients.
- Mock the persistence repository.
- Verify actual HTTP status codes.
- Inspect public JSON responses.
- Use isolated test factories.
- Dispose test resources.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Successful search |
| 2 | Source identification |
| 3 | Document sorting |
| 4 | VIN normalization |
| 5 | Invalid VIN length |
| 6 | Prohibited VIN character |
| 7 | Unknown vehicle |
| 8 | Sales failure |
| 9 | Service failure |
| 10 | Total external failure |
| 11 | Simulated external timeout |
| 12 | Persistence failure tolerance |
| 13 | Unexpected exception |
| 14 | Health endpoint |
| 15 | OpenAPI specification |
| 16 | Correlation header |
| 17 | Unknown route |
| 18 | Search history interaction |

### Engineering Review

Integration tests verify actual routing,
dependency injection, controller activation,
middleware and serialization.

Controlled dependencies allow repeatable
success and failure scenarios.

Actual SQLite and HTTP resilience require
separate Infrastructure tests.

### Verification

Developer-reported results, confirmed through
the subsequent cumulative test execution:

- REST integration tests passed: 18.
- Cumulative tests: 91.

### Outcome

REST API and Application integration were verified.

---

## Session 15 - SQLite Persistence Integration Testing

### Objective

Verify actual database storage, migrations,
constraints and repository behaviour.

### AI Assistance

ChatGPT assisted with:

- Temporary SQLite databases.
- Migration execution.
- Repository testing.
- Database integrity assertions.
- Duplicate key testing.
- Cancellation verification.
- Resource cleanup.

### Implemented Components

- SqliteTestDatabase.
- SearchHistoryRepositoryTests.

### Technical Decisions

- Use actual SQLite.
- Use actual AppDbContext.
- Use the actual repository.
- Apply committed migrations.
- Create isolated temporary database files.
- Disable test database connection pooling.
- Use separate write and read contexts.
- Use AsNoTracking for read-only assertions.
- Verify database-specific constraint errors.
- Remove temporary test databases.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Database migrations |
| 2 | Successful search persistence |
| 3 | Partial search persistence |
| 4 | Failed search persistence |
| 5 | Multiple searches for the same VIN |
| 6 | Persistence across reopened connections |
| 7 | Invalid VIN length constraint |
| 8 | Negative document count |
| 9 | Negative duration |
| 10 | Unsupported SearchStatus |
| 11 | Duplicate primary key |
| 12 | Pre-cancelled persistence |

### Engineering Review

Actual SQLite tests verify relational behaviour
that mocked repositories cannot demonstrate.

Independent read contexts confirm that data
exists in persistent storage rather than only
in EF Core change tracking.

### Verification

Developer-reported results:

- New tests passed: 12.
- Cumulative tests passed: 103.
- Failed: 0.

### Outcome

SQLite persistence, migrations and database
integrity constraints were verified.

---

## Session 16 - HTTP Resilience and Polly Integration Testing

### Objective

Verify actual Infrastructure HTTP clients,
retry execution, timeout policies and
external response validation.

### AI Assistance

ChatGPT assisted with:

- Controlled HttpMessageHandler design.
- Production dependency registration testing.
- HTTP attempt counting.
- Transient failure simulation.
- Permanent failure simulation.
- Retry recovery.
- Retry exhaustion.
- Timeout enforcement.
- Cancellation testing.
- Response validation testing.

### Implemented Components

ControlledHttpMessageHandler:

Provides controlled HTTP responses, exceptions,
cancellable delays, attempt counting and URI recording.

ResilienceTestHost:

Registers the actual Infrastructure implementation
using isolated test configuration.

ExternalApiResilienceTests:

Verifies real external client and Polly behaviour.

### Technical Decisions

- Retain production Infrastructure registration.
- Retain actual SalesApiClient.
- Retain actual ServiceApiClient.
- Retain IHttpClientFactory.
- Retain actual resilience strategies.
- Replace only the primary HTTP transport.
- Count actual transport invocations.
- Use controlled synthetic responses.
- Use shorter timeout values in test configuration.
- Observe cancellation tokens in delayed operations.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Successful Sales request |
| 2 | Successful Service request |
| 3 | HTTP 503 followed by recovery |
| 4 | Service transient failure recovery |
| 5 | Retry exhaustion |
| 6 | HTTP 400 without retry |
| 7 | HTTP 401 without retry |
| 8 | HTTP 404 without retry |
| 9 | HTTP 429 with Retry-After |
| 10 | Network exception followed by recovery |
| 11 | Retry disabled |
| 12 | Per-attempt timeout followed by recovery |
| 13 | Both attempts time out |
| 14 | Total timeout during retry delay |
| 15 | Pre-cancelled HTTP request |
| 16 | Cancellation during HTTP operation |
| 17 | Malformed JSON |
| 18 | External VIN mismatch |
| 19 | Successful empty response |
| 20 | Correct endpoint and source mapping |

### Engineering Review

Mocking an Application-layer HTTP dependency
does not prove actual retry execution.

The resilience tests retain production HTTP
handlers while controlling the network transport.

Attempt counters verify that one application
operation produces additional HTTP attempts
only when the resilience strategy permits them.

Timeout tests use pending operations that
observe cancellation tokens.

Actual Polly policies cancel these operations.

The tests distinguish client-generated timeout
exceptions from test safety timeouts by
checking the original operation state.

### Retry-After Verification

The HTTP 429 recovery scenario includes
a Retry-After response header.

The total timeout scenario uses a Retry-After
delay exceeding the pipeline budget.

The exact delay duration is not independently
measured by the recovery test.

### Verification

Developer-reported results:

- New HTTP resilience tests passed: 20.
- Cumulative automated tests passed: 123.
- Failed: 0.

### Limitations

Controlled HTTP transport does not independently
verify:

- DNS resolution.
- TCP connection establishment.
- TLS negotiation.
- Real external server availability.
- Actual network packet loss.
- Production workload performance.
- Complete response-body timeout coverage.
- Strict end-to-end controller deadlines.

### Outcome

Actual HTTP client behaviour, retry recovery,
retry exhaustion, configured timeout strategies
and cancellation were verified by the
reported passing integration test suite.

---

## Session 17 - Combined Code Coverage and Gap Analysis

### Objective

Measure production code coverage across the
complete automated test suite and identify
meaningful verification gaps.

### Previous Verification

All 123 automated tests were reported passed.

| Test Suite | Passed |
|---|---:|
| VIN validation | 43 |
| Document aggregation | 20 |
| Concurrency and cancellation | 10 |
| REST API integration | 18 |
| SQLite persistence | 12 |
| HTTP resilience | 20 |
| Total | 123 |

### AI Assistance

ChatGPT assisted with:

- Coverlet configuration.
- ReportGenerator installation guidance.
- Fresh coverage execution.
- XML coverage report merging.
- HTML report generation.
- Assembly filtering.
- Coverage summary extraction.
- Coverage gap identification.
- Internal engineering coverage targets.

### Technical Decisions

- Use Coverlet for coverage collection.
- Use ReportGenerator for combined reporting.
- Use a fresh coverage run.
- Keep unit and integration results separately.
- Exclude test assemblies.
- Exclude generated code by attribute.
- Evaluate line and branch coverage.
- Generate human-readable and machine-readable reports.
- Prioritize meaningful business logic coverage.
- Avoid tests written only to increase percentages.

### Coverage Configuration

File:

coverlet.runsettings

Expected report formats:

- HTML.
- TextSummary.
- MarkdownSummary.
- Cobertura.
- Coverage badges.

### Internal Engineering Targets

| Metric | Target |
|---|---:|
| Combined production line coverage | 85% |
| Combined branch coverage | 80% |
| Application line coverage | 90% |
| Core aggregation line coverage | 95% |

These values are internal engineering goals.

They are not official Keyloop assessment
coverage requirements.

### Preliminary Coverage Review

Potential areas for additional verification:

- Null external JSON responses.
- Missing external document identifiers.
- Missing external document names.
- Null documents inside external collections.
- Service API response validation.
- Invalid external configuration.
- Application metric measurements.
- Custom tracing activity attributes.
- Mock API simulation endpoints.

These are potential gaps based on the test
design, not confirmed uncovered code.

### Coverage Measurements

| Metric | Actual Result |
|---|---|
| Overall line coverage | Pending report review |
| Overall branch coverage | Pending report review |
| API coverage | Pending report review |
| Application coverage | Pending report review |
| Domain coverage | Pending report review |
| Infrastructure coverage | Pending report review |
| MockApis coverage | Not yet established |

### Engineering Review

Passing tests does not prove every production
code path has been exercised.

Line coverage measures executed code lines.

Branch coverage measures exercised decision
outcomes.

Coverage reports should be evaluated together
with meaningful assertions and requirements.

An assembly that is not loaded by the tests
may be absent from the coverage report.

An absent assembly must not be interpreted
as fully covered.

### Verification

- Previously reported passing tests: 123.
- Previously reported failed tests: 0.
- Coverage reporting procedure: Prepared.
- Fresh coverage execution: Pending confirmation.
- Combined HTML report: Pending confirmation.
- Actual coverage measurements: Pending.
- Coverage gap analysis: Pending report review.

### Outcome

A reproducible combined coverage reporting
procedure was prepared.

Final coverage results will be recorded after
inspection of the locally generated report.

---

## 6. Consolidated Engineering Decisions

| Area | Decision | Rationale |
|---|---|---|
| Architecture | Lightweight Clean Architecture | Maintainability and testability |
| Backend | ASP.NET Core | Structured REST implementation |
| Runtime | .NET 10 | Modern .NET platform |
| HTTP clients | Typed clients | Source-specific integration |
| Concurrency | Task.WhenAll | Overlapping external I/O |
| Persistence | SQLite | Local persistent storage |
| ORM | EF Core | Mapping and migrations |
| Document storage | Live retrieval | Avoid stale document duplication |
| Partial failure | Preserve successful documents | Maintain useful availability |
| Total failure | HTTP 503 | Explicit unavailability |
| Retry | Maximum one retry | Bound retry amplification |
| Timeout | Attempt and total pipeline budgets | Limit external waiting |
| Logging | Structured JSON | Diagnostic visibility |
| Metrics | System.Diagnostics.Metrics | Built-in instrumentation |
| Tracing | ActivitySource | Tracing readiness |
| Unit testing | xUnit and Moq | Isolated verification |
| REST integration | WebApplicationFactory | HTTP contract verification |
| Database integration | File-backed SQLite | Real relational verification |
| HTTP integration | Controlled transport | Actual resilience verification |
| Coverage | Coverlet and ReportGenerator | Combined coverage analysis |

---

## 7. AI-Assisted Corrections and Engineering Lessons

### 7.1 Dependency Injection

Initial controller activation failed due to
an unresolved aggregation service dependency.

Service registration was reviewed and
startup validation was introduced.

### 7.2 Milestone Verification

The unit test project setup was initially
assumed complete before the project existed.

The workflow returned to project creation
before continuing.

Actual implementation progress must be
confirmed instead of assumed.

### 7.3 Timeout Scope

The timeout terminology was refined.

The total HTTP resilience timeout does not
guarantee a strict end-to-end application
response deadline.

### 7.4 Mocking Limitations

Mocked repositories do not prove persistence.

Mocked HTTP dependency failures do not
prove actual Polly policy execution.

Separate Infrastructure tests address
these limitations.

### 7.5 Concurrency Verification

Elapsed-time assertions may be unreliable.

TaskCompletionSource verifies operation
ordering without depending on normal
machine performance.

### 7.6 Sensitive Data

VINs and document metadata require careful
handling in logs and diagnostic information.

Custom application telemetry avoids full
VIN values where intentionally controlled.

Further framework-level privacy review
is required before production deployment.

### 7.7 Documentation Accuracy

Documentation distinguishes:

- Implemented functionality.
- Observed runtime behaviour.
- Developer-reported test results.
- Expected results.
- Pending verification.
- Future improvements.

AI-generated expected results are not
presented as measured evidence.

---

## 8. Final Automated Testing Summary

| Test Suite | Passed | Failed |
|---|---:|---:|
| VIN validation | 43 | 0 |
| Document aggregation | 20 | 0 |
| Concurrency and cancellation | 10 | 0 |
| REST API integration | 18 | 0 |
| SQLite persistence | 12 | 0 |
| HTTP resilience | 20 | 0 |
| Total | 123 | 0 |

Unit tests:

73 passed.

Integration tests:

50 passed.

The developer reported successful execution
of all 123 automated tests.

The raw test result artifacts have not been
independently inspected in this journal.

---

## 9. Responsible AI Usage

The assessment uses synthetic vehicle data.

Production credentials, access tokens and
confidential customer information are not
required for this implementation.

AI-generated code should be evaluated for:

- Incorrect assumptions.
- Security vulnerabilities.
- Sensitive data exposure.
- Incorrect exception handling.
- Unnecessary dependencies.
- Incorrect concurrency behaviour.
- Invalid API contracts.
- Incomplete assertions.
- Unsupported implementation claims.

The developer remains responsible for
review and verification.

---

## 10. Remaining Final Verification

Before assessment submission:

- Confirm fresh coverage execution.
- Inspect combined HTML coverage results.
- Evaluate uncovered business logic.
- Complete source code review.
- Complete security and configuration review.
- Perform final running-process smoke tests.
- Verify final application database persistence.
- Confirm normal simulation settings.
- Complete README.md.
- Include the AI Collaboration Narrative in README.
- Confirm clean Git repository status.
- Complete the assessment video.

---

## 11. Conclusion

Generative AI contributed to requirement
analysis, architecture, implementation,
debugging, testing and documentation.

The project was developed incrementally
through independently verifiable stages.

Runtime issues and automated tests were
used to refine AI-generated proposals.

The reported 123 passing automated tests
provide evidence of verification across
business logic, concurrency, REST contracts,
SQLite persistence and HTTP resilience.

Coverage measurements and final submission
checks remain subject to actual review.

The collaboration demonstrates AI-assisted
engineering supported by developer ownership,
technical understanding and verification.
