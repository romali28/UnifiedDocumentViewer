# AI Collaboration Journal

## Project Information

**Project:** Keyloop Unified Document Viewer

**Scenario:** Scenario D - Unified Document Viewer

**Domain:** Operate

**Implementation:** Backend Service

**Technology:** C#, ASP.NET Core Web API, .NET 10

---

## 1. Objective

The objective of this project is to build a maintainable,
reliable and testable backend application that retrieves
and consolidates vehicle-related documents from two
independent dealership systems.

The application demonstrates:

- Backend application development.
- System design and architectural decision-making.
- External REST API integration.
- Asynchronous and concurrent programming.
- Database persistence.
- Failure handling and reliability.
- Observability.
- Automated testing.
- AI-assisted software engineering.

---

## 2. AI Collaboration Strategy

Generative AI is used as a development collaborator
throughout the software development lifecycle.

Rather than generating the entire application in a
single interaction, the development process follows
an incremental approach.

AI assistance is used for:

- Requirement analysis.
- Architecture planning.
- Technology selection.
- Identifying architectural alternatives.
- Code generation.
- Technical concept explanation.
- Code review.
- Debugging.
- Identifying potential edge cases.
- Test case identification.
- Technical documentation.

AI-generated recommendations are treated as proposals
that require engineering review and verification.

The purpose of this approach is to maintain visibility
over technical decisions and ensure that the final
implementation remains understandable and maintainable.

---

## 3. AI Tools

### 3.1 ChatGPT

ChatGPT is used as the primary AI development
collaborator for this assessment.

Its contributions include:

- Analysing assessment requirements.
- Comparing implementation scenarios.
- Designing the system architecture.
- Generating initial code implementations.
- Explaining C# and .NET concepts.
- Identifying potential implementation risks.
- Investigating application errors.
- Preparing technical documentation.
- Planning testing and verification activities.

### 3.2 GitHub Copilot

GitHub Copilot was considered as an optional
coding and code review assistant.

Actual usage will be documented if it is used
during the remaining implementation stages.

---

## 4. Development Workflow

The AI-assisted development process follows these steps:

1. Understand the business requirement.
2. Identify technical constraints and assumptions.
3. Provide focused instructions to the AI.
4. Review the proposed technical approach.
5. Evaluate architectural implications.
6. Integrate the selected implementation.
7. Compile the application.
8. Verify application behaviour.
9. Investigate and correct identified issues.
10. Document technical decisions and verification results.
11. Commit validated changes using Git.

This workflow supports incremental development
and traceability of engineering decisions.

---

## 5. Session 01 - Requirement Analysis and Project Setup

### Objective

Understand the Keyloop assessment requirements and
establish the initial development environment.

### AI Assistance

ChatGPT assisted with comparing the four available
assessment scenarios:

- Unified Service Scheduler.
- Intelligent Inventory Dashboard.
- Sales Lead Management Tool.
- Unified Document Viewer.

Scenario D was selected because it provides an
opportunity to demonstrate backend development,
concurrent API communication, external integrations
and reliability engineering.

### Technical Decisions

- Select Scenario D.
- Implement the backend service.
- Use ASP.NET Core Web API.
- Target .NET 10.
- Use controller-based REST APIs.
- Adopt lightweight Clean Architecture.
- Use Git for version control.
- Use GitHub for repository management.

### Project Structure

The initial solution contains:

- Keyloop.DocumentViewer.Api
- Keyloop.DocumentViewer.Application
- Keyloop.DocumentViewer.Domain
- Keyloop.DocumentViewer.Infrastructure

Each project has a clearly defined responsibility.

### Verification

The following activities were confirmed during
the initial setup:

- Installed .NET SDK verified.
- Installed Git version verified.
- Solution file created.
- ASP.NET Core Web API project created.
- Domain project created.
- Application project created.
- Infrastructure project created.
- All four initial projects registered in the solution.

### Outcome

The initial development environment and solution
structure were established.

---

## 6. Session 02 - System Design and Architecture

### Objective

Define the business requirements, architecture,
database strategy, API contracts and reliability
considerations.

### AI Assistance

ChatGPT assisted with:

- Functional requirement identification.
- Non-functional requirement identification.
- Architecture diagrams.
- Sequence diagrams.
- API contract design.
- Database schema design.
- Technology comparison.
- Observability planning.
- Reliability planning.
- Identifying ambiguous requirements.

### Technical Decisions

- Use lightweight Clean Architecture.
- Execute external API requests concurrently.
- Use Task.WhenAll for concurrent operations.
- Persist search history using SQLite.
- Keep external dealership systems as the source
  of truth for vehicle documents.
- Return partial results when one source fails.
- Return HTTP 503 when both sources fail.
- Use dependency injection and interface abstractions.
- Avoid unnecessary distributed infrastructure.

### Alternatives Considered

- Single-project architecture.
- Sequential external API requests.
- SQL Server instead of SQLite.
- Permanent local document storage.
- Full frontend implementation.
- Cloud deployment.

### Trade-offs Identified

Clean Architecture introduces additional projects
and interfaces compared with a single-project
implementation.

However, it improves separation of concerns
and independent testing.

Live document retrieval avoids stale local data
but introduces dependency on external system
availability.

SQLite simplifies assessment execution but is
less suitable for high-concurrency distributed
deployments.

Partial results improve availability but require
clear identification of failed external systems.

### Verification

- System design document prepared.
- Architectural responsibilities defined.
- Request flow documented.
- Technology choices documented.
- Business assumptions documented.
- Implementation-level validation remains incremental.
- Performance validation remains pending.

### Outcome

The system design established a foundation for
incremental application development.

---

## 7. Session 03 - Domain Models and Application Contracts

### Objective

Define the core business entities, application
interfaces, DTOs and VIN validation rules.

### AI Assistance

ChatGPT proposed:

- Domain entities.
- Strongly typed enumerations.
- Application interfaces.
- Asynchronous method contracts.
- Cancellation support.
- Data transfer objects.
- Source-specific operation outcomes.
- VIN normalization and format validation.

### Domain Components

- VehicleDocument
- SearchHistory
- DocumentSource
- SearchStatus

### Application Interfaces

- ISalesApiClient
- IServiceApiClient
- ISearchHistoryRepository
- IDocumentAggregationService

### Application DTOs

- DocumentSearchRequest
- DocumentDto
- SourceResult
- DocumentSearchResponse

### Validation Component

- VinValidator

### Technical Decisions

- Keep Domain independent of external frameworks.
- Use interfaces for external system communication.
- Use a focused repository interface for persistence.
- Propagate CancellationToken.
- Expose read-only document collections.
- Separate domain entities from public API contracts.
- Use required properties and init accessors.
- Derive document count from the document collection.
- Derive partial-result information from SearchStatus.
- Validate VIN values before external communication.

### VIN Validation Rules

- Exactly 17 characters.
- English letters and numeric digits.
- Exclude the letters I, O and Q.
- Remove leading and trailing whitespace.
- Convert lowercase input to uppercase.
- Reject null and empty input.

VIN checksum validation and manufacturer verification
are outside the current assessment scope.

### Technical Review Considerations

- Required properties do not replace business validation.
- IReadOnlyList does not guarantee complete immutability.
- DTOs should expose only required information.
- External errors should not expose sensitive details.
- Empty successful responses must remain distinguishable
  from failed external operations.

### Verification

- Domain and Application implementation completed
  according to development progress.
- Automated VIN validation tests: Pending.
- DTO serialization verification: Pending.
- Automated contract verification: Pending.

### Outcome

Core business models and application contracts were
established for document retrieval and aggregation.

---

## 8. Session 04 - Document Aggregation Service

### Objective

Implement concurrent document retrieval, document
aggregation and independent external failure handling.

### AI Assistance

ChatGPT provided an initial implementation using:

- Constructor dependency injection.
- Task.WhenAll.
- Async and await.
- Delegates.
- Lambda expressions.
- LINQ.
- Switch expressions.
- Exception filters.
- Structured logging.
- Stopwatch-based duration measurement.

### Technical Decisions

- Initiate both external requests before awaiting.
- Use Task.WhenAll to coordinate concurrent operations.
- Handle expected integration failures independently.
- Preserve successful documents during partial failures.
- Identify failed external sources.
- Map domain entities into response DTOs.
- Sort documents by creation timestamp.
- Display newest documents first.
- Apply source and document ID as secondary sorting.
- Propagate client cancellation.
- Persist search history through a repository interface.
- Log persistence failures without discarding
  successfully retrieved documents.

### Concurrent Execution

The aggregation service initiates Sales and Service
operations independently before awaiting their
combined completion.

This avoids unnecessary sequential waiting.

Task.Run is not required because HTTP communication
is asynchronous I/O.

### Failure Handling Strategy

The aggregation service distinguishes:

- Successful retrieval from both external systems.
- Successful retrieval from one external system.
- Failure of both external systems.
- Client cancellation.
- Unexpected application failures.

Expected integration failures include:

- HttpRequestException.
- TimeoutException.
- JsonException.
- External operation cancellation caused by timeout.

Client-request cancellation is propagated rather
than incorrectly classified as a source failure.

Unexpected programming errors are not silently
converted into partial results.

### Performance Considerations

The aggregation service measures:

- Sales API operation duration.
- Service API operation duration.
- Overall document search duration.

SearchHistory.DurationMs records the duration
before the database write.

The final application completion log includes
the persistence operation.

This distinction helps separate retrieval performance
from database write overhead.

### Verification Considerations

- Confirm both external operations start independently.
- Verify successful aggregation.
- Verify partial failure handling.
- Verify complete external failure handling.
- Verify successful empty responses.
- Verify source information.
- Verify document sorting.
- Verify cancellation propagation.
- Verify persistence failure handling.

### Verification

- Aggregation implementation completed according
  to development progress.
- Automated business logic tests: Pending.
- Concurrent execution verification: Pending.
- Integration testing: Pending.
- Performance measurement: Pending.

### Outcome

The document aggregation service established the
core business processing of the application.

---

## 9. Session 05 - Mock External APIs

### Objective

Simulate the Sales and Service dealership systems
using independent HTTP endpoints.

### AI Assistance

ChatGPT proposed:

- A separate ASP.NET Core mock API project.
- Independent external document contracts.
- Synthetic vehicle document data.
- Separate controller endpoints.
- Configurable failure simulation.
- Asynchronous response delays.

### Project

Keyloop.DocumentViewer.MockApis

### Components

- ExternalDocument
- MockDocumentStore
- SalesController
- ServiceController

### Technical Decisions

- Host both logical external systems in one mock
  ASP.NET Core application.
- Keep mock system contracts independent of the
  main application's Domain and Application projects.
- Provide separate Sales and Service endpoints.
- Use synthetic document metadata.
- Use Task.Delay rather than Thread.Sleep.
- Support request cancellation.
- Provide configurable simulation modes.

### Mock API Endpoints

Sales System:

GET /api/sales/documents/{vin}

Service System:

GET /api/service/documents/{vin}

Local base address:

http://localhost:5101

### Simulation Modes

| Mode | Behaviour |
|---|---|
| success | Return matching documents |
| empty | Return an empty collection |
| failure | Return HTTP 503 |
| timeout | Delay the response by 10 seconds |

### Synthetic Test Data

Sample VIN:

1HGCM82633A004352

Sales documents:

- Purchase Invoice.
- Sales Agreement.
- Delivery Receipt.

Service documents:

- Service History.
- Repair Invoice.
- Maintenance Report.

All records are synthetic and do not represent
actual customer or dealership information.

### Simulated Response Durations

- Sales API: 800 milliseconds.
- Service API: 1200 milliseconds.
- Timeout simulation: 10 seconds.

Sequential external waiting time:

800 + 1200 = 2000 milliseconds.

Concurrent external waiting time:

max(800, 1200) = 1200 milliseconds.

The theoretical waiting-time reduction is 40%.

These figures are based on configured simulation
delays and are not measured performance results.

Actual response times include network,
application and database overhead.

### Trade-offs

Hosting both external systems in one mock application
simplifies local execution and assessment review.

However, this approach does not provide independent
deployment, scaling or process-level failure isolation.

### Verification

- Mock API implementation completed according
  to development progress.
- Individual endpoint test evidence: To be recorded.
- Failure simulation test evidence: To be recorded.
- Timeout simulation test evidence: To be recorded.
- Automated integration testing: Pending.

### Outcome

HTTP-based dealership system simulators were
established for external integration testing.

---

## 10. Session 06 - Infrastructure HTTP Clients

### Objective

Implement HTTP-based communication with the
Sales and Service dealership systems.

### AI Assistance

ChatGPT proposed:

- Typed HTTP clients.
- IHttpClientFactory registration.
- Strongly typed configuration.
- Options Pattern.
- JSON deserialization.
- External document validation.
- External-to-domain model mapping.
- Configurable request timeouts.
- Startup configuration validation.

### Components

- SalesApiClient
- ServiceApiClient
- ExternalApiSettings
- ExternalApiOptions
- ExternalDocumentResponse
- DependencyInjection

### Technical Decisions

- Use IHttpClientFactory for HTTP client management.
- Create independent typed HTTP client implementations.
- Externalize endpoint URLs.
- Externalize request timeout settings.
- Externalize mock simulation modes.
- Validate configuration during application startup.
- Propagate CancellationToken.
- Validate unsuccessful HTTP responses using
  EnsureSuccessStatusCode.
- Deserialize external JSON responses into
  infrastructure-specific models.
- Validate external document identifiers and names.
- Verify that returned documents match the
  requested VIN.
- Assign document source information internally.
- Distinguish invalid responses from successful
  empty collections.
- Remove default typed HTTP client logging to
  reduce exposure of VIN values in request URLs.

### External Configuration

The application uses an ExternalApis configuration
section containing separate configuration for
Sales and Service.

Each source defines:

- BaseUrl.
- TimeoutSeconds.
- Mode.

The initial request timeout is three seconds.

### Technical Review

IHttpClientFactory manages underlying HTTP handlers
and connection lifetimes.

The application does not create a new independent
HttpClient connection pool for each request.

Typed clients encapsulate source-specific
integration behaviour.

Separate client implementations currently contain
some duplicated retrieval and mapping logic.

This duplication is accepted initially because
actual external systems may evolve independently.

Shared behaviour can be extracted if appropriate.

### Security Considerations

Request URLs contain vehicle identifiers.

Default HTTP client logging is removed to reduce
unnecessary exposure of VIN values.

Additional framework logging and tracing output
must be reviewed before production deployment.

### Verification

Step 4.7 was reported as completed.

- HTTP client implementation: Completed.
- External configuration: Completed.
- Dependency registration extension: Completed.
- Build completion: Reported.
- Automated HTTP client tests: Pending.
- End-to-end timeout verification: Pending.
- Retry implementation: Pending.

### Outcome

Typed HTTP client implementations were established
for communication with the mock dealership systems.

---

## 11. Session 07 - SQLite and Entity Framework Core

### Objective

Implement persistent search history storage using
SQLite and Entity Framework Core.

### AI Assistance

ChatGPT proposed:

- Database integration structure.
- AppDbContext implementation.
- Entity configuration.
- Repository implementation.
- Dependency injection registration.
- Database constraints.
- Index configuration.
- EF Core migration commands.
- Database file exclusion from version control.

### Components

- AppDbContext
- SearchHistoryConfiguration
- SearchHistoryRepository
- DependencyInjection
- InitialCreate migration
- AppDbContextModelSnapshot

### Technical Decisions

- Use SQLite for lightweight persistent storage.
- Use Entity Framework Core for database access.
- Keep persistence configuration in Infrastructure.
- Use Fluent API instead of persistence-specific
  annotations in Domain entities.
- Persist SearchHistory rather than external documents.
- Use a focused repository interface.
- Configure a primary key using Guid.
- Use application-generated search identifiers.
- Create an index on VIN.
- Configure database-level check constraints.
- Store SearchStatus as an integer.
- Register DbContext and the repository as scoped.
- Use migrations for database schema management.
- Resolve database paths against the API content root.
- Commit migration files and the model snapshot.
- Exclude generated database files from Git.

### Database Schema

Table: SearchHistories

| Column | Purpose |
|---|---|
| Id | Unique search identifier |
| Vin | Normalized vehicle identifier |
| SearchedAt | Search initiation timestamp |
| TotalDocuments | Number of retrieved documents |
| Status | Search outcome |
| SalesSucceeded | Sales System outcome |
| ServiceSucceeded | Service System outcome |
| DurationMs | Retrieval duration before persistence |

### Database Constraints

The proposed database configuration includes:

- VIN length equals 17 characters.
- TotalDocuments must be non-negative.
- DurationMs must be non-negative.
- SearchStatus must contain a supported value.
- Required properties must not be null.

Application-level validation remains responsible
for checking permitted VIN characters.

### Persistence Strategy

External systems remain the source of truth for
vehicle documents.

The local database stores search history for
diagnostics, auditing and performance analysis.

This avoids unnecessary duplication of external
document metadata.

### Dependency Lifetime Considerations

AppDbContext and SearchHistoryRepository use
scoped dependency injection lifetimes.

DbContext is not thread-safe.

Concurrent external HTTP requests complete before
search history persistence is attempted.

The implementation therefore avoids parallel
operations on the same DbContext instance.

### Database Failure Handling

Search history persistence failures are logged.

A persistence failure does not invalidate
otherwise successfully retrieved documents.

This is appropriate because search history is
supporting information rather than a mandatory
compliance audit in the current assessment scope.

### Migration Strategy

The database schema is managed through
Entity Framework Core migrations.

Migration files are included in version control
so that assessment reviewers can recreate the
database locally.

Generated SQLite database files are excluded
from version control.

### Trade-offs

SQLite simplifies local setup but is less suitable
for high-concurrency distributed deployments.

A server-based database such as PostgreSQL or
Azure SQL Database could be evaluated for
production workloads.

### Verification

Step 4.8 was reported as completed.

- Database integration implementation: Completed.
- EF Core migration creation: Reported completed.
- SQLite database creation: Reported completed.
- Schema verification: Reported completed.
- Automated repository testing: Pending.
- Search history persistence through REST requests:
  Pending confirmation.
- Database failure behaviour: Pending verification.

### Outcome

The persistence components and database migration
workflow were established.

End-to-end persistence remains subject to
successful application integration.

---

## 12. Session 08 - REST API Controller and Integration

### Objective

Expose the unified document search operation through
a REST API and connect Application, Infrastructure
and persistence components.

### AI Assistance

ChatGPT proposed:

- REST API controller implementation.
- Controller routing.
- Input validation.
- HTTP response status mapping.
- Dependency injection configuration.
- JSON serialization.
- ProblemDetails responses.
- Basic health monitoring.
- OpenAPI configuration.
- HTTP request examples.
- Application integration workflow.

### Components

- VehicleDocumentsController
- Program.cs
- Keyloop.DocumentViewer.Api.http

### API Endpoint

GET /api/vehicles/{vin}/documents

The controller receives a VIN, validates the input,
creates a DocumentSearchRequest and delegates
business processing to IDocumentAggregationService.

### Technical Decisions

- Use controller-based REST endpoints.
- Keep HTTP responsibilities inside the controller.
- Keep document aggregation inside Application.
- Validate VIN before external communication.
- Return HTTP 200 for successful retrieval.
- Return HTTP 200 for explicitly identified
  partial results.
- Return HTTP 400 for invalid VIN values.
- Return HTTP 503 when both external systems fail.
- Use ProblemDetails for standardized error responses.
- Use exception handling middleware for unexpected
  application failures.
- Serialize source and status enumerations as strings.
- Register the aggregation service as scoped.
- Register infrastructure dependencies at startup.
- Expose OpenAPI documentation in Development.
- Provide a basic health endpoint.
- Expose Program for future WebApplicationFactory tests.
- Provide an HTTP test harness.

### HTTP Response Mapping

| Search Outcome | HTTP Status |
|---|---|
| Success | 200 OK |
| PartialSuccess | 200 OK |
| Failed | 503 Service Unavailable |
| Invalid VIN | 400 Bad Request |
| Unexpected error | 500 Internal Server Error |

### Local Application Configuration

Main API:

http://localhost:5100

Mock external systems:

http://localhost:5101

Health endpoint:

GET /health

OpenAPI endpoint:

GET /openapi/v1.json

OpenAPI is available in the development environment.

The health endpoint provides basic application
availability information and does not currently
verify external dependencies.

### Integration Review Considerations

- Verify that dependency injection resolves
  all required services.
- Verify JSON response contracts.
- Verify source identification.
- Verify VIN validation.
- Verify complete document retrieval.
- Verify successful empty responses.
- Verify partial failure handling.
- Verify total external failure handling.
- Verify database persistence independently
  of successful HTTP responses.
- Verify concurrent execution.
- Verify unexpected error handling.
- Avoid exposing sensitive exception details.

---

### 12.1 Debugging and Refinement

#### Issue 01 - Dependency Injection Resolution Failure

During initial REST API integration, the application
encountered an InvalidOperationException when a
document search request was submitted.

#### Observed Error

Unable to resolve service for type:

Keyloop.DocumentViewer.Application.Interfaces.
IDocumentAggregationService

while attempting to activate:

Keyloop.DocumentViewer.Api.Controllers.
VehicleDocumentsController

#### Observed Behaviour

The main API received the HTTP request but failed
while attempting to instantiate the controller.

The controller action could not execute because
its required constructor dependency could not
be resolved.

An ASP.NET Core developer exception page was
displayed in the browser.

The error was captured in a screenshot during
local application execution.

#### AI Assistance

The error screenshot was provided to ChatGPT
for investigation.

AI identified the failure as a dependency injection
resolution problem rather than an external API,
database or document aggregation error.

The proposed investigation focused on Program.cs
and the application's service registration.

#### Confirmed Problem

IDocumentAggregationService was unavailable in
the running application's dependency injection
container when the controller was activated.

#### Potential Root Causes

The following possibilities were identified:

- The aggregation service registration was missing.
- Program.cs changes were not saved.
- The application was running an earlier build.
- The incorrect startup configuration was active.

The exact source-code cause requires confirmation
from the local implementation.

#### Proposed Corrective Action

Ensure the following registration exists in the
main API Program.cs:

```csharp
builder.Services.AddScoped<
    IDocumentAggregationService,
    DocumentAggregationService>();
```

The registration must occur before:

```csharp
var app = builder.Build();
```

Ensure the required Application namespaces
are imported:

```csharp
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Application.Services;
```

The infrastructure registration must also be
configured before the application is built:

```csharp
builder.Services.AddInfrastructure(
    builder.Configuration,
    builder.Environment.ContentRootPath);
```

#### Verification Procedure

1. Review the main API Program.cs.
2. Confirm the application service registration.
3. Confirm infrastructure service registration.
4. Save the source files.
5. Stop the running main API.
6. Rebuild the solution.
7. Restart the main API.
8. Ensure the mock API remains available.
9. Execute the unified VIN search endpoint.
10. Verify that the controller can be activated.
11. Verify the consolidated document response.
12. Inspect SQLite search history.
13. Review application logs for additional errors.

#### Expected Result

The application should resolve
IDocumentAggregationService successfully.

The controller should delegate document retrieval
to DocumentAggregationService.

For the sample VIN, when both external systems
are operating successfully, the API should return:

- HTTP 200 OK.
- SearchStatus.Success.
- Six consolidated documents.
- Three Sales documents.
- Three Service documents.
- No failed sources.

#### Verification Status

- Dependency injection exception: Observed.
- AI-assisted investigation: Completed.
- Corrective implementation proposed.
- Successful rebuild: Pending confirmation.
- Successful application restart: Pending confirmation.
- Successful document retrieval: Pending confirmation.
- Database persistence after correction:
  Pending confirmation.

The issue will only be marked as resolved after
successful local execution.

#### Learning

Defining an interface and creating its concrete
implementation does not automatically register
that implementation with the dependency injection
container.

ASP.NET Core requires an appropriate service
registration to resolve constructor dependencies.

A solution may compile successfully but still
fail at runtime if service registrations are
missing or incorrect.

This demonstrates the difference between
compile-time verification and runtime
integration verification.

#### Dependency Lifetime Review

DocumentAggregationService is registered as scoped
because it depends on a scoped repository and DbContext.

Registering it as a singleton could introduce an
invalid dependency lifetime relationship.

Scoped registration keeps the application service
and persistence dependencies within the same
request scope.

#### Preventive Improvements

Potential preventive improvements include:

- Validate dependency injection configuration
  during application startup.
- Include application startup integration tests.
- Include a test that resolves the aggregation service.
- Verify all controller dependencies.
- Run an end-to-end smoke test after changes
  to dependency registration.

These improvements will be evaluated during
automated testing.

---

### 12.2 REST API Verification Status

| Verification Activity | Status |
|---|---|
| Controller implementation | Prepared |
| Application registration | Correction proposed |
| Main API startup | Application reached request handling |
| Mock API startup | Pending current confirmation |
| Controller dependency resolution | Failure observed |
| Successful document retrieval | Pending confirmation |
| Lowercase VIN normalization | Pending end-to-end verification |
| Invalid VIN response | Pending verification |
| Successful empty response | Pending verification |
| Partial failure handling | Pending verification |
| Total failure handling | Pending verification |
| Timeout handling | Pending verification |
| SQLite search history | Pending end-to-end verification |
| Concurrent HTTP execution | Pending verification |
| Automated unit testing | Pending |
| Automated integration testing | Pending |

### Outcome

The REST API integration established the application
entry point and HTTP contract.

Initial runtime execution identified a dependency
injection configuration problem.

AI assistance was used to investigate the error
and propose a targeted correction.

Further execution is required to confirm the
correction and validate the complete request flow.

---

## 13. AI-Assisted Technical Decision Summary

| Area | Selected Approach | Reason |
|---|---|---|
| Framework | ASP.NET Core Web API | REST APIs and asynchronous development |
| Runtime | .NET 10 | Modern development platform |
| Architecture | Clean Architecture | Separation and maintainability |
| Domain models | Strongly typed entities | Clear business representation |
| Public contracts | DTOs | Independent API contracts |
| VIN validation | Static validator | Simple and deterministic validation |
| API concurrency | Task.WhenAll | Reduce external waiting time |
| External communication | Typed HTTP clients | Independent source integrations |
| HTTP management | IHttpClientFactory | Handler lifetime management |
| Configuration | Options Pattern | Strongly typed settings |
| Persistence | SQLite | Simplified local execution |
| ORM | Entity Framework Core | Entity mapping and migrations |
| Repository | Focused interface | Dependency inversion and testability |
| Error handling | Independent source outcomes | Preserve available documents |
| Logging | ILogger | Structured diagnostic information |
| Health monitoring | Basic health endpoint | Application availability |
| Documentation | OpenAPI | Clear REST API contracts |
| Version control | Git and GitHub | Traceable development history |
| Deployment | Local execution | Simplified assessment review |

---

## 14. AI Output Review and Verification Strategy

AI-generated code must be evaluated for:

### Correctness

- Does the implementation satisfy the business
  requirement?
- Does the implementation handle expected edge cases?
- Are response contracts consistent?

### Architecture

- Does the implementation respect project boundaries?
- Are responsibilities assigned to appropriate layers?
- Are dependencies correctly registered?

### Reliability

- Are external failures handled independently?
- Is client cancellation propagated?
- Are timeouts configured appropriately?
- Are unexpected errors handled correctly?

### Performance

- Are external requests executed concurrently?
- Are unnecessary blocking operations avoided?
- Are database operations appropriately scoped?
- Are performance assumptions verified?

### Security

- Are inputs validated?
- Are sensitive identifiers protected?
- Are internal exception details excluded from
  public responses?
- Are secrets excluded from version control?

### Maintainability

- Is the implementation understandable?
- Are naming conventions consistent?
- Is unnecessary duplication avoided?
- Can individual components be independently tested?

### Testability

- Can external dependencies be replaced with mocks?
- Can the Application layer be tested independently?
- Can the complete API be hosted for integration tests?

---

## 15. Planned Automated Testing

### Unit Testing

Planned unit test coverage includes:

- Valid VIN.
- Invalid VIN length.
- Invalid VIN characters.
- Null VIN.
- Empty VIN.
- VIN normalization.
- Successful document aggregation.
- Partial external failure.
- Total external failure.
- Successful empty collections.
- Document source identification.
- Duplicate identifiers across different sources.
- Document sorting.
- Cancellation propagation.
- Search history creation.
- Database failure tolerance.
- Unexpected exception propagation.
- Concurrent external operation execution.

### Integration Testing

Planned integration test coverage includes:

- Application startup.
- Dependency injection resolution.
- REST API routing.
- HTTP status mapping.
- JSON response serialization.
- External HTTP communication.
- SQLite persistence.
- Configuration validation.
- External timeout handling.
- Health endpoint.
- OpenAPI availability.

### Performance Verification

The performance verification process will compare:

- Individual source response durations.
- Concurrent external retrieval duration.
- Overall document search duration.
- Search history persistence overhead.

Theoretical performance estimates will remain
separate from measured results.

---

## 16. Challenges and Lessons Learned

### Architectural Complexity

A layered architecture provides clear boundaries
but introduces additional projects and interfaces.

The implementation should remain proportional
to the size of the assessment.

### Asynchronous Programming

Asynchronous programming does not automatically
mean concurrent execution.

Multiple asynchronous operations must be initiated
before awaiting their combined completion to
avoid unnecessary sequential waiting.

### External Failure Handling

External system failures should be handled
independently when the business operation can
still provide useful partial results.

### Database Persistence

A successful HTTP response does not necessarily
prove database persistence succeeded.

Database behaviour must be verified independently.

### Dependency Injection

Successful compilation does not guarantee that
runtime dependency resolution will succeed.

Application startup and controller activation
must be included in the verification strategy.

### AI-Assisted Development

AI can accelerate implementation and identify
potential architectural considerations.

However, generated code must be reviewed and
verified against actual application behaviour.

AI-generated expected results must not be
presented as successful execution evidence.

---

## 17. Engineering Ownership

AI is used as a development collaborator rather
than a replacement for technical judgement.

The developer remains responsible for:

- Understanding the business requirements.
- Reviewing architecture recommendations.
- Understanding generated code.
- Evaluating technical trade-offs.
- Investigating runtime errors.
- Correcting implementation problems.
- Verifying application behaviour.
- Maintaining accurate documentation.
- Ensuring assessment requirements are satisfied.

The final implementation must be understandable,
maintainable and explainable without relying
on the AI tool during the technical discussion.

---

## 18. Current Implementation Status

Development stage:

Step 4.9 - REST API Integration and Debugging.

| Component | Status |
|---|---|
| Development environment | Verified |
| Initial solution structure | Verified |
| System design | Documented |
| Domain models | Implemented according to progress |
| Application interfaces | Implemented according to progress |
| DTOs | Implemented according to progress |
| VIN validator | Implemented according to progress |
| Document aggregation | Implemented according to progress |
| Mock external APIs | Implemented according to progress |
| Typed HTTP clients | Reported completed |
| External configuration | Reported completed |
| SQLite integration | Reported completed |
| EF Core migrations | Reported completed |
| REST controller | Implementation prepared |
| Dependency injection | Runtime issue under verification |
| HTTP timeout configuration | Implemented, verification pending |
| Retry policies | Pending |
| Overall execution budget | Pending |
| Structured logging | Implemented, verification pending |
| Dedicated metrics | Pending |
| Distributed tracing verification | Pending |
| Basic health endpoint | Prepared |
| Unit tests | Pending |
| Integration tests | Pending |
| Performance verification | Pending |
| Final README | Pending |
| Video presentation | Pending |

---

## 19. Future Collaboration Sessions

### Session 09 - Resilience and Reliability

---

## Session 09 - Resilience and Reliability

### Objective

Improve external API reliability through configurable
timeouts, retry policies and transient failure handling.

### AI Assistance

ChatGPT proposed a resilience pipeline using
Microsoft.Extensions.Http.Resilience and Polly.

The discussions covered:

- Retry policy configuration.
- Transient HTTP failures.
- Exponential backoff.
- Randomized jitter.
- Per-attempt timeouts.
- Overall HTTP pipeline timeouts.
- Client cancellation.
- Infrastructure exception translation.

### Technical Decisions

- Configure a maximum of one retry.
- Use a three-second per-attempt timeout.
- Use an eight-second total HTTP pipeline timeout
  for each external source.
- Retry eligible transient HTTP and network failures.
- Respect Retry-After headers within the available budget.
- Avoid retrying permanent client errors.
- Avoid retrying client cancellation.
- Use randomized jitter to distribute retry attempts.
- Disable the default HttpClient timeout to avoid
  conflicting timeout policies.
- Translate Polly-specific timeout exceptions into
  standard TimeoutException instances.
- Keep the Application layer independent of Polly.
- Preserve existing partial failure handling.

### Architecture Review

The resilience pipeline contains an outer total
timeout, a retry strategy and an inner per-attempt
timeout.

Strategy ordering ensures that retries remain subject
to an overall HTTP execution budget.

### Trade-offs

Retries improve resilience against temporary failures
but can increase response latency and external load.

Retry limits and timeout budgets help control this
behaviour.

The initial mock failure mode always returns an error,
so successful recovery after an initial failure will
require additional controlled testing.

### Verification

- Package installation: Pending confirmation.
- Compilation: Pending confirmation.
- Successful document retrieval: Pending.
- Transient failure retry behaviour: Pending.
- Retry exhaustion: Pending.
- Per-attempt timeout: Pending.
- Total pipeline timeout: Pending.
- Client cancellation: Pending.
- Partial result preservation: Pending.
- Automated resilience testing: Pending.

### Limitations

The resilience timeout applies to the HTTP pipeline
for each external source.

It is not a strict end-to-end deadline for the complete
controller operation, JSON processing and database
persistence.

Circuit breaker policies remain a potential future
enhancement.

### Outcome

A configurable resilience implementation was prepared
to improve external system reliability.

Runtime and automated verification will determine
whether the implementation satisfies the intended
failure-handling behaviour.

### Session 10 - Observability

Planned activities:

- Improve structured logging.
- Review trace identifiers.
- Introduce application metrics.
- Verify health monitoring.
- Review sensitive information exposure.

---

## Session 11 - Unit Testing Setup and VIN Validation

### Objective

Establish an automated testing foundation and verify
VIN format validation and normalization independently
of external APIs and database infrastructure.

### AI Assistance

ChatGPT assisted with:

- xUnit test project configuration.
- Moq dependency configuration.
- Coverlet code coverage configuration.
- Test project structure.
- Identification of validation edge cases.
- Parameterized unit test implementation.
- Test naming conventions.
- Arrange, Act, Assert testing principles.

### Technical Decisions

- Create a dedicated .NET 10 unit test project.
- Use xUnit for automated testing.
- Use Moq for dependency mocking in subsequent tests.
- Use Coverlet for code coverage measurement.
- Reference Application and Domain projects.
- Use Theory and InlineData for parameterized tests.
- Test normalization independently of validation.
- Preserve malformed internal characters.
- Exclude generated test results from version control.

### Test Coverage

| Concurrency and cancellation tests | 10 passed, reported |
| REST API integration tests | 18 prepared; execution pending |
| SQLite integration tests | Pending |
| HTTP resilience integration tests | Pending |
| Final coverage report | Pending |

### Engineering Review

VIN normalization removes surrounding whitespace
and converts input to uppercase.

VIN validation checks the normalized value against
the supported character set and required length.

Internal invalid characters must not be silently
removed because this could change the identifier.

Parameterized testing reduces duplicated test logic
while preserving independently executed test cases.

### Verification

- Unit test project creation: Completed.
- Solution registration: Completed.
- Application project reference: Completed.
- Domain project reference: Completed.
- Moq installation: Completed.
- Coverlet installation: Completed.
- Project build: Reported successful.
- Expected VIN test cases: 43.
- Passed tests: Pending execution.
- Failed tests: Pending execution.
- Code coverage: Pending measurement.

### Limitations

The current validator verifies VIN format only.

Checksum verification, manufacturer identification
and actual vehicle existence verification are
outside the assessment scope.

### Outcome

The automated testing foundation was established.

A comprehensive VIN validation test suite was
prepared for local execution and verification.

Document aggregation, concurrency, cancellation,
external failures and persistence tests will be
implemented in subsequent development sessions.

dotnet test --collect:"XPlat Code Coverage"

---

## Session 13 - Concurrency and Cancellation Unit Testing

### Objective

Verify concurrent external document retrieval,
cooperative cancellation and correct persistence
ordering using controlled asynchronous unit tests.

### AI Assistance

ChatGPT assisted with:

- Designing deterministic concurrency tests.
- Using TaskCompletionSource.
- Controlling asynchronous dependency completion.
- Simulating request cancellation.
- Verifying CancellationToken propagation.
- Distinguishing client and external cancellation.
- Introducing test safety timeouts.
- Verifying persistence execution ordering.

### Previous Verification

The developer reported successful execution of
all 63 existing unit tests:

- VIN validation tests: 43.
- Document aggregation tests: 20.

### Technical Decisions

- Use TaskCompletionSource to control asynchronous
  dependency execution.
- Use RunContinuationsAsynchronously.
- Avoid performance-based concurrency assertions.
- Verify both external operations start before
  either operation completes.
- Use a five-second safety timeout for controlled
  asynchronous waits.
- Use CancellationTokenSource to simulate cancellation.
- Verify cancellation token propagation.
- Use ThrowsAnyAsync to support derived
  cancellation exception types.
- Release controlled operations in finally blocks.
- Verify repository execution ordering.
- Keep concurrency tests independent of HTTP
  and database infrastructure.

### 13.17 Current Test Summary

| Test Suite | Total Cases | Verification Status |
|---|---:|---|
| VIN validation | 43 | Reported passed |
| Document aggregation | 20 | Reported passed |
| Concurrency and cancellation | 10 | Reported passed |
| REST API integration | 18 | Execution pending |
| Total automated tests | 91 | 73 reported passed |

The developer reported successful execution
of all 73 unit tests.

The REST API integration suite introduces
18 additional test cases.

Expected cumulative automated tests:

91.

Actual integration test results and code
coverage will be recorded following execution.

SQLite persistence and HTTP resilience
integration tests remain pending.

### Engineering Review

Using Task.WhenAll does not independently prove
that external operations execute concurrently.

The concurrency test holds both external
operations in a pending state and verifies that
both operations start before releasing either
operation.

This approach verifies execution ordering
without relying on machine-specific latency
measurements.

Client-request cancellation is propagated rather
than incorrectly treated as an external failure.

An independently cancelled external operation
can still produce a partial business result when
the other source succeeds.

Persistence must occur after both external
retrieval operations complete.

This also avoids concurrent operations against
the same scoped DbContext instance.

### Test Safety

Controlled asynchronous waits use a bounded
five-second test timeout.

Pending operations are released through finally
blocks where applicable.

The timeout is a test safeguard and does not
represent an application performance target.

### Verification

- Previously reported unit tests passed: 63.
- New concurrency and cancellation tests: 10.
- Expected cumulative unit tests: 73.
- New test execution: Pending confirmation.
- Successful tests: Pending confirmation.
- Failed tests: Pending confirmation.
- Code coverage: Pending measurement.

### Limitations

These tests verify Application layer concurrency
and cancellation behaviour using controlled
dependency mocks.

They do not independently verify:

- Actual HTTP transport cancellation.
- Polly timeout enforcement.
- External server cancellation behaviour.
- SQLite transaction cancellation.
- Production workload scalability.

These concerns require integration testing,
diagnostic evidence or workload testing.

### Outcome

A dedicated concurrency and cancellation test
suite was prepared to verify asynchronous
execution ordering, cancellation propagation
and persistence coordination.

The actual test results will be recorded after
successful local execution.

---

## Session 14 - REST API Integration Testing

### Objective

Verify the ASP.NET Core request pipeline,
REST API contracts, controller activation,
dependency injection and application behaviour
through automated integration tests.

### Previous Verification

The developer reported successful execution
of all 73 existing unit tests:

- VIN validation: 43.
- Document aggregation: 20.
- Concurrency and cancellation: 10.

### AI Assistance

ChatGPT assisted with:

- Integration test architecture.
- WebApplicationFactory configuration.
- Test project creation.
- Dependency replacement.
- Controlled external API responses.
- HTTP response assertions.
- JSON contract verification.
- ProblemDetails verification.
- OpenAPI verification.
- Request correlation verification.
- Test isolation and resource cleanup.

### Technical Decisions

- Create a separate integration test project.
- Target .NET 10.
- Use Microsoft.AspNetCore.Mvc.Testing.
- Use WebApplicationFactory to host the real API.
- Retain the actual controller and aggregation service.
- Replace external API clients with Moq dependencies.
- Replace the persistence repository with a mock.
- Verify actual HTTP status codes.
- Verify public JSON response contracts.
- Verify readable enum serialization.
- Verify ProblemDetails responses.
- Verify request correlation headers.
- Verify health endpoint behaviour.
- Verify OpenAPI documentation.
- Create isolated test factory instances.
- Dispose test server and HTTP client resources.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Successful unified document search |
| 2 | Correct source identification |
| 3 | Newest-first document sorting |
| 4 | Lowercase VIN normalization |
| 5 | Invalid VIN length |
| 6 | Prohibited VIN character |
| 7 | Unknown vehicle |
| 8 | Sales API failure |
| 9 | Service API failure |
| 10 | Both external APIs fail |
| 11 | External timeout |
| 12 | Persistence failure tolerance |
| 13 | Unexpected application exception |
| 14 | Basic health endpoint |
| 15 | OpenAPI specification |
| 16 | Request correlation header |
| 17 | Unknown API route |
| 18 | Search history interaction |

### Engineering Review

Unit testing verifies isolated business logic.

REST API integration testing verifies multiple
real application components working together
through the ASP.NET Core request pipeline.

WebApplicationFactory enables HTTP request testing
without manually starting the application processes.

ConfigureTestServices replaces selected production
dependencies with controlled test implementations.

The integration tests retain real Application
and API layer behaviour.

The public JSON response is inspected directly
to verify property names, response structure
and enumeration serialization.

Unexpected error handling is tested in a production
environment configuration to verify that sensitive
internal exception details are not returned.

### Test Isolation

Each test receives a separate factory instance,
HTTP client and mock configuration.

This prevents dependency setup and invocation
history from leaking between tests.

The approach introduces some host initialization
overhead but simplifies isolation.

### Verification

- Previously reported passing unit tests: 73.
- New REST integration tests: 18.
- Expected cumulative automated tests: 91.
- Integration test project creation: Pending.
- Application test host startup: Pending.
- Integration test execution: Pending.
- Successful integration tests: Pending.
- Failed integration tests: Pending.
- Combined test execution: Pending.
- Code coverage: Pending measurement.

### Limitations

These tests verify the real ASP.NET Core request
pipeline and Application layer using controlled
external dependencies.

They do not independently verify:

- Actual external HTTP transport.
- Polly retry execution.
- Actual timeout enforcement.
- SQLite database writes.
- EF Core migrations.
- Network-level cancellation.
- Production workload scalability.

Actual SQLite persistence and HTTP resilience
will be verified separately.

### Outcome

A REST API integration test suite was prepared
to verify routing, dependency resolution,
HTTP contracts, error handling, serialization
and application integration behaviour.

Actual execution results will be recorded before
marking this session as verified.


---
---

## Session 15 - SQLite Persistence Integration Testing

### Objective

Verify actual SQLite database persistence,
Entity Framework Core migrations, repository
behaviour and database integrity constraints.

### AI Assistance

ChatGPT assisted with:

- SQLite integration testing strategy.
- Temporary database isolation.
- Test database helper implementation.
- Migration verification.
- Repository integration tests.
- Database constraint testing.
- Duplicate primary key verification.
- Persistence cancellation verification.
- Test resource cleanup.

### Technical Decisions

- Use the actual SQLite database provider.
- Use the actual SearchHistoryRepository.
- Use the actual AppDbContext.
- Apply existing EF Core migrations.
- Create a unique temporary database per test.
- Avoid accessing the application database.
- Disable connection pooling for test databases.
- Use separate write and read DbContext instances.
- Use AsNoTracking for read-only verification.
- Verify database-specific constraint failures.
- Remove temporary database files after testing.

### Test Scenarios

| No. | Scenario |
|---:|---|
| 1 | Database migration execution |
| 2 | Successful search persistence |
| 3 | Partial search persistence |
| 4 | Failed search persistence |
| 5 | Multiple searches for the same VIN |
| 6 | Persistence after reopening database connection |
| 7 | Invalid VIN length constraint |
| 8 | Negative document count constraint |
| 9 | Negative duration constraint |
| 10 | Unsupported search status constraint |
| 11 | Duplicate primary key constraint |
| 12 | Pre-cancelled persistence operation |

### Engineering Review

Repository mocks validate dependency interactions
but cannot independently prove actual persistence.

Real SQLite integration tests verify the actual
database provider, schema migrations and
relational constraints.

Separate DbContext instances are used to ensure
records are retrieved from persistent storage
rather than an existing change tracker.

Temporary database files provide isolation from
application data and other test executions.

Database constraints complement Application
layer validation.

Using a separate DbContext for duplicate primary
key testing ensures the database detects the
duplicate rather than EF Core change tracking.

### Verification

- Previously confirmed unit tests: 73.
- REST API integration test cases: 18.
- REST API integration results: Awaiting recorded output.
- New SQLite integration test cases: 12.
- Expected cumulative automated tests: 103.
- Migration execution: Pending verification.
- Database persistence: Pending verification.
- Database constraints: Pending verification.
- Cancellation behaviour: Pending verification.
- Test database cleanup: Pending verification.
- Code coverage: Pending measurement.

### Limitations

The SQLite tests use isolated local database files.

The tests do not independently verify:

- Production database scalability.
- High-concurrency database writes.
- Distributed database availability.
- Database backup and recovery.
- Cancellation of an already committed transaction.
- Full HTTP-to-database end-to-end integration.

HTTP resilience testing remains a separate activity.

### Outcome

A real database integration test suite was
prepared to verify migrations, repository
implementation, persisted records and
database integrity.

Actual execution results must be recorded
before marking this session as verified.

## 20. Final Quality Criteria

The assessment will be considered ready for
submission when:

- The complete solution builds successfully.
- All required application dependencies resolve.
- Both applications start successfully.
- Both external systems respond correctly.
- Unified document retrieval succeeds.
- Source identification is correct.
- Concurrent execution is verified.
- Partial failure behaviour is verified.
- Total external failure behaviour is verified.
- SQLite search history persistence is verified.
- Automated tests pass.
- Actual performance results are documented.
- Documentation matches implemented behaviour.
- Build, run and test instructions are reproducible.
- AI collaboration evidence is accurate.
- The developer can explain the implementation
  and its technical trade-offs.

---

## Conclusion

Generative AI has supported the requirement analysis,
system design, implementation planning, code
generation and debugging activities of this project.

The incremental development approach provides
visibility over technical decisions, architectural
trade-offs and implementation changes.

The dependency injection issue identified during
REST API integration demonstrates why compilation
alone is not sufficient to validate AI-generated code.

Runtime verification, automated tests and independent
review remain essential parts of the development
process.

This journal will continue to evolve alongside
the implementation and will be finalized using
actual verification results before submission.
