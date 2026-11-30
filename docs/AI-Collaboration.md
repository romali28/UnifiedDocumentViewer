# AI Collaboration Journal

## Project

Keyloop Unified Document Viewer - Scenario D

## Objective

Build a maintainable backend service that retrieves and
consolidates vehicle-related documents from two independent
dealership systems through a unified REST API.

The project demonstrates backend development, system design,
asynchronous programming, external API integration,
reliability engineering and AI-assisted software development.

## AI Collaboration Strategy

Generative AI is used as a development collaborator
throughout the software development lifecycle.

AI assistance includes:

- Requirement analysis
- Architecture planning
- Technology selection
- Code generation
- Code review
- Debugging
- Test case identification
- Technical documentation
- Identification of potential edge cases

The development approach is incremental. Each component
is introduced separately to maintain visibility over
architectural decisions and implementation changes.

AI-generated recommendations are treated as proposals
rather than automatically accepted solutions.

Compilation, code review, automated testing and
integration testing form the verification process.

## AI Tools

### ChatGPT

Used for:

- Understanding assessment requirements.
- Comparing architectural alternatives.
- Generating initial implementation proposals.
- Explaining technical concepts.
- Identifying potential implementation risks.
- Preparing technical documentation.
- Planning verification and testing activities.

### GitHub Copilot

Considered as an optional development and code review
assistant.

Actual usage will be documented if used during
implementation.

## Development Workflow

The AI-assisted development workflow consists of:

1. Understand the business requirement.
2. Identify technical constraints and assumptions.
3. Provide focused instructions to the AI.
4. Review the proposed implementation.
5. Evaluate architectural and business implications.
6. Integrate the selected implementation.
7. Compile and verify the changes.
8. Document verification results.
9. Commit validated changes using Git.

This approach helps maintain technical ownership
and makes implementation decisions traceable.

---

## Session 01 - Requirement Analysis and Project Setup

### Objective

Understand the assessment requirements and establish
the initial project structure.

### AI Assistance

ChatGPT helped compare the four assessment scenarios
and suggested a backend implementation for Scenario D.

The discussions considered:

- Business complexity.
- Implementation scope.
- Technical requirements.
- External API integration.
- Asynchronous programming.
- Testability and maintainability.

### Technical Decisions

- Select Scenario D: Unified Document Viewer.
- Implement the backend service.
- Use ASP.NET Core Web API.
- Target .NET 10.
- Use controller-based REST APIs.
- Adopt a lightweight Clean Architecture approach.
- Use Git for version control.

### Project Structure

The initial solution contains:

- Keyloop.DocumentViewer.Api
- Keyloop.DocumentViewer.Application
- Keyloop.DocumentViewer.Domain
- Keyloop.DocumentViewer.Infrastructure

The structure separates business logic, domain models,
infrastructure implementations and presentation concerns.

### Verification

- Installed .NET SDK verified.
- Installed Git version verified.
- API project creation confirmed.
- Domain, Application and Infrastructure project
  creation confirmed.
- All four initial projects registered in the solution.

### Outcome

The initial development environment and project
structure were established.

---

## Session 02 - System Design

### Objective

Define the architecture, business requirements,
database design and reliability strategy.

### AI Assistance

ChatGPT assisted with:

- Functional requirement identification.
- Architecture and sequence diagrams.
- API contract design.
- Database schema design.
- Technology comparison.
- Reliability and observability planning.
- Identification of ambiguous requirements.

### Technical Decisions

- Use lightweight Clean Architecture.
- Execute external API requests concurrently.
- Persist search history using SQLite.
- Keep external dealership systems as the source
  of truth for vehicle documents.
- Return partial results for individual source failures.
- Return HTTP 503 when both external systems fail.
- Use dependency injection and interface abstractions.
- Avoid unnecessary cloud infrastructure.

### Alternatives Considered

- Single-project architecture.
- Sequential external API calls.
- SQL Server instead of SQLite.
- Permanent local document storage.
- Full frontend implementation.
- Cloud deployment.

The selected approach prioritizes the assessment
requirements while keeping the implementation
easy to execute and maintain.

### Trade-offs Identified

- Layered architecture adds project complexity.
- Live external retrieval depends on source availability.
- Retries may increase response latency.
- SQLite has limitations for high-concurrency workloads.
- Partial results require explicit failure information.

### Verification

- System design documented.
- Architecture and responsibilities defined.
- Business assumptions documented.
- Implementation-level verification pending.
- Performance validation pending.

### Outcome

The system design provides a foundation for
incremental application development.

---

## Session 03 - Domain and Application Contracts

### Objective

Define core business entities, application interfaces,
request and response models and VIN validation.

### AI Assistance

ChatGPT suggested:

- Domain entities.
- Strongly typed enumerations.
- Asynchronous application interfaces.
- Cancellation support.
- Data transfer objects.
- Source-specific operation outcomes.
- VIN normalization and format validation.

### Domain Models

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
- Use interfaces for external API communication.
- Use a focused repository interface for persistence.
- Propagate cancellation tokens.
- Expose read-only document collections.
- Separate domain entities from API response contracts.
- Use required properties and init accessors.
- Derive document counts from the returned collection.
- Derive partial-result information from SearchStatus.
- Normalize VIN values before processing.
- Validate VIN format before calling external systems.

### VIN Validation Rules

- Exactly 17 characters.
- English letters and numeric digits only.
- Exclude the letters I, O and Q.
- Remove leading and trailing whitespace.
- Convert lowercase input to uppercase.
- Reject null or empty values.

VIN checksum validation and manufacturer verification
are outside the current assessment scope.

### Review Considerations

- Required properties do not replace business validation.
- IReadOnlyList does not guarantee complete immutability.
- External API failures must remain distinguishable
  from successful empty responses.
- Raw external error messages must not be exposed
  to API consumers.

### Verification

- Compilation: To be confirmed from local build results.
- VIN validation unit tests: Pending.
- DTO serialization verification: Pending.
- Interface implementation testing: Pending.

### Outcome

Core business models and application contracts
were prepared for document retrieval, aggregation
and search history persistence.

---

## Session 04 - Document Aggregation

### Objective

Implement concurrent document retrieval, aggregation,
source identification and partial failure handling.

### AI Assistance

ChatGPT provided an initial implementation using:

- Constructor dependency injection.
- Task.WhenAll.
- Async and await.
- Delegates and lambda expressions.
- LINQ.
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
- Sort documents by creation timestamp, newest first.
- Use source and document identifier as secondary
  sorting criteria.
- Propagate client cancellation.
- Persist search history through a repository interface.
- Log persistence failures without discarding
  successfully retrieved documents.

### Failure Handling

The aggregation service distinguishes:

- Successful retrieval from both systems.
- Successful retrieval from one system.
- Failure of both external systems.
- Client cancellation.
- Unexpected application failures.

Expected integration failures include:

- HttpRequestException.
- TimeoutException.
- JsonException.
- External operation cancellation caused by a timeout.

Client-request cancellation is propagated instead of
being treated as an ordinary external API failure.

Unexpected programming errors are not silently
converted into partial results.

### Performance Considerations

Concurrent asynchronous execution reduces waiting
time compared with sequential external requests.

Task.Run is not required for asynchronous HTTP operations.

The implementation measures individual source operation
durations and overall search duration.

The duration stored in search history excludes the
database write itself, while the final application
log includes the persistence operation.

### Review Considerations

- Verify that both external requests start before
  either operation is awaited to completion.
- Verify partial and complete failure outcomes.
- Verify successful empty responses.
- Verify cancellation propagation.
- Verify that source information is assigned correctly.
- Verify database failure handling.
- Avoid exposing sensitive identifiers in logs.

### Verification

- Compilation: To be confirmed from local build results.
- Unit testing: Pending.
- Integration testing: Pending.
- Concurrent execution verification: Pending.
- Search history persistence verification: Pending.

### Outcome

The initial aggregation service implementation
was prepared.

Actual external HTTP integration and database
integration will be completed in subsequent stages.

---

## Session 05 - Mock External APIs

### Objective

Simulate the Sales and Service dealership systems
using independent HTTP endpoints.

### AI Assistance

ChatGPT proposed:

- A separate ASP.NET Core mock API project.
- Independent external document contracts.
- Synthetic vehicle document data.
- Separate Sales and Service controllers.
- Configurable response simulation modes.
- Asynchronous response delays.

### Project

Keyloop.DocumentViewer.MockApis

### Components

- ExternalDocument
- MockDocumentStore
- SalesController
- ServiceController

### Technical Decisions

- Host both logical external APIs in one mock application.
- Keep the mock project independent of the main
  application's Domain and Application projects.
- Use separate endpoints for Sales and Service.
- Return synthetic document metadata.
- Use Task.Delay instead of Thread.Sleep.
- Propagate cancellation tokens.
- Support success, empty, failure and timeout modes.

### Mock API Endpoints

Sales:

GET /api/sales/documents/{vin}

Service:

GET /api/service/documents/{vin}

The simulation mode is controlled through an
optional query parameter.

Supported values:

- success
- empty
- failure
- timeout

### Sample Vehicle

VIN: 1HGCM82633A004352

Sales documents:

- Purchase Invoice
- Sales Agreement
- Delivery Receipt

Service documents:

- Service History
- Repair Invoice
- Maintenance Report

All document records are synthetic test data.

### Simulated Response Durations

- Sales API: 800 milliseconds.
- Service API: 1200 milliseconds.
- Timeout mode: 10-second delay.

The theoretical sequential waiting time is
approximately 2000 milliseconds.

The theoretical concurrent waiting time is
approximately 1200 milliseconds.

Actual execution duration includes additional HTTP,
application processing and persistence overhead.

These values represent simulated delays and theoretical
expectations, not measured performance results.

### Trade-offs

Hosting both logical external systems in one process
simplifies local development and assessment execution.

However, it does not provide independent process-level
failure isolation or independent deployment.

Separate external hosts can be introduced in a
production-oriented implementation.

### Verification

- Mock project compilation: Pending confirmation.
- Sales endpoint verification: Pending.
- Service endpoint verification: Pending.
- Empty response verification: Pending.
- Failure simulation verification: Pending.
- Timeout simulation verification: Pending.
- Unknown VIN verification: Pending.
- Concurrent HTTP integration verification: Pending.

Verification results will be updated after the
application has been executed locally.

### Outcome

HTTP-based external system simulators were designed
and implementation code was prepared.

These simulators provide a foundation for testing
actual HTTP communication and failure handling.

---

## AI-Assisted Design Decisions

| Decision | Selected Approach | Reason |
|---|---|---|
| Backend framework | ASP.NET Core | REST API and asynchronous support |
| Architecture | Clean Architecture | Separation and testability |
| Database | SQLite | Simplified local setup |
| Persistence | Search history | Avoid unnecessary document duplication |
| API execution | Task.WhenAll | Concurrent document retrieval |
| Error handling | Independent source outcomes | Preserve partial results |
| Validation | Static VIN validator | Simple and deterministic |
| External integration | HTTP-based mock APIs | Realistic integration testing |
| Logging | ILogger | Structured diagnostic information |
| Deployment | Local development | Simplified assessment execution |

## Verification and Quality Assurance Strategy

The final implementation will be evaluated through:

- Successful solution compilation.
- Application startup verification.
- Automated unit tests.
- Automated integration tests.
- API contract verification.
- VIN validation tests.
- Concurrent execution tests.
- Partial failure tests.
- Total failure tests.
- Cancellation tests.
- Database persistence tests.
- Logging and observability review.
- Source code review.

Verification results must reflect actual execution.

A proposed test case or generated implementation
does not constitute a successful test result.

## Engineering Ownership

AI provides development assistance, architectural
recommendations and implementation proposals.

Technical ownership remains with the developer.

The final solution should be understandable,
maintainable and explainable without relying on
the AI tool during the assessment discussion.

Generated code must be reviewed against the original
requirements and validated before final submission.

## Future Collaboration Sessions

Planned development sessions include:

## Session 06 - Infrastructure HTTP Clients

### Objective

Implement HTTP-based communication with the Sales
and Service dealership systems.

### AI Assistance

ChatGPT proposed typed HTTP clients, strongly typed
configuration, JSON deserialization, external data
validation and dependency injection registration.

### Technical Decisions

- Use IHttpClientFactory for HTTP client management.
- Create independent Sales and Service API clients.
- Externalize endpoint URLs and timeout settings.
- Use the Options Pattern for configuration binding.
- Validate external API configuration during startup.
- Propagate cancellation tokens.
- Validate external document data before mapping.
- Assign document sources internally.
- Distinguish invalid responses from valid empty results.
- Avoid default HTTP client logs containing vehicle
  identifiers.

### Review Considerations

- Verify successful HTTP responses are deserialized.
- Verify external document data is mapped correctly.
- Verify source information is assigned correctly.
- Verify unexpected VIN values are rejected.
- Verify unsuccessful HTTP responses are handled.
- Verify request timeouts and cancellation.
- Verify configuration validation during startup.
- Review framework logging for VIN exposure.

### Trade-offs

Separate typed HTTP clients support independent
external integrations but currently contain some
duplicated retrieval and mapping logic.

Shared behaviour may be extracted if the external
integration requirements grow.

The initial timeout implementation uses
HttpClient.Timeout.

Retry policies and the overall search execution
budget remain pending.

### Verification

- Compilation: Pending confirmation.
- HTTP client integration: Pending.
- Timeout verification: Pending.
- Configuration validation: Pending.
- Automated testing: Pending.

### Outcome

Typed external HTTP client implementations and
configuration were prepared for integration with
the document aggregation service.


- Session 07: SQLite and EF Core integration.
- Session 08: REST API and dependency injection.
- Session 09: Resilience and observability.
- Session 10: Unit testing.
- Session 11: Integration testing and performance validation.
- Session 12: Final code review and documentation.

Each completed session will document:

- Objective.
- AI assistance.
- Technical decisions.
- Alternatives considered.
- Corrections or improvements.
- Verification results.
- Final outcome.

## Final Assessment Status

The project is currently in incremental development.

Full application integration, automated testing,
performance verification and final submission
preparation are pending.

This journal will be updated as implementation
and verification progress.