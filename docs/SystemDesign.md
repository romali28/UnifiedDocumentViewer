# Keyloop Unified Document Viewer

## 1. Project Overview

Scenario D - Unified Document Viewer

The objective is to provide a single interface for retrieving
vehicle-related documents from two independent dealership
systems: the Sales System and the Service System.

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

### Proposed Technical Decisions

- Use lightweight Clean Architecture.
- Execute external API requests concurrently.
- Persist search history in SQLite.
- Return partial results for individual source failures.
- Use dependency injection and interface abstractions.
- Avoid unnecessary cloud infrastructure.

### Trade-offs Identified

- Layered architecture adds project complexity.
- Live external retrieval depends on source availability.
- Retries may increase response latency.
- SQLite has limitations for high-concurrency workloads.
- Returning partial results requires explicit source
  failure information.

### Verification Status

The system design has been drafted.

Implementation-level verification, automated testing
and performance validation are pending.

### Outcome

The proposed system design provides a foundation
for incremental application development.


## Session 03 - Domain and Application Contracts

### Objective
Define core business entities and application interfaces.

### AI Assistance
ChatGPT suggested domain models, strongly typed enums,
asynchronous interfaces and cancellation support.

### Design Decisions
- Keep Domain independent of external frameworks.
- Use interfaces for external API communication.
- Use a focused repository interface for persistence.
- Propagate cancellation tokens.
- Expose read-only document collections.

### Verification
Pending compilation and implementation review.

### Outcome
Established contracts for document retrieval
and search history persistence.
## Session 04 - Document Aggregation

### Objective

Implement concurrent document retrieval,
aggregation and partial failure handling.

### AI Assistance

ChatGPT provided an initial implementation using
Task.WhenAll, constructor dependency injection,
LINQ, delegates and structured logging.

### Technical Decisions

- Initiate both external requests before awaiting.
- Handle expected integration failures independently.
- Preserve successful results during partial failures.
- Map domain entities into response DTOs.
- Sort documents by creation timestamp.
- Propagate client cancellation.
- Persist search history through a repository interface.

### Verification

Compilation: Pending confirmation.
Unit testing: Pending.
Integration testing: Pending.
Concurrent execution verification: Pending.

### Review Considerations

- Ensure client cancellation is not treated as
  an external API failure.
- Verify both external requests execute concurrently.
- Verify partial and complete failure outcomes.
- Ensure sensitive identifiers are not logged.
- Verify database failures are handled appropriately.

### Outcome

Initial document aggregation implementation drafted.

## 5. Assumptions

- VINs follow a 17-character format and exclude I, O and Q.
- Both dealership systems provide REST APIs.
- External systems return document metadata.
- Document identifiers are unique within their source system.
- Duplicate identifiers across sources are permitted.
- Partial results are returned when one external system fails.
- A service-unavailable response is returned when both fail.
- Search history is persisted to satisfy the backend
  database requirement.
- External document systems remain the source of truth.
- Only synthetic vehicle and document data will be used.

## 6. API Contract

GET /api/vehicles/{vin}/documents

### Response Status Codes

- 200: Successful or explicitly identified partial response.
- 400: Invalid VIN.
- 503: Both external services are unavailable.
- 500: Unexpected internal server error.

## 7. Technology Selection and Justification

### 7.1 Backend Framework

ASP.NET Core Web API with .NET 10 LTS is selected
for its performance, long-term support, asynchronous
programming capabilities and built-in dependency injection.

Controller-based APIs provide a clear structure for
endpoint management, request validation and HTTP responses.

### 7.2 Programming Language

C# provides strong typing, object-oriented programming,
asynchronous operations and mature testing support.

### 7.3 Architecture

A lightweight Clean Architecture approach separates
domain models, business logic, external integrations
and presentation concerns.

The additional project structure is justified by the
need to independently test and replace external
dealership integrations.

### 7.4 Database and Persistence

SQLite provides persistent storage without requiring
a separate database server.

Entity Framework Core provides entity mapping,
schema migrations and asynchronous database operations.

PostgreSQL or SQL Server could be considered for
production workloads with higher concurrency.

### 7.5 External API Communication

IHttpClientFactory manages HTTP client creation and
underlying handler lifetimes.

Task.WhenAll coordinates concurrent asynchronous
requests to the Sales and Service systems.

### 7.6 Observability

ILogger provides structured application logging.

System.Diagnostics provides instrumentation for
metrics, tracing and execution duration measurement.

External monitoring platforms can be integrated
when required.

### 7.7 Testing

xUnit is selected for automated unit and integration
testing.

Moq is used where appropriate to isolate dependencies
and validate application behaviour independently of
external systems.

### 7.8 API Documentation

OpenAPI documents the REST API contract and supports
independent API testing.

HTTP request examples will provide a lightweight
client-side test harness.

### 7.9 Version Control

Git and GitHub provide source control, development
history and a repository for assessment submission.

### 7.10 AI-Assisted Development

ChatGPT is used as an AI development collaborator
for requirement analysis, architectural planning
and implementation guidance.

AI-generated recommendations are treated as proposals
that require technical review and validation.

### 7.11 Alternatives and Trade-offs

| Selected | Alternative | Justification |
|---|---|---|
| Controllers | Minimal APIs | Organized endpoint responsibilities |
| SQLite | SQL Server | Simplified local setup |
| Clean Architecture | Single project | Separation and testability |
| REST | GraphQL | Sufficient for VIN-based retrieval |
| Task.WhenAll | Sequential requests | Reduced integration latency |
| ILogger | Serilog | Built-in logging is sufficient |
| Live retrieval | Local document caching | Avoid stale external data |
| Local deployment | Cloud deployment | Simplified assessment execution |

Technology choices prioritize correctness,
maintainability, testability and ease of execution
without introducing unnecessary complexity.


## 8. Architecture

### 8.1 Architectural Approach

The application follows a lightweight Clean Architecture
approach to separate business logic from infrastructure
and presentation concerns.

This allows external integrations and persistence
implementations to evolve independently without
requiring changes to the core business logic.

### 8.2 Architecture Diagram

```mermaid
flowchart TD
    Client["Client / HTTP Test Harness"]
    API["ASP.NET Core Web API"]
    App["Document Aggregation Service"]
    SalesClient["Sales API Client"]
    ServiceClient["Service API Client"]
    Repo["Search History Repository"]
    Sales["Mock Sales API"]
    Service["Mock Service API"]
    DB[("SQLite Database")]

    Client --> API
    API --> App
    App --> SalesClient
    App --> ServiceClient
    App --> Repo
    SalesClient --> Sales
    ServiceClient --> Service
    Repo --> DB
```

### 8.3 Component Responsibilities

#### API Layer

- Exposes REST endpoints.
- Accepts and validates VIN requests.
- Delegates business operations to the Application layer.
- Maps application outcomes to HTTP responses.

#### Application Layer

- Contains document aggregation logic.
- Defines external API and persistence interfaces.
- Coordinates concurrent asynchronous API calls.
- Handles complete and partial search results.

#### Domain Layer

- Contains core business entities.
- Represents vehicle documents and document sources.
- Remains independent of external frameworks
  and infrastructure implementations.

#### Infrastructure Layer

- Implements external API client interfaces.
- Uses HttpClientFactory for HTTP communication.
- Implements SQLite persistence using EF Core.
- Maps external responses into domain entities.

#### Mock External APIs

- Simulate independent Sales and Service systems.
- Return synthetic document metadata.
- Support success, empty response and failure scenarios.

### 8.4 Request Flow

```mermaid
sequenceDiagram
    participant C as Client
    participant A as API
    participant D as Aggregation Service
    participant S as Sales API
    participant V as Service API
    participant DB as SQLite

    C->>A: Search by VIN
    A->>A: Validate VIN
    A->>D: Retrieve documents

    par Sales request
        D->>S: Get Sales documents
        S-->>D: Sales response
    and Service request
        D->>V: Get Service documents
        V-->>D: Service response
    end

    D->>D: Aggregate results
    D->>DB: Persist search history
    DB-->>D: Persistence result
    D-->>A: Aggregated response
    A-->>C: HTTP response
```

### 8.5 Dependency Management

The project dependencies are:

- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- API depends on Application and Infrastructure.
- Domain has no project dependencies.

Dependency Injection is used to register concrete
implementations at the API composition root.

The Application layer depends on interfaces rather
than concrete infrastructure implementations.

This supports the Dependency Inversion Principle
and simplifies automated testing.

### 8.6 Concurrent API Execution

Both external API requests are initiated independently
before awaiting their completion using Task.WhenAll.

This reduces overall waiting time compared with
sequential API execution.

Each external API operation will handle expected
integration failures independently, allowing the
aggregation service to distinguish complete results,
partial results and total integration failures.

Cancellation will be propagated to external operations.

### 8.7 Architecture Trade-offs

Clean Architecture introduces additional projects and
interfaces compared with a single-project application.

However, the separation improves testability and makes
external integrations easier to replace.

The solution intentionally avoids unnecessary distributed
infrastructure, message brokers and microservices to keep
the implementation appropriate for the assessment scope.


## 9. Database and Entity Design

### 9.1 Persistence Strategy

SQLite is used as the persistent database for the application.

External dealership systems remain the source of truth
for vehicle documents. Document metadata is retrieved
during each search and returned to the client without
permanently duplicating external documents.

The application persists search history to support
auditing, troubleshooting and performance analysis.

Entity Framework Core is used for database access,
entity mapping and schema migrations.

### 9.2 Domain Entities

#### VehicleDocument

Represents document metadata retrieved from an
external dealership system.

| Property | Data Type | Description |
|---|---|---|
| Id | string | External document identifier |
| Vin | string | Vehicle identification number |
| Name | string | Document name |
| Source | DocumentSource | Originating system |
| CreatedAt | DateTimeOffset | Document creation timestamp |

VehicleDocument is not persisted in the local database.

Document identifiers are considered unique within
their respective source systems.

#### DocumentSource

Enumeration representing the document origin:

- Sales = 1
- Service = 2

#### SearchHistory

Represents a completed document search attempt.

| Property | Data Type | Description |
|---|---|---|
| Id | Guid | Unique search identifier |
| Vin | string | Normalized vehicle identification number |
| SearchedAt | DateTimeOffset | Search initiation timestamp |
| TotalDocuments | int | Number of retrieved documents |
| Status | SearchStatus | Overall search outcome |
| SalesSucceeded | bool | Sales API outcome |
| ServiceSucceeded | bool | Service API outcome |
| DurationMs | long | Search execution duration |

#### SearchStatus

Enumeration representing the overall search outcome:

- Success = 1
- PartialSuccess = 2
- Failed = 3

### 9.3 Entity Diagram

```mermaid
classDiagram
    class VehicleDocument {
        +string Id
        +string Vin
        +string Name
        +DocumentSource Source
        +DateTimeOffset CreatedAt
    }

    class DocumentSource {
        <<enumeration>>
        Sales
        Service
    }

    class SearchHistory {
        +Guid Id
        +string Vin
        +DateTimeOffset SearchedAt
        +int TotalDocuments
        +SearchStatus Status
        +bool SalesSucceeded
        +bool ServiceSucceeded
        +long DurationMs
    }

    class SearchStatus {
        <<enumeration>>
        Success
        PartialSuccess
        Failed
    }

    VehicleDocument --> DocumentSource
    SearchHistory --> SearchStatus
```

### 9.4 Database Schema

Table: SearchHistories

- Id: Primary key.
- Vin: Required, maximum length of 17 characters.
- SearchedAt: Required UTC timestamp.
- TotalDocuments: Required non-negative integer.
- Status: Required search outcome.
- SalesSucceeded: Required boolean.
- ServiceSucceeded: Required boolean.
- DurationMs: Required non-negative integer.

An index will be created on Vin to support efficient
search history queries.

There are no foreign key relationships because vehicle
documents are maintained by external systems.

### 9.5 Repository Design

The Application layer defines ISearchHistoryRepository.

The Infrastructure layer implements this interface
using Entity Framework Core and AppDbContext.

This keeps the core application logic independent
of the database implementation.

### 9.6 Data Consistency

- VIN values are normalized before processing.
- Timestamps are recorded in UTC.
- Completed successful, partial and failed searches
  are persisted.
- Invalid VIN requests are rejected before persistence.
- External documents are not permanently duplicated.
- Search history is written once per completed search.

### 9.7 Database Failure Handling

Search history persistence failures will be logged.

Since search history is supporting audit information
rather than the primary document retrieval operation,
a database failure will not invalidate otherwise
successful document retrieval.

Persistence failures will be monitored separately.

### 9.8 Scalability Considerations

SQLite is appropriate for the assessment and
lightweight local deployment.

For a production environment with higher concurrency
and multiple application instances, a server-based
database such as PostgreSQL or Azure SQL Database
could be considered.

The repository abstraction allows persistence
implementations to evolve with limited changes
to the Application layer.

Production deployment would also require appropriate
access controls, retention policies and protection
of stored vehicle identifiers.


## 10. Observability

### 10.1 Observability Strategy

The application uses logging, metrics and distributed
tracing to provide visibility into request processing,
external system behaviour and application reliability.

### 10.2 Structured Logging

ASP.NET Core ILogger is used for structured logging.

The application records:

- Search initiation and completion.
- External API request outcomes.
- External API execution duration.
- Partial and failed search outcomes.
- Database persistence failures.
- Unexpected application exceptions.

Appropriate logging levels are used to distinguish
normal operations, warnings and errors.

Sensitive document content and full vehicle identifiers
will not be included in application logs.

### 10.3 Distributed Tracing

The application uses .NET Activity infrastructure
and W3C trace context propagation.

A shared trace identifier allows related operations
to be correlated across application components.

Individual operations can have separate span identifiers.

Trace identifiers will be included in structured logs
where appropriate.

OpenTelemetry-compatible instrumentation will support
future integration with monitoring platforms such as
Azure Application Insights.

### 10.4 Metrics

The application will track:

- Total search requests.
- Successful search count.
- Partial search count.
- Failed search count.
- External API execution duration.
- Overall search execution duration.
- Database persistence failure count.

Metrics will use bounded labels such as source and
search outcome.

Vehicle identifiers will not be used as metric labels.

### 10.5 Health Monitoring

A lightweight application health endpoint will be
provided to support basic availability monitoring.

Production deployments may introduce separate
liveness and readiness health checks.

Monitoring should distinguish application availability
from external dealership system availability.

## 11. Scalability and Reliability

### 11.1 Asynchronous Processing

External API requests are initiated concurrently
and coordinated using Task.WhenAll.

Asynchronous I/O avoids unnecessarily blocking
request-processing threads while waiting for
external system responses.

Task.Run is not required for asynchronous HTTP
operations.

### 11.2 Timeout Strategy

Each external API attempt has an initial timeout
of three seconds.

The overall search operation has a target execution
budget of eight seconds.

These values are initial design assumptions and
may be adjusted following performance testing.

Timeout configuration will be externalized where
appropriate.

### 11.3 Retry Strategy

A maximum of one retry is permitted for eligible
transient external API failures.

Examples include:

- Temporary network failures.
- Transient server errors.
- Eligible timeout failures.

Retries use a short delay with jitter and must
respect the overall operation budget.

Client cancellation and permanent client errors
will not be retried.

Retries are appropriate because external document
retrieval uses read-only HTTP GET operations.

### 11.4 Partial Failure Handling

Each external API operation produces an independent
outcome.

When both systems succeed, the application returns
the complete consolidated document list.

When only one system succeeds, the application
returns available documents and explicitly identifies
the failed source.

When both systems fail, the application returns
HTTP 503 Service Unavailable.

### 11.5 Cancellation

CancellationToken is propagated from the incoming
HTTP request to application services, external HTTP
operations and database operations.

Client cancellation stops unnecessary processing
and is not treated as an ordinary external system
failure.

### 11.6 Database Reliability

Search history persistence failures are logged
and monitored separately.

A persistence failure does not invalidate otherwise
successful document retrieval.

If mandatory audit persistence becomes a business
or compliance requirement, this behaviour must
be reconsidered.

### 11.7 Scalability

The application is designed around stateless request
processing and asynchronous external integrations.

IHttpClientFactory manages HTTP client creation
and underlying connection lifetimes.

Dependency injection manages application component
lifetimes.

SQLite provides lightweight persistence for the
assessment.

A server-based database such as PostgreSQL or Azure
SQL Database would be evaluated before deploying
multiple application instances.

### 11.8 Security Considerations

- Validate and normalize incoming VIN values.
- Use synthetic data during development and testing.
- Avoid logging sensitive document content.
- Externalize environment-specific configuration.
- Do not commit credentials or secrets to Git.
- Use HTTPS and appropriate authentication and
  authorization in a production deployment.

### 11.9 Future Enhancements

Potential production enhancements include:

- Circuit breaker policies.
- Rate limiting.
- Distributed caching where appropriate.
- OpenTelemetry exporters.
- Centralized monitoring and alerting.
- Authentication and role-based authorization.
- Containerized deployment.
- Automated CI/CD pipelines.

These enhancements are not required for the initial
assessment implementation.


## 11. Scalability and Reliability

To be completed.

## 12. AI Collaboration in System Design

### 12.1 Objective

Generative AI was used as a collaborator during the
system design phase to explore architectural options,
understand requirements and identify engineering
considerations.

### 12.2 Requirement Analysis

ChatGPT assisted in analysing the four assessment
scenarios and comparing their technical requirements.

Scenario D was selected because it provides an
opportunity to demonstrate backend development,
external API integration, asynchronous programming
and reliability engineering.

### 12.3 Architecture Exploration

AI assisted in proposing a layered architecture
with separate API, Application, Domain and
Infrastructure projects.

The proposed architecture was considered alongside
simpler single-project alternatives.

### 12.4 Design Decisions

AI-assisted design discussions covered:

- REST API contract design.
- Concurrent external API execution.
- Domain entity modelling.
- Persistent database requirements.
- Partial failure handling.
- Timeout and retry strategies.
- Logging, metrics and tracing.
- Testing and maintainability.

The selected approach aims to balance engineering
quality with the limited scope of the assessment.

### 12.5 Assumptions and Ambiguities

The assessment does not prescribe detailed behaviour
for external system failures or local persistence.

The proposed solution documents assumptions for:

- Returning partial results when one source fails.
- Returning HTTP 503 when both sources fail.
- Persisting search history instead of duplicating
  external document metadata.
- Validating VINs before initiating external requests.
- Using synthetic data for external integrations.

### 12.6 Verification Strategy

AI-generated design recommendations will be validated
during implementation through:

- Requirement traceability.
- Code review.
- Compilation and dependency verification.
- Unit testing.
- Integration testing.
- External failure simulation.
- Concurrent execution verification.
- Database persistence verification.

### 12.7 Ownership and Accountability

AI is used to support engineering work rather than
replace technical judgement.

Generated code and recommendations will be reviewed,
refined and validated before being accepted.

The final implementation must be explainable and
maintainable without relying on the AI tool.

### 12.8 Collaboration Evidence

A separate AI-Collaboration.md journal records
development objectives, AI assistance, technical
decisions, corrections and verification outcomes.

The README will contain a summary of the completed
AI collaboration and verification process.

