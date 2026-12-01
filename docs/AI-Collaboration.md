# AI Collaboration Journal

## Keyloop Technical Assessment

| Property | Description |
|---|---|
| Project | Keyloop Unified Document Viewer |
| Scenario | Scenario D |
| Business Domain | Operate |
| Implementation | Backend Service |
| Framework | ASP.NET Core Web API |
| Runtime | .NET 10 |
| Primary AI Tool | ChatGPT |
| Development Environment | Visual Studio Code |
| Version Control | Git and GitHub |
| Current Stage | HTTP Resilience Integration Testing |

---

## 1. Introduction

Generative AI was used as an essential engineering
collaborator throughout the development of the
Keyloop Unified Document Viewer.

The objective was not simply to generate application
code, but to use AI strategically to explore technical
options, evaluate architectural decisions, identify
potential risks, implement functionality and verify
application behaviour.

The developer remains responsible for understanding,
reviewing, validating and maintaining the final solution.

AI-generated suggestions are treated as engineering
proposals rather than automatically accepted solutions.

---

## 2. Project Objective

Build a backend service that provides a unified view
of vehicle-related documents retrieved from two
independent mocked dealership systems.

The solution demonstrates:

- REST API development.
- Concurrent external API communication.
- Lightweight Clean Architecture.
- Dependency injection.
- Persistent database integration.
- Partial failure handling.
- HTTP resilience.
- Cancellation propagation.
- Structured logging.
- Application metrics.
- Tracing instrumentation.
- Automated unit testing.
- Automated integration testing.
- Responsible AI-assisted development.

---

## 3. AI Collaboration Strategy

### 3.1 Incremental Development

The implementation was divided into independently
manageable development stages.

Each stage focused on a specific responsibility:

1. Requirement analysis.
2. System design.
3. Domain modelling.
4. Application contracts.
5. Business logic.
6. External integrations.
7. Persistence.
8. REST API implementation.
9. Resilience.
10. Observability.
11. Automated testing.
12. Final engineering review.

This approach reduced the complexity of reviewing
large AI-generated implementations.

### 3.2 Prompting Approach

AI prompts included relevant technical constraints
and existing implementation details.

Typical instructions included:

- Use ASP.NET Core and C#.
- Target .NET 10.
- Follow lightweight Clean Architecture.
- Keep external dependencies replaceable.
- Support CancellationToken propagation.
- Avoid unnecessary production infrastructure.
- Explain important architectural decisions.
- Provide complete implementations for each stage.
- Preserve previously implemented functionality.
- Identify edge cases and failure scenarios.
- Provide automated verification strategies.

### 3.3 Verification Approach

AI-generated output was evaluated using:

- Requirement comparison.
- Architecture review.
- Code inspection.
- Local compilation.
- Runtime execution.
- Debugging.
- Automated unit tests.
- Automated integration tests.
- Database verification.
- Controlled HTTP failure simulation.
- Code coverage analysis.

Expected results suggested by AI are not treated
as actual execution evidence.

### 3.4 Developer Ownership

The developer is responsible for:

- Selecting the assessment scenario.
- Understanding the implementation.
- Applying and reviewing changes.
- Executing build and test commands.
- Investigating runtime failures.
- Validating architectural decisions.
- Maintaining documentation.
- Recording actual verification results.
- Explaining the solution independently.

---

## 4. AI Tools

### ChatGPT

Used for:

- Requirement analysis.
- Architecture exploration.
- Technology comparison.
- Code implementation guidance.
- Debugging assistance.
- Refactoring suggestions.
- Test scenario identification.
- Automated test implementation.
- Documentation preparation.
- Interview preparation.

### GitHub Copilot

Identified as an optional development assistant.

No specific contribution is attributed to GitHub
Copilot unless its use is separately recorded.

---

## 5. Development Collaboration Sessions

---

## Session 01 - Requirement Analysis and Project Setup

### Objective

Understand the Keyloop technical assessment,
select an appropriate scenario and establish
the initial solution structure.

### AI Assistance

ChatGPT assisted with:

- Comparing the available assessment scenarios.
- Identifying backend development opportunities.
- Understanding functional requirements.
- Selecting an implementation approach.
- Creating the initial .NET solution.
- Establishing project references.
- Preparing Git version control.

### Technical Decisions

- Select Scenario D - Unified Document Viewer.
- Implement the backend service.
- Use C# and ASP.NET Core Web API.
- Target .NET 10.
- Use controller-based REST endpoints.
- Follow lightweight Clean Architecture.
- Use Git and GitHub for source control.

### Engineering Review

Scenario D provides an opportunity to demonstrate
external system integration, concurrency, resilience,
database persistence and maintainable backend design.

The backend was selected instead of a full frontend
to focus on these engineering responsibilities.

### Verification

- Local .NET SDK availability confirmed.
- Git availability confirmed.
- Initial solution structure established.
- Source projects created.
- Project dependencies configured.

### Outcome

The development foundation was established.

---

## Session 02 - System Design and Architecture

### Objective

Define a maintainable architecture, business rules,
data flow, technology choices and reliability strategy.

### AI Assistance

ChatGPT assisted with:

- Functional requirements.
- Non-functional requirements.
- Architecture diagrams.
- Sequence diagrams.
- REST API contract design.
- Database modelling.
- Technology comparison.
- Reliability considerations.
- Observability planning.

### Technical Decisions

- Use lightweight Clean Architecture.
- Separate API, Application, Domain and Infrastructure.
- Host mock dealership systems separately from the API.
- Execute external requests concurrently.
- Use SQLite for search history persistence.
- Retrieve external documents on demand.
- Preserve available documents during partial failures.
- Avoid unnecessary distributed infrastructure.

### Alternatives Considered

| Selected | Alternative |
|---|---|
| Clean Architecture | Single-project application |
| REST API | GraphQL |
| SQLite | Server-based relational database |
| Concurrent retrieval | Sequential retrieval |
| Live external retrieval | Local document duplication |
| Local deployment | Cloud deployment |

### Engineering Review

Additional projects and interfaces introduce
structural complexity.

However, the separation is justified by the need
to independently test and replace external
integrations and persistence implementations.

### Outcome

The system architecture and initial design
documentation were established.

---

## Session 03 - Domain and Application Contracts

### Objective

Define business entities, enums, application
interfaces and request-response models.

### AI Assistance

ChatGPT suggested:

- Domain entity definitions.
- Strongly typed enumerations.
- Asynchronous application interfaces.
- CancellationToken support.
- Data transfer objects.
- Read-only document collections.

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

- Keep Domain independent of infrastructure frameworks.
- Define external dependency interfaces in Application.
- Use strongly typed business outcomes.
- Propagate cancellation through asynchronous contracts.
- Expose read-only collections.
- Separate public response models from domain entities.

### Engineering Review

The Application layer should not directly depend
on HTTP transport or Entity Framework Core.

Interfaces allow concrete implementations to be
substituted during automated testing.

### Outcome

The core business models and application contracts
were established.

---

## Session 04 - VIN Validation and Document Aggregation

### Objective

Implement input validation, normalization,
concurrent retrieval and document aggregation.

### AI Assistance

ChatGPT assisted with:

- VIN format validation.
- Regular expression design.
- Input normalization.
- Asynchronous service implementation.
- Task.WhenAll coordination.
- LINQ aggregation.
- Document sorting.
- Partial failure handling.
- Search history construction.

### Technical Decisions

- Require exactly 17 permitted VIN characters.
- Exclude I, O and Q.
- Normalize input to uppercase.
- Remove surrounding whitespace.
- Preserve malformed internal characters.
- Start both external operations before awaiting.
- Handle expected source failures independently.
- Preserve available documents.
- Sort documents by creation timestamp.
- Apply deterministic secondary sorting.
- Retain source-specific document identifiers.

### Search Outcomes

| Source Failures | Search Status |
|---:|---|
| 0 | Success |
| 1 | PartialSuccess |
| 2 | Failed |

### Engineering Review

A successful empty response must not be
classified as an external failure.

Client cancellation must not be treated as
ordinary external unavailability.

Unexpected application exceptions must not be
silently converted into partial business results.

### Outcome

The core document aggregation business logic
was implemented.

Subsequent unit testing verified the main
validation and aggregation scenarios.

---

## Session 05 - Mock External Dealership Systems

### Objective

Implement controlled external Sales and Service APIs
for local development and failure simulation.

### AI Assistance

ChatGPT assisted with:

- Mock API structure.
- Synthetic document datasets.
- External API contracts.
- REST controller design.
- Asynchronous response delays.
- Failure simulation.
- Timeout simulation.

### Technical Decisions

- Create a separate MockApis project.
- Host two logical dealership systems in one process.
- Use synthetic vehicle and document data.
- Return external document metadata.
- Support independent simulation modes.
- Accept CancellationToken in mock endpoints.

### Simulation Modes

| Mode | Behaviour |
|---|---|
| success | Return matching documents |
| empty | Return an empty collection |
| failure | Return HTTP 503 |
| timeout | Delay the response |
| unsupported mode | Return HTTP 400 |

### Synthetic Dataset

VIN:

1HGCM82633A004352

Sales documents:

- Purchase Invoice.
- Sales Agreement.
- Delivery Receipt.

Service documents:

- Service History.
- Repair Invoice.
- Maintenance Report.

### Engineering Review

Mock systems simplify reproducible assessment
execution and do not require access to real
dealership data.

Both logical systems share a mock process.

Independent process-level failure isolation
is not simulated.

### Outcome

Mock dealership APIs were implemented for local
integration and failure scenario testing.

---

## Session 06 - Infrastructure HTTP Clients

### Objective

Implement external HTTP communication and
response mapping.

### AI Assistance

ChatGPT assisted with:

- Typed HTTP client design.
- IHttpClientFactory integration.
- Options Pattern configuration.
- External response DTOs.
- JSON deserialization.
- Response validation.
- Dependency registration.

### Implemented Components

- SalesApiClient.
- ServiceApiClient.
- ExternalApiSettings.
- ExternalApiOptions.
- ExternalDocumentResponse.
- Infrastructure dependency registration.

### Technical Decisions

- Use separate typed HTTP clients.
- Externalize endpoint configuration.
- Propagate CancellationToken.
- Validate HTTP response status.
- Validate external document fields.
- Reject malformed JSON.
- Reject documents containing an incorrect VIN.
- Map external responses into Domain entities.

### Engineering Review

The Application layer depends on external client
interfaces rather than concrete HTTP implementations.

This allows source-specific behaviour to evolve
without changing core business logic.

The external source remains responsible for
document data.

### Outcome

Infrastructure HTTP clients were established.

Successful external retrieval was subsequently
observed during runtime execution.

---

## Session 07 - SQLite and Entity Framework Core

### Objective

Implement persistent search history storage.

### AI Assistance

ChatGPT assisted with:

- SQLite selection.
- EF Core configuration.
- Database entity mapping.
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

- Persist search history rather than external documents.
- Use an application-generated GUID primary key.
- Store normalized VIN values.
- Store search timestamps in UTC.
- Store document counts and source outcome flags.
- Add an index on VIN.
- Enforce database integrity constraints.
- Use a scoped DbContext.
- Exclude generated database files from Git.

### Database Constraints

- VIN length equals 17.
- Document count is non-negative.
- Duration is non-negative.
- SearchStatus belongs to supported values.
- Search identifiers are unique.

### Engineering Review

SQLite satisfies the persistent database requirement
without requiring separate database infrastructure.

The external dealership systems remain the source
of truth for vehicle documents.

Search history is supporting operational data.

If history persistence fails, successfully
retrieved documents remain available.

### Outcome

SQLite persistence and EF Core migrations
were established.

Actual database behaviour was subsequently
verified through integration tests.

---

## Session 08 - REST API Integration and Debugging

### Objective

Expose the document search endpoint and integrate
API, Application and Infrastructure components.

### AI Assistance

ChatGPT assisted with:

- Controller implementation.
- REST endpoint routing.
- HTTP status mapping.
- ProblemDetails responses.
- JSON enum serialization.
- OpenAPI configuration.
- Health endpoint configuration.
- Dependency injection troubleshooting.

### Implemented Endpoint

GET /api/vehicles/{vin}/documents

### HTTP Status Mapping

| Outcome | HTTP Status |
|---|---|
| Success | 200 |
| PartialSuccess | 200 |
| Successful empty result | 200 |
| Invalid VIN | 400 |
| Both sources fail | 503 |
| Unexpected exception | 500 |

### Observed Development Issue

An InvalidOperationException occurred while
activating VehicleDocumentsController.

The running dependency injection container
could not resolve IDocumentAggregationService.

### AI-Assisted Investigation

The investigation focused on:

- Program.cs.
- Aggregation service registration.
- Application project references.
- Required namespace imports.
- Service registration before application build.
- Application restart.

### Correction

The aggregation service was registered using
the scoped application interface.

Startup dependency validation was introduced
using ValidateScopes and ValidateOnBuild.

### Verification

A subsequent successful search returned:

- SearchStatus.Success.
- Six documents.
- Successful Sales retrieval.
- Successful Service retrieval.

The successful request demonstrates that the
controller and aggregation dependency could
be resolved in the subsequent execution.

The exact original source-code cause was not
independently established.

### Outcome

The REST API integration became operational.

---

## Session 09 - HTTP Resilience and Reliability

### Objective

Improve external HTTP integration reliability
through bounded retries and timeout strategies.

### AI Assistance

ChatGPT assisted with:

- Polly resilience strategy design.
- Retryable HTTP status identification.
- Per-attempt timeout configuration.
- Total pipeline timeout configuration.
- Exponential backoff.
- Jitter.
- Retry-After support.
- Cancellation handling.
- Timeout exception translation.

### Technical Decisions

Production configuration:

| Setting | Value |
|---|---|
| Per-attempt timeout | 3 seconds |
| Total pipeline timeout | 8 seconds |
| Maximum retries | 1 |
| Initial retry delay | 200 milliseconds |
| Backoff | Exponential |
| Jitter | Enabled |
| Retry-After support | Enabled |

### Retryable Outcomes

- HttpRequestException.
- Eligible Polly attempt timeout.
- HTTP 408.
- HTTP 429.
- HTTP 500.
- HTTP 502.
- HTTP 503.
- HTTP 504.

### Non-Retryable Outcomes

- Permanent HTTP client errors.
- Caller-requested cancellation.
- Invalid external JSON.
- Invalid external document metadata.

### Engineering Review

External document retrieval uses read-only
HTTP GET operations.

Bounded retries are appropriate for eligible
transient failures.

Retries can increase latency and dependency
load, so the maximum retry count is limited.

The eight-second timeout applies to the
HTTP resilience pipeline.

It is not a strict end-to-end API response
deadline.

### Observed Verification

A successful runtime execution included a
Polly initial attempt returning HTTP 200.

This demonstrated normal HTTP pipeline execution.

It did not independently demonstrate retry
recovery or timeout enforcement.

### Outcome

HTTP resilience policies were implemented.

Dedicated Infrastructure integration tests
were prepared later to verify their behaviour.

---

## Session 10 - Observability and Monitoring

### Objective

Improve application visibility and troubleshooting.

### AI Assistance

ChatGPT assisted with:

- Structured JSON logging.
- Logging scopes.
- Request correlation.
- Application metrics.
- Histogram design.
- Custom ActivitySource instrumentation.
- Health endpoint design.
- Local diagnostic commands.
- Port conflict troubleshooting.

### Implemented Components

- DocumentViewerMetrics.
- DocumentViewerTracing.
- JSON console logging.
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

- Use built-in .NET observability capabilities.
- Use UTC timestamps.
- Avoid intentionally logging complete VIN values
  in custom application logs.
- Use bounded metric dimensions.
- Record external and overall operation durations.
- Record persistence failures independently.
- Avoid requiring paid cloud monitoring infrastructure.

### Observed Runtime Measurements

| Measurement | Observed Value |
|---|---:|
| Sales duration | 1133 ms |
| Service duration | 1295 ms |
| Overall search duration | 2732 ms |
| Retrieved documents | 6 |

These values represent one observed execution.

They are not formal performance benchmark results.

### Development Issues

A port conflict occurred when another MockApis
process attempted to use port 5101.

A diagnostic connection issue also occurred
while attempting to monitor the main API.

Process and port inspection were used to
identify the appropriate application process.

The developer reported completing the
troubleshooting steps.

### Limitations

- Full trace export is not configured.
- Custom activities require a listener.
- The health endpoint is a basic availability check.
- Framework logging requires additional privacy review.
- Diagnostic collection results were not independently
  inspected.

### Outcome

Application observability instrumentation
was established.

---

## Session 11 - Unit Testing Foundation and VIN Validation

### Objective

Establish automated testing and verify VIN
validation and normalization.

### AI Assistance

ChatGPT assisted with:

- xUnit project configuration.
- Moq dependency configuration.
- Coverlet configuration.
- Unit test structure.
- Parameterized testing.
- Boundary value analysis.
- Negative test scenarios.
- Test naming conventions.

### Technical Decisions

- Create a separate unit test project.
- Target .NET 10.
- Reference Application and Domain.
- Use xUnit for automated tests.
- Use Moq for dependency isolation.
- Use Coverlet for coverage measurement.
- Apply Arrange, Act, Assert.
- Exclude generated test results from Git.

### Implementation Correction

The unit test project had initially not been
created when the workflow advanced to VIN testing.

The project setup was revisited before continuing.

This prevented an incomplete development milestone
from being incorrectly treated as implemented.

### Test File

VinValidatorTests.cs

### Test Coverage

| Category | Cases |
|---|---:|
| Valid VIN formats | 7 |
| Invalid VIN lengths | 4 |
| Prohibited characters | 6 |
| Invalid characters | 10 |
| Null and whitespace | 6 |
| VIN normalization | 5 |
| Empty input normalization | 4 |
| Malformed input preservation | 1 |
| Total | 43 |

### Verification

Developer-reported execution result:

- Passed: 43.
- Failed: 0.

### Engineering Review

Normalization and validation are separate
responsibilities.

Malformed identifiers must not be silently
repaired into different vehicle identifiers.

The validator checks format only.

Actual vehicle existence and checksum validation
are outside the selected assessment scope.

### Outcome

The VIN validation suite was successfully
verified through 43 reported passing tests.

---

## Session 12 - Document Aggregation Unit Testing

### Objective

Verify the core document aggregation business
logic independently of real infrastructure.

### AI Assistance

ChatGPT assisted with:

- Mock dependency configuration.
- Synthetic document creation.
- Success and failure test scenarios.
- Repository interaction verification.
- Sorting tests.
- Duplicate identifier tests.
- Exception propagation tests.

### Test File

DocumentAggregationServiceTests.cs

### Test Dependencies

- ISalesApiClient mock.
- IServiceApiClient mock.
- ISearchHistoryRepository mock.
- NullLogger.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Both external APIs succeed |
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

Mocks allow deterministic dependency behaviour.

Repository verification confirms that the
Application layer requests persistence.

It does not independently prove that the
database stores the record.

Unexpected programming errors must propagate
rather than be hidden as partial business results.

### Verification

Developer-reported execution result:

- New passing tests: 20.
- Cumulative passing tests: 63.
- Failed tests: 0.

### Outcome

Core aggregation logic and expected failure
handling were verified.

---

## Session 13 - Concurrency and Cancellation Unit Testing

### Objective

Verify concurrent execution, cancellation
propagation and persistence ordering.

### AI Assistance

ChatGPT assisted with:

- TaskCompletionSource implementation.
- Controlled asynchronous test design.
- CancellationTokenSource usage.
- Cancellation propagation verification.
- Test safety timeouts.
- Persistence ordering verification.
- Controlled task cleanup.

### Test File

DocumentAggregationConcurrencyTests.cs

### Technical Decisions

- Avoid fixed elapsed-time concurrency assertions.
- Use TaskCompletionSource to control operations.
- Use RunContinuationsAsynchronously.
- Verify both operations start before either completes.
- Use a five-second test safety timeout.
- Verify original token propagation.
- Release pending operations in finally blocks.
- Distinguish client cancellation from independent
  external cancellation.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Both external operations start concurrently |
| 2 | Sales completes before Service |
| 3 | Service completes before Sales |
| 4 | Cancellation before execution |
| 5 | Cancellation during retrieval |
| 6 | Cancellation token reaches both APIs |
| 7 | Cancellation token reaches repository |
| 8 | Independent external cancellation |
| 9 | Cancellation during persistence |
| 10 | Persistence after external completion |

### Engineering Review

Task.WhenAll alone does not prove correct
concurrent execution ordering.

The tests hold external responses in a pending
state and verify both operations have started.

This detects a sequential implementation without
depending on normal machine execution speed.

EF Core DbContext is not thread-safe.

Persistence occurs only after both external
operations have completed.

### Verification

Developer-reported execution result:

- New passing tests: 10.
- Cumulative passing tests: 73.
- Failed tests: 0.

### Outcome

Concurrent execution, cooperative cancellation
and persistence coordination were verified
at the Application layer.

---

## Session 14 - REST API Integration Testing

### Objective

Verify the actual ASP.NET Core request pipeline
and public REST API contract.

### AI Assistance

ChatGPT assisted with:

- Integration test project creation.
- WebApplicationFactory configuration.
- Test dependency replacement.
- HTTP response verification.
- JSON contract verification.
- ProblemDetails assertions.
- OpenAPI verification.
- Trace header verification.
- Test isolation and resource cleanup.

### Implemented Components

- CustomWebApplicationFactory.
- VehicleDocumentsControllerTests.

### Technical Decisions

- Create a dedicated integration test project.
- Use Microsoft.AspNetCore.Mvc.Testing.
- Host the actual API in process.
- Retain the actual controller.
- Retain the actual aggregation service.
- Replace external API clients with mocks.
- Replace the repository with a mock.
- Verify actual HTTP response status codes.
- Inspect the public JSON response.
- Create isolated factory instances.
- Dispose HTTP clients and test hosts.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Successful document search |
| 2 | Document source identification |
| 3 | Newest-first sorting |
| 4 | Lowercase VIN normalization |
| 5 | Invalid VIN length |
| 6 | Prohibited VIN character |
| 7 | Unknown vehicle |
| 8 | Sales API failure |
| 9 | Service API failure |
| 10 | Both external APIs fail |
| 11 | Simulated external timeout |
| 12 | Persistence failure tolerance |
| 13 | Unexpected application exception |
| 14 | Health endpoint |
| 15 | OpenAPI specification |
| 16 | Request correlation header |
| 17 | Unknown route |
| 18 | Search history interaction |

### Engineering Review

Unit tests verify isolated components.

REST integration tests verify routing,
controller activation, dependency injection,
middleware, business logic and JSON
serialization working together.

External API and persistence mocks provide
controlled test scenarios.

Actual HTTP resilience and SQLite storage
require separate verification.

### Verification

The subsequent developer-reported result of
103 passing automated tests includes this suite.

Reported REST API integration tests: 18 passed.

### Outcome

API and Application layer integration
was verified through the public HTTP contract.

---

## Session 15 - SQLite Persistence Integration Testing

### Objective

Verify actual SQLite storage, EF Core migrations,
database constraints and repository behaviour.

### AI Assistance

ChatGPT assisted with:

- Temporary database isolation.
- Database helper implementation.
- Migration verification.
- Repository integration tests.
- Constraint verification.
- Duplicate key testing.
- Persistence cancellation testing.
- Resource cleanup.

### Implemented Components

- SqliteTestDatabase.
- SearchHistoryRepositoryTests.

### Technical Decisions

- Use the actual SQLite database provider.
- Use the actual AppDbContext.
- Use the actual repository.
- Apply existing EF Core migrations.
- Create a unique temporary database per test.
- Disable connection pooling for test databases.
- Use separate write and read DbContext instances.
- Use AsNoTracking for read-only verification.
- Verify database-specific constraint exceptions.
- Remove temporary databases after testing.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Database migration execution |
| 2 | Successful search persistence |
| 3 | Partial search persistence |
| 4 | Failed search persistence |
| 5 | Multiple searches for the same VIN |
| 6 | Persistence across reopened connections |
| 7 | Invalid VIN length constraint |
| 8 | Negative document count constraint |
| 9 | Negative duration constraint |
| 10 | Unsupported SearchStatus constraint |
| 11 | Duplicate primary key |
| 12 | Pre-cancelled persistence |

### Engineering Review

Mock repositories cannot independently prove
real database persistence.

Using separate DbContext instances verifies
data is read from persistent storage rather
than an existing change tracker.

Using actual migrations verifies that the
committed database schema can be created.

Database constraints complement Application
layer validation.

### Verification

Developer-reported execution result:

- New SQLite tests: 12 passed.
- Cumulative automated tests: 103 passed.
- Failed tests: 0.

### Limitations

The tests do not verify:

- Production database scalability.
- Distributed database availability.
- High-concurrency write workloads.
- Backup and recovery.
- Cancellation of an already committed transaction.

### Outcome

Actual SQLite persistence, migration execution
and database integrity were verified.

---

## Session 16 - HTTP Resilience and Polly Integration Testing

### Objective

Verify actual Infrastructure HTTP client behaviour,
retry execution, timeout policies, cancellation
and external response validation.

### AI Assistance

ChatGPT assisted with:

- Controlled HTTP transport design.
- HttpMessageHandler implementation.
- HTTP attempt counting.
- Isolated dependency injection configuration.
- Production resilience pipeline testing.
- Retry recovery tests.
- Retry exhaustion tests.
- Permanent failure tests.
- Timeout verification.
- Cancellation verification.
- External JSON validation.

### Implemented Test Components

ControlledHttpMessageHandler:

Provides controlled HTTP responses, exceptions,
cancellable delays, attempt counting and URI recording.

ResilienceTestHost:

Registers the production Infrastructure
implementation with isolated test configuration.

ExternalApiResilienceTests:

Contains integration tests for actual HTTP
client behaviour and resilience policy execution.

### Technical Decisions

- Retain the real SalesApiClient.
- Retain the real ServiceApiClient.
- Retain production Infrastructure registration.
- Retain IHttpClientFactory.
- Retain actual Polly resilience strategies.
- Replace only the primary HTTP transport.
- Use controlled synthetic HTTP responses.
- Count actual transport invocations.
- Use shorter timeout values during testing.
- Observe CancellationToken in pending operations.
- Avoid actual external network dependencies.
- Preserve production configuration.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Successful Sales request |
| 2 | Successful Service request |
| 3 | HTTP 503 followed by recovery |
| 4 | Service API transient failure recovery |
| 5 | Retry exhaustion |
| 6 | HTTP 400 without retry |
| 7 | HTTP 401 without retry |
| 8 | HTTP 404 without retry |
| 9 | HTTP 429 with Retry-After |
| 10 | Network exception followed by recovery |
| 11 | Retry disabled through configuration |
| 12 | Per-attempt timeout followed by recovery |
| 13 | Timeout on both attempts |
| 14 | Total pipeline timeout during retry delay |
| 15 | Cancellation before HTTP execution |
| 16 | Cancellation during HTTP execution |
| 17 | Malformed external JSON |
| 18 | External VIN mismatch |
| 19 | Successful empty document response |
| 20 | Correct endpoint and source mapping |

### Engineering Review

Application-layer mocks verify business outcomes
but cannot prove actual retry policy execution.

The HTTP resilience tests execute production
client registrations and resilience handlers.

Only the underlying network transport
is replaced.

The controlled handler records each HTTP attempt.

This allows one client operation to be verified
as producing multiple transport attempts when
an eligible transient failure occurs.

### Timeout Verification

The timeout tests use pending HTTP operations
that observe cancellation tokens.

The actual resilience policy is responsible
for cancelling those operations.

Timeout exceptions are not manually injected
for the actual timeout enforcement tests.

The original task state is checked to distinguish
a client-generated TimeoutException from the
test safety timeout.

### Retry-After Verification

One test verifies successful recovery after
HTTP 429 containing a Retry-After header.

Another test uses a Retry-After delay exceeding
the total pipeline timeout.

The latter verifies that the overall pipeline
stops before starting another transport attempt.

The exact Retry-After delay duration is not
measured by the recovery test.

### Verification

- Previously reported passing tests: 103.
- New HTTP resilience test cases: 20.
- Expected cumulative automated tests: 123.
- HTTP resilience test execution: Pending confirmation.
- Retry recovery: Pending confirmation.
- Retry exhaustion: Pending confirmation.
- Timeout enforcement: Pending confirmation.
- Cancellation behaviour: Pending confirmation.
- Combined test execution: Pending confirmation.
- Final code coverage: Pending measurement.

### Limitations

The controlled HTTP transport does not
independently verify:

- DNS resolution.
- TCP connection establishment.
- TLS negotiation.
- Real network packet loss.
- External server availability.
- External server cancellation behaviour.
- Production workload scalability.
- Complete response-body timeout coverage.
- Strict end-to-end application deadlines.

A running-process smoke test remains necessary
before final assessment submission.

### Outcome

A dedicated Infrastructure integration test
suite was prepared for actual HTTP resilience
and client behaviour verification.

Execution results must be recorded before
marking this session as verified.

---

## 6. Consolidated Engineering Decisions

| Area | Decision | Rationale |
|---|---|---|
| Architecture | Lightweight Clean Architecture | Maintainability and testability |
| Backend | ASP.NET Core | Structured REST implementation |
| Runtime | .NET 10 | Modern .NET platform |
| External communication | Typed HTTP clients | Independent source integration |
| Concurrency | Task.WhenAll | Overlapping external I/O |
| Persistence | SQLite | Simple persistent local storage |
| ORM | EF Core | Mapping and migrations |
| Document storage | Live retrieval | Avoid stale document duplication |
| Partial failure | Preserve successful source results | Maintain useful availability |
| Total failure | HTTP 503 | Explicit dependency unavailability |
| Retry | Maximum one retry | Limit retry amplification |
| Timeout | Per-attempt and total pipeline budgets | Bound external pipeline waiting |
| Logging | Structured JSON | Troubleshooting and correlation |
| Metrics | System.Diagnostics.Metrics | Built-in instrumentation |
| Tracing | ActivitySource | Distributed tracing readiness |
| Unit testing | xUnit and Moq | Isolated business logic verification |
| API integration | WebApplicationFactory | Public HTTP contract verification |
| Database integration | Real temporary SQLite files | Verify relational behaviour |
| HTTP integration | Controlled transport handler | Verify actual resilience policies |

---

## 7. AI-Assisted Corrections and Lessons

### 7.1 Dependency Injection

Initial runtime dependency resolution failed
during controller activation.

Reviewing service registration and introducing
startup validation improved reliability.

### 7.2 Development Milestone Verification

The unit test setup was initially assumed
complete before the test project existed.

The workflow returned to the project setup
stage and verified its creation before continuing.

This demonstrated the importance of confirming
actual implementation progress.

### 7.3 Timeout Scope

The original timeout terminology required
additional precision.

The configured total HTTP resilience timeout
does not guarantee a strict end-to-end
application deadline.

The documentation was corrected to reflect
the actual policy scope.

### 7.4 Mocking Limitations

Mocked repository interactions do not prove
actual data persistence.

Mocked HTTP client exceptions do not prove
actual Polly retry execution.

Dedicated Infrastructure tests were introduced
to address these gaps.

### 7.5 Concurrency Verification

Timing-based concurrency assertions can be
unreliable across different environments.

TaskCompletionSource was selected to verify
execution ordering more deterministically.

### 7.6 Privacy Considerations

Application logs, metric tags and trace tags
should not contain unnecessary vehicle identifiers.

Framework and diagnostic output still require
production privacy review.

### 7.7 Documentation Accuracy

Implementation documentation must distinguish:

- Implemented functionality.
- Expected behaviour.
- Observed runtime behaviour.
- Developer-reported test results.
- Pending verification.
- Future improvements.

AI-generated expected results must not be
presented as completed verification.

---

## 8. Current Automated Test Results

| Test Suite | Cases | Status |
|---|---:|---|
| VIN validation | 43 | Reported passed |
| Document aggregation | 20 | Reported passed |
| Concurrency and cancellation | 10 | Reported passed |
| REST API integration | 18 | Reported passed |
| SQLite persistence | 12 | Reported passed |
| HTTP resilience | 20 | Pending confirmation |
| Total | 123 | 103 reported passed |

The developer reported successful execution
of all 103 previously implemented tests.

The remaining 20 HTTP resilience tests require
local execution confirmation.

A final combined coverage report has not yet
been inspected.

---

## 9. Quality Assurance Strategy

The final assessment review will verify:

- Successful solution compilation.
- Reproducible dependency restoration.
- Correct architecture dependencies.
- Successful local application startup.
- Expected API responses.
- Accurate document aggregation.
- Partial failure behaviour.
- Total failure behaviour.
- Cancellation propagation.
- SQLite persistence.
- HTTP retry execution.
- Timeout enforcement.
- Automated test results.
- Code coverage.
- Configuration consistency.
- Sensitive data handling.
- Documentation accuracy.
- README reproducibility.

High code coverage will not be treated as
the sole measure of correctness.

Meaningful assertions and business requirement
coverage remain essential.

---

## 10. Security and Responsible AI Usage

The assessment uses synthetic vehicle data.

No real customer document content is required.

The development process should not provide AI
tools with production credentials, access tokens
or confidential customer data.

AI-generated code should be reviewed for:

- Incorrect assumptions.
- Security vulnerabilities.
- Unsafe exception handling.
- Sensitive data exposure.
- Unnecessary dependencies.
- Incorrect concurrency behaviour.
- Invalid API contracts.
- Incomplete tests.

Production authentication, authorization and
deployment hardening remain outside the
current assessment implementation.

---

## 11. Remaining Development Activities

- Execute and verify all HTTP resilience tests.
- Generate combined HTML code coverage.
- Review uncovered business logic.
- Complete final code review.
- Complete configuration and security review.
- Execute running-process smoke tests.
- Verify final database persistence.
- Complete README.md.
- Add the README AI Collaboration Narrative.
- Reconcile documentation with actual results.
- Prepare the assessment video.
- Prepare for the technical walkthrough.

---

## 12. Conclusion

Generative AI contributed to requirement analysis,
architecture exploration, implementation guidance,
debugging, automated testing and documentation.

The development process progressed incrementally
through independently verifiable stages.

AI-generated recommendations were refined
through local execution, observed runtime
issues and automated test development.

The solution demonstrates the use of AI as
an engineering collaborator rather than a
substitute for technical understanding.

The developer remains responsible for final
correctness, verification and assessment
submission quality.
