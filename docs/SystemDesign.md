# Keyloop Unified Document Viewer

## System Design Document

| Property | Description |
|---|---|
| Project | Keyloop Unified Document Viewer |
| Assessment Scenario | Scenario D |
| Business Domain | Operate |
| Implementation | Backend Service |
| Programming Language | C# |
| Framework | ASP.NET Core Web API |
| Runtime | .NET 10 |
| Architecture | Lightweight Clean Architecture |
| Database | SQLite |
| ORM | Entity Framework Core |
| HTTP Resilience | Microsoft HTTP Resilience and Polly |
| Testing | xUnit, Moq and WebApplicationFactory |
| Code Coverage | Coverlet |
| Current Stage | Step 5.6.2 |
| Document Status | In Progress |

---

## 1. Project Overview

### 1.1 Business Context

Automotive dealerships use different applications
to manage vehicle sales, service operations
and related documents.

Vehicle documents may be distributed across
multiple dealership systems.

Employees may need to access several applications
to retrieve information associated with a
single vehicle.

This fragmented workflow creates additional
operational effort.

### 1.2 Problem Statement

Dealership employees require a unified mechanism
to retrieve vehicle-related documents without
independently accessing multiple systems.

The proposed solution retrieves documents from
the Sales System and Service System using a
Vehicle Identification Number (VIN).

The retrieved documents are consolidated into
one response with explicit source identification.

### 1.3 Project Objective

Build a maintainable, reliable and testable
backend service that:

- Accepts a VIN.
- Validates and normalizes input.
- Retrieves documents from two external systems.
- Initiates external requests concurrently.
- Consolidates the retrieved documents.
- Identifies document sources.
- Handles partial external failures.
- Persists search history.
- Supports cancellation.
- Provides observability.
- Includes automated verification.
- Demonstrates responsible AI-assisted engineering.

---

## 2. Scope

### 2.1 Selected Scenario

Scenario D - Unified Document Viewer.

Business domain: Operate.

The backend service is selected as the primary
implementation layer.

### 2.2 In Scope

- Controller-based REST API.
- VIN-based document search.
- VIN validation and normalization.
- Mock Sales System API.
- Mock Service System API.
- Concurrent external HTTP retrieval.
- Document aggregation.
- Document source identification.
- Document sorting.
- Partial failure handling.
- Total failure handling.
- Persistent search history.
- SQLite.
- EF Core migrations.
- Typed HTTP clients.
- Dependency injection.
- Configurable retries.
- Configurable timeouts.
- Cancellation propagation.
- Structured logging.
- Application metrics.
- Tracing instrumentation.
- Request correlation.
- Basic application health endpoint.
- OpenAPI contract.
- HTTP request test harness.
- Unit testing.
- REST API integration testing.
- SQLite integration testing.
- HTTP resilience integration testing.
- Technical documentation.

### 2.3 Out of Scope

- Full production frontend.
- Real dealership system integration.
- Real customer document content.
- Document binary storage.
- PDF document rendering.
- Document upload and deletion.
- Production authentication.
- Role-based authorization.
- Production cloud deployment.
- Distributed caching.
- Message brokers.
- Distributed database infrastructure.
- VIN checksum verification.
- VIN manufacturer identification.
- Actual vehicle existence verification.
- Production disaster recovery infrastructure.
- Formal production load testing.

These capabilities may be considered during
future development phases.

---

## 3. Functional Requirements

| ID | Requirement | Description |
|---|---|---|
| FR-01 | Unified search | Expose a VIN-based search endpoint |
| FR-02 | VIN validation | Reject invalid VIN formats |
| FR-03 | VIN normalization | Trim and uppercase VIN input |
| FR-04 | Sales integration | Retrieve Sales documents |
| FR-05 | Service integration | Retrieve Service documents |
| FR-06 | Concurrent retrieval | Start independent external operations concurrently |
| FR-07 | Aggregation | Consolidate successfully retrieved documents |
| FR-08 | Source identification | Identify the originating dealership system |
| FR-09 | Sorting | Return documents newest first |
| FR-10 | Partial failure | Preserve documents from successful sources |
| FR-11 | Total failure | Return HTTP 503 when both sources fail |
| FR-12 | Empty results | Return successful empty document collections |
| FR-13 | Persistence | Persist completed valid search attempts |
| FR-14 | Persistence tolerance | Preserve documents if history persistence fails |
| FR-15 | API documentation | Provide OpenAPI and HTTP request examples |
| FR-16 | Health monitoring | Expose basic application health information |
| FR-17 | Cancellation | Propagate request cancellation |
| FR-18 | Resilience | Retry eligible transient HTTP failures |
| FR-19 | Correlation | Provide request trace identifiers |

### 3.1 Unified Document Search

The application exposes a single endpoint accepting
a VIN.

The response contains the consolidated document
collection and overall search outcome.

### 3.2 Document Sorting

Documents are sorted by:

1. CreatedAt descending.
2. Source ascending.
3. Id ascending.

Secondary sorting provides deterministic ordering
for documents with equal timestamps.

### 3.3 Partial Failure

If one external system fails, successfully
retrieved documents from the other system
remain available.

The response explicitly identifies the failed
source.

### 3.4 Total Failure

If both external sources fail, the API
returns HTTP 503 Service Unavailable.

### 3.5 Persistence

Completed valid searches attempt to persist
search history.

The history includes:

- Normalized VIN.
- Search timestamp.
- Document count.
- Search status.
- Sales outcome.
- Service outcome.
- Execution duration.

Persistence failures are tolerated because
search history is supporting operational data.

---

## 4. Non-Functional Requirements

### 4.1 Performance

- Execute independent external requests concurrently.
- Use asynchronous HTTP operations.
- Avoid unnecessary thread blocking.
- Avoid unnecessary document duplication.
- Record external operation durations.
- Record overall search durations.
- Bound retries and HTTP pipeline timeouts.

The default three-second attempt timeout and
eight-second total resilience pipeline timeout
apply independently to each external source.

These values are not a guaranteed end-to-end
controller response deadline.

### 4.2 Reliability

- Isolate expected failures per external source.
- Preserve available documents during partial failures.
- Retry eligible transient failures.
- Bound retry attempts.
- Propagate caller cancellation.
- Handle supporting persistence failures independently.

### 4.3 Maintainability

- Separate business logic from infrastructure.
- Use clearly defined component responsibilities.
- Apply dependency inversion.
- Use externalized configuration.
- Keep implementation readable.
- Avoid unnecessary architectural complexity.

### 4.4 Scalability

- Use stateless request processing.
- Use asynchronous external integrations.
- Manage HTTP handler lifetimes.
- Support future horizontal scaling.
- Evaluate database scalability before production.

### 4.5 Testability

- Define interfaces for external dependencies.
- Support isolated unit tests.
- Support controlled failure simulation.
- Verify actual API response contracts.
- Verify real relational database behaviour.
- Verify actual HTTP resilience policy execution.

### 4.6 Observability

- Record structured logs.
- Record search metrics.
- Record external failure metrics.
- Record persistence failure metrics.
- Provide request correlation.
- Define custom tracing activities.
- Expose basic application health information.

### 4.7 Security

- Validate incoming identifiers.
- Validate external response metadata.
- Use synthetic assessment data.
- Avoid unnecessary sensitive logging.
- Keep credentials outside source control.
- Externalize environment configuration.
- Evaluate authentication and authorization
  before production deployment.

### 4.8 Portability

The application runs locally using:

- .NET 10 SDK.
- SQLite.
- Standard NuGet dependencies.

A separate database server and paid cloud
subscription are not required.

---

## 5. Assumptions and Business Rules

### 5.1 VIN Format

A valid normalized VIN contains exactly
17 permitted alphanumeric characters.

The following letters are excluded:

- I.
- O.
- Q.

Lowercase input is normalized to uppercase.

Surrounding whitespace is removed.

Internal invalid characters are not silently removed.

The application validates VIN format only.

### 5.2 External Systems

The Sales and Service systems expose REST APIs.

The mocked external systems return document
metadata rather than binary document content.

### 5.3 Document Identity

Document identifiers are assumed to be unique
within their originating system.

Identifiers are not globally unique.

The logical document identity consists of:

- Document source.
- External document ID.

Documents sharing an ID across different sources
are retained.

### 5.4 Source of Truth

External dealership systems remain the source
of truth for vehicle documents.

The local application does not permanently
duplicate external document metadata.

### 5.5 Partial Results

A partial business result is returned with
HTTP 200 and explicit failed-source information.

HTTP 206 is not used because it represents
HTTP partial-content semantics rather than
this business outcome.

### 5.6 Successful Empty Results

An empty external collection is a successful
source outcome.

An unknown vehicle may therefore return
HTTP 200 with zero documents.

### 5.7 Supporting Persistence

Search history satisfies the persistent
database requirement.

History persistence is not assumed to be
mandatory compliance audit storage.

The application preserves retrieved documents
when a supporting history write fails.

### 5.8 Mock Deployment

The main API and MockApis run as separate
application processes.

Both logical dealership mock systems are
hosted within the same MockApis process.

### 5.9 Client Implementation

The assessment implements the backend.

Client-side interaction is demonstrated through:

- HTTP request examples.
- OpenAPI.
- Browser requests.
- cURL.

A dedicated graphical frontend is not required
for the selected implementation layer.

---

## 6. REST API Contract

### 6.1 Unified Search Endpoint

Method:

GET

Endpoint:

/api/vehicles/{vin}/documents

Base URL:

http://localhost:5100

Example:

GET /api/vehicles/1HGCM82633A004352/documents

### 6.2 Request Parameters

| Parameter | Type | Required |
|---|---|---|
| vin | string | Yes |

### 6.3 Response Model

| Property | Type | Description |
|---|---|---|
| vin | string | Normalized VIN |
| status | string | Overall search outcome |
| totalDocuments | integer | Retrieved document count |
| isPartialResult | boolean | Indicates partial success |
| failedSources | array | Failed external systems |
| documents | array | Consolidated documents |

### 6.4 Document Model

| Property | Type | Description |
|---|---|---|
| id | string | External document identifier |
| name | string | Document name |
| source | string | Originating system |
| createdAt | datetime | Document creation timestamp |

### 6.5 Successful Response

HTTP 200 OK

Illustrative shortened dataset:

```json
{
  "vin": "1HGCM82633A004352",
  "status": "Success",
  "totalDocuments": 2,
  "isPartialResult": false,
  "failedSources": [],
  "documents": [
    {
      "id": "SER-001",
      "name": "Service History",
      "source": "Service",
      "createdAt": "2025-06-20T00:00:00+00:00"
    },
    {
      "id": "SAL-001",
      "name": "Purchase Invoice",
      "source": "Sales",
      "createdAt": "2025-01-12T00:00:00+00:00"
    }
  ]
}
```

### 6.6 Partial Success Response

HTTP 200 OK

```json
{
  "vin": "1HGCM82633A004352",
  "status": "PartialSuccess",
  "totalDocuments": 1,
  "isPartialResult": true,
  "failedSources": [
    "Sales"
  ],
  "documents": [
    {
      "id": "SER-001",
      "name": "Service History",
      "source": "Service",
      "createdAt": "2025-06-20T00:00:00+00:00"
    }
  ]
}
```

### 6.7 Total Failure Response

HTTP 503 Service Unavailable

```json
{
  "vin": "1HGCM82633A004352",
  "status": "Failed",
  "totalDocuments": 0,
  "isPartialResult": false,
  "failedSources": [
    "Sales",
    "Service"
  ],
  "documents": []
}
```

### 6.8 Empty Successful Response

HTTP 200 OK

```json
{
  "vin": "1HGCM82633A004353",
  "status": "Success",
  "totalDocuments": 0,
  "isPartialResult": false,
  "failedSources": [],
  "documents": []
}
```

### 6.9 Invalid VIN Response

HTTP 400 Bad Request

Illustrative ProblemDetails response:

```json
{
  "title": "Invalid VIN",
  "status": 400,
  "detail": "VIN must contain exactly 17 permitted alphanumeric characters and must not contain I, O or Q."
}
```

Additional ProblemDetails properties may
be provided by ASP.NET Core.

### 6.10 HTTP Status Mapping

| Outcome | HTTP Status |
|---|---|
| Complete success | 200 OK |
| Partial success | 200 OK |
| Successful empty result | 200 OK |
| Invalid VIN | 400 Bad Request |
| Unknown route | 404 Not Found |
| Both sources fail | 503 Service Unavailable |
| Unexpected internal error | 500 Internal Server Error |

### 6.11 Health Endpoint

GET /health

Provides a basic application availability check.

It does not currently verify external API
or database readiness.

### 6.12 OpenAPI Endpoint

GET /openapi/v1.json

Available in the Development environment.

### 6.13 Request Correlation

Response header:

X-Trace-Id

Supports correlation between responses and
application diagnostic information.

---

## 7. Technology Selection and Justification

### 7.1 ASP.NET Core Web API

Selected for:

- REST API support.
- Middleware.
- Dependency injection.
- Asynchronous request processing.
- Configuration management.
- Structured logging.
- Integration testing support.

### 7.2 C# and .NET 10

Selected for:

- Strong typing.
- Asynchronous programming.
- LINQ.
- Exception handling.
- Mature development ecosystem.
- Automated testing support.

### 7.3 Lightweight Clean Architecture

Separates:

- Domain entities.
- Business logic.
- HTTP presentation.
- External integrations.
- Persistence.

Supports independent testing and replacement
of Infrastructure components.

### 7.4 SQLite

Selected because it provides persistent local
storage without requiring a separate database server.

Suitable for the assessment's local deployment.

Production scalability requirements may justify
a server-based relational database.

### 7.5 Entity Framework Core

Provides:

- Entity mapping.
- Database migrations.
- Fluent API configuration.
- Query support.
- Repository implementation.

SQLite has limitations regarding true asynchronous
database I/O.

This is accepted for the assessment.

### 7.6 IHttpClientFactory

Manages typed HTTP clients and underlying
handler lifetimes.

Separate typed clients encapsulate source-specific
external integration behaviour.

### 7.7 Task.WhenAll

Coordinates independently initiated asynchronous
external operations.

Reduces unnecessary sequential waiting.

Task.Run is not required for asynchronous HTTP I/O.

### 7.8 Polly and Microsoft HTTP Resilience

Provide:

- Retry strategies.
- Per-attempt timeouts.
- Total pipeline timeouts.
- Exponential backoff.
- Jitter.
- Retry-After support.

The application uses a focused resilience
pipeline rather than every available strategy.

### 7.9 Observability

Built-in .NET capabilities:

- ILogger.
- JSON console logging.
- Stopwatch.
- System.Diagnostics.Metrics.
- ActivitySource.
- ASP.NET Core request tracing.

Local diagnostic tools:

- dotnet-counters.
- dotnet-trace.

### 7.10 Testing

| Technology | Purpose |
|---|---|
| xUnit | Automated test execution |
| Moq | Dependency mocking |
| WebApplicationFactory | REST API integration |
| SQLite | Real database integration |
| HttpMessageHandler | Controlled HTTP transport |
| TaskCompletionSource | Controlled asynchronous operations |
| Coverlet | Code coverage collection |
| ReportGenerator | Planned combined HTML coverage |

### 7.11 API Documentation

OpenAPI provides a machine-readable REST contract.

HTTP examples provide a lightweight test harness.

### 7.12 Version Control

Git and GitHub provide source control,
incremental development history and
assessment repository submission.

### 7.13 AI-Assisted Development

ChatGPT supports:

- Architectural exploration.
- Implementation guidance.
- Debugging.
- Test design.
- Documentation.

AI-generated suggestions require review
and actual execution verification.

### 7.14 Alternatives and Trade-offs

| Selected | Alternative | Reason |
|---|---|---|
| Controllers | Minimal APIs | Explicit endpoint structure |
| Clean Architecture | Single project | Independent testability |
| SQLite | SQL Server | Simplified local setup |
| REST | GraphQL | Sufficient for VIN search |
| Concurrent retrieval | Sequential retrieval | Reduced external waiting |
| Typed HTTP clients | Direct HttpClient creation | Managed handler lifetimes |
| Polly | Manual retries | Composable resilience policies |
| ILogger | Serilog | Built-in logging is sufficient |
| Live retrieval | Cached documents | Avoid stale metadata |
| Local deployment | Cloud deployment | Assessment simplicity |
| HTTP test harness | Full frontend | Backend implementation focus |

---

## 8. System Architecture

### 8.1 Architectural Approach

The application follows lightweight
Clean Architecture.

Business rules remain independent of concrete
Infrastructure implementations.

Dependency injection connects interface
contracts to their implementations.

### 8.2 High-Level Architecture

```mermaid
flowchart TD
    Client["Client / HTTP Test Harness"]

    subgraph MainAPI["Main API - Port 5100"]
        API["VehicleDocumentsController"]
        APP["DocumentAggregationService"]
        VAL["VinValidator"]
        SC["SalesApiClient"]
        VC["ServiceApiClient"]
        REPO["SearchHistoryRepository"]
        EF["AppDbContext"]
        OBS["Logging / Metrics / Tracing"]
    end

    subgraph MockApis["MockApis - Port 5101"]
        SALES["Sales System API"]
        SERVICE["Service System API"]
        STORE["Synthetic Document Store"]
    end

    DB[("SQLite Database")]

    Client --> API
    API --> VAL
    API --> APP
    APP --> VAL

    APP --> SC
    APP --> VC

    SC --> SALES
    VC --> SERVICE

    SALES --> STORE
    SERVICE --> STORE

    APP --> REPO
    REPO --> EF
    EF --> DB

    API -.-> OBS
    APP -.-> OBS
```

### 8.3 Component Responsibilities

#### API Layer

Responsibilities:

- REST endpoint exposure.
- Request validation.
- Controller activation.
- HTTP response mapping.
- Middleware configuration.
- Dependency injection composition.
- JSON serialization.
- Health and OpenAPI endpoints.
- Request correlation.

Primary components:

- VehicleDocumentsController.
- Program.cs.
- appsettings.json.
- HTTP request test harness.

#### Application Layer

Responsibilities:

- Business logic.
- VIN validation.
- VIN normalization.
- External dependency contracts.
- Concurrent retrieval.
- Source outcome coordination.
- Document aggregation.
- Document sorting.
- Search history coordination.
- Metrics and custom tracing.

Primary components:

- DocumentAggregationService.
- VinValidator.
- Application interfaces.
- Request and response DTOs.
- DocumentViewerMetrics.
- DocumentViewerTracing.

#### Domain Layer

Responsibilities:

- Core business entities.
- Business enumerations.
- Framework-independent domain representation.

Primary components:

- VehicleDocument.
- SearchHistory.
- DocumentSource.
- SearchStatus.

#### Infrastructure Layer

Responsibilities:

- External HTTP client implementation.
- HTTP resilience configuration.
- JSON deserialization.
- External response validation.
- Domain mapping.
- SQLite persistence.
- EF Core configuration.
- Database migrations.
- Dependency registration.

Primary components:

- SalesApiClient.
- ServiceApiClient.
- ExternalApiSettings.
- ExternalDocumentResponse.
- SearchHistoryRepository.
- AppDbContext.
- SearchHistoryConfiguration.
- DependencyInjection.

#### MockApis

Responsibilities:

- Simulate dealership systems.
- Provide synthetic document metadata.
- Provide configurable response modes.
- Simulate failures.
- Simulate timeouts.

#### UnitTests

Responsibilities:

- Verify isolated Application logic.
- Verify input validation.
- Verify aggregation outcomes.
- Verify concurrency and cancellation.

#### IntegrationTests

Responsibilities:

- Verify REST API contracts.
- Verify actual SQLite persistence.
- Verify actual HTTP client behaviour.
- Verify resilience policy execution.

### 8.4 Project Dependency Diagram

```mermaid
flowchart TD
    API["API"]
    APP["Application"]
    DOMAIN["Domain"]
    INFRA["Infrastructure"]
    MOCK["MockApis"]
    UNIT["UnitTests"]
    INTEGRATION["IntegrationTests"]

    API --> APP
    API --> INFRA

    APP --> DOMAIN

    INFRA --> APP
    INFRA --> DOMAIN

    UNIT --> APP
    UNIT --> DOMAIN

    INTEGRATION --> API
    INTEGRATION --> APP
    INTEGRATION --> DOMAIN
    INTEGRATION --> INFRA
```

MockApis is independent of the main application
projects.

### 8.5 Dependency Rules

- Domain has no project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- API depends on Application and Infrastructure.
- MockApis remains independent.
- UnitTests reference Application and Domain.
- IntegrationTests reference the required production
  projects.

The production dependency composition root is
located in the API project.

### 8.6 Successful Request Sequence

```mermaid
sequenceDiagram
    participant C as Client
    participant A as API Controller
    participant D as Aggregation Service
    participant S as Sales API
    participant V as Service API
    participant R as Repository
    participant DB as SQLite

    C->>A: Search documents by VIN
    A->>A: Validate VIN
    A->>D: SearchAsync
    D->>D: Normalize and validate VIN

    par Sales retrieval
        D->>S: Retrieve Sales documents
        S-->>D: Sales documents
    and Service retrieval
        D->>V: Retrieve Service documents
        V-->>D: Service documents
    end

    D->>D: Determine search outcome
    D->>D: Aggregate and sort documents
    D->>R: Persist search history
    R->>DB: SaveChangesAsync
    DB-->>R: Persistence outcome
    R-->>D: Complete persistence
    D-->>A: DocumentSearchResponse
    A-->>C: HTTP 200 OK
```

### 8.7 Partial Failure Sequence

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Main API
    participant D as Aggregation Service
    participant S as Sales API
    participant V as Service API
    participant R as Repository

    C->>A: Search documents
    A->>D: SearchAsync

    par Sales retrieval
        D->>S: Retrieve documents
        S-->>D: HTTP 503
        D->>S: Eligible retry
        S-->>D: HTTP 503
    and Service retrieval
        D->>V: Retrieve documents
        V-->>D: Successful response
    end

    D->>D: PartialSuccess
    D->>D: Failed source = Sales
    D->>R: Persist partial search history
    R-->>D: Persistence outcome
    D-->>A: Available documents
    A-->>C: HTTP 200 OK
```

### 8.8 Request Processing Flow

1. Client submits a VIN.
2. API controller validates the VIN.
3. Invalid input produces HTTP 400.
4. Valid input reaches the aggregation service.
5. VIN is normalized.
6. Cancellation is checked.
7. Search instrumentation starts.
8. Both external operations begin.
9. Each operation executes its HTTP resilience policy.
10. Expected source failures are handled independently.
11. Task.WhenAll coordinates completion.
12. Overall search status is determined.
13. Successful documents are consolidated.
14. Documents are sorted.
15. Search history is constructed.
16. Persistence is attempted.
17. Completion logs and metrics are recorded.
18. The controller maps the result to HTTP.

### 8.9 Application Contracts

ISalesApiClient:

Defines asynchronous Sales document retrieval.

IServiceApiClient:

Defines asynchronous Service document retrieval.

ISearchHistoryRepository:

Defines asynchronous search history persistence.

IDocumentAggregationService:

Defines unified document search behaviour.

All asynchronous interfaces support
CancellationToken propagation.

### 8.10 Dependency Injection

| Component | Lifetime |
|---|---|
| DocumentAggregationService | Scoped |
| SearchHistoryRepository | Scoped |
| AppDbContext | Scoped |
| SalesApiClient | Transient typed client |
| ServiceApiClient | Transient typed client |

The underlying HTTP handler lifetime
is managed by IHttpClientFactory.

### 8.11 Startup Dependency Validation

The application enables:

- ValidateScopes.
- ValidateOnBuild.

These settings help detect dependency
registration and lifetime issues.

They do not replace integration testing.

### 8.12 Aggregation Logic

Each external operation produces an
independent SourceResult.

The overall status is determined by the
number of failed external sources.

| Failed Sources | SearchStatus |
|---:|---|
| 0 | Success |
| 1 | PartialSuccess |
| 2 | Failed |

Successful documents are mapped into
DocumentDto objects.

Source metadata is assigned according to
the actual originating operation.

### 8.13 REST API Implementation

VehicleDocumentsController exposes:

GET /api/vehicles/{vin}/documents

The controller handles HTTP concerns.

Business processing remains in Application.

ProblemDetails is used for error responses.

DocumentSource and SearchStatus are serialized
as readable strings.

### 8.14 Architecture Trade-offs

Layer separation introduces additional
projects and interfaces.

This complexity is justified by:

- Independent integration testing.
- Dependency replacement.
- Maintainable business logic.
- External integration separation.

Unnecessary microservices, message brokers
and distributed infrastructure are avoided.

---

## 9. Database and Entity Design

### 9.1 Persistence Strategy

SQLite stores search history.

External dealership documents remain
externally owned.

Document metadata is retrieved on demand
rather than permanently duplicated.

### 9.2 VehicleDocument

| Property | Type | Description |
|---|---|---|
| Id | string | External document ID |
| Vin | string | Vehicle identifier |
| Name | string | Document name |
| Source | DocumentSource | Originating system |
| CreatedAt | DateTimeOffset | Creation timestamp |

VehicleDocument is not persisted locally.

### 9.3 DocumentSource

| Value | Numeric Representation |
|---|---:|
| Sales | 1 |
| Service | 2 |

### 9.4 SearchHistory

| Property | Type | Description |
|---|---|---|
| Id | Guid | Search identifier |
| Vin | string | Normalized vehicle identifier |
| SearchedAt | DateTimeOffset | Search initiation timestamp |
| TotalDocuments | int | Retrieved document count |
| Status | SearchStatus | Overall outcome |
| SalesSucceeded | bool | Sales outcome |
| ServiceSucceeded | bool | Service outcome |
| DurationMs | long | Duration before persistence |

### 9.5 SearchStatus

| Value | Numeric Representation |
|---|---:|
| Success | 1 |
| PartialSuccess | 2 |
| Failed | 3 |

The database stores SearchStatus as an integer.

The public API serializes it as a readable string.

### 9.6 Domain Entity Diagram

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

### 9.7 Database Schema

Table:

SearchHistories

```mermaid
erDiagram
    SearchHistories {
        GUID Id PK
        string Vin
        datetime SearchedAt
        int TotalDocuments
        int Status
        boolean SalesSucceeded
        boolean ServiceSucceeded
        long DurationMs
    }
```

There are no foreign key relationships
because external documents are not
persisted locally.

### 9.8 Database Constraints

- Id is the primary key.
- VIN is required.
- VIN length equals 17.
- TotalDocuments is non-negative.
- DurationMs is non-negative.
- Status belongs to supported values.
- Search timestamps are required.
- Source outcome flags are required.

Index:

IX_SearchHistories_Vin

### 9.9 Repository Implementation

Application defines:

ISearchHistoryRepository

Infrastructure implements:

SearchHistoryRepository

The repository uses AppDbContext and
Entity Framework Core.

Application does not directly depend on EF Core.

### 9.10 EF Core Migrations

The initial schema is created using
the InitialCreate migration.

Migration files and the model snapshot
are committed to source control.

Generated database files are excluded from Git.

### 9.11 Database Location

Connection string:

Data Source=documentviewer.db

Relative paths are resolved against
the API content root.

Expected database location:

src/Keyloop.DocumentViewer.Api/documentviewer.db

### 9.12 Persistence Ordering

The application waits for both external
operations before attempting persistence.

AppDbContext is scoped and is not thread-safe.

Persistence is not performed concurrently
by the two external retrieval operations.

### 9.13 Persistence Failure Handling

History persistence failures are logged
and counted independently.

Successfully retrieved documents remain available.

Caller cancellation is propagated.

### 9.14 Database Scalability

SQLite is suitable for the local assessment.

Potential production limitations:

- Concurrent write contention.
- Local filesystem dependencies.
- Multi-instance deployment.
- Backup and recovery requirements.

PostgreSQL, SQL Server or Azure SQL
can be evaluated for production deployment.

### 9.15 Database Verification

The integration tests use actual SQLite
database files and EF Core migrations.

Separate write and read DbContext instances
verify persisted data.

The developer reported successful execution
of all 12 SQLite integration tests as part
of the 103 passing automated tests.

---

## 10. Observability

### 10.1 Strategy

The application provides:

- Structured logs.
- Application metrics.
- Tracing instrumentation.

These mechanisms support diagnosis of
external retrieval, business outcomes
and persistence failures.

### 10.2 Structured Logging

The API uses JSON console logging.

Logging includes UTC timestamps and scopes.

Application events include:

- Search initiation.
- Search completion.
- External operation initiation.
- External operation completion.
- External operation duration.
- External failures.
- Search outcome.
- Retrieved document count.
- Overall search duration.
- Persistence failures.

Expected integration exception types
are recorded.

Full VIN values are not intentionally
included in custom application logs.

Framework logs and diagnostic output
require further production privacy review.

### 10.3 Logging Levels

| Level | Purpose |
|---|---|
| Information | Normal processing |
| Warning | Expected external failures |
| Error | Persistence and unexpected failures |

### 10.4 Correlation

The application uses the current
.NET Activity trace identifier where available.

Logging scopes include TraceId.

HTTP responses include:

X-Trace-Id

### 10.5 Application Metrics

Meter name:

Keyloop.DocumentViewer

| Metric | Instrument | Purpose |
|---|---|---|
| documentviewer.search.requests | Counter | Valid searches initiated |
| documentviewer.search.results | Counter | Completed search outcomes |
| documentviewer.documents.retrieved | Counter | Retrieved documents |
| documentviewer.external.failures | Counter | Final external failures |
| documentviewer.persistence.failures | Counter | Failed history writes |
| documentviewer.search.duration | Histogram | Completed search duration |
| documentviewer.external.duration | Histogram | External operation duration |

Duration measurements use milliseconds.

### 10.6 Metric Dimensions

Bounded dimensions include:

- Document source.
- Search status.

VIN values are not used as metric dimensions.

This avoids unnecessary high-cardinality labels.

External failure metrics represent final
Application-observed source failures,
not individual retry attempts.

Initiated and completed search counts may
differ due to cancellation or unexpected errors.

### 10.7 Tracing

ActivitySource:

Keyloop.DocumentViewer

Custom activities:

- DocumentSearch.
- FetchExternalDocuments.
- PersistSearchHistory.

A listener or telemetry collector is required
to create and collect custom activities.

Centralized trace export is not configured.

### 10.8 Tracing Architecture

```mermaid
flowchart TD
    REQUEST["ASP.NET Core Request"]
    SEARCH["DocumentSearch"]
    SALES["FetchExternalDocuments - Sales"]
    SERVICE["FetchExternalDocuments - Service"]
    DB["PersistSearchHistory"]

    REQUEST --> SEARCH
    SEARCH --> SALES
    SEARCH --> SERVICE
    SEARCH --> DB
```

### 10.9 Health Monitoring

GET /health

Provides basic application availability.

Dependency readiness checks are not
implemented in the current assessment.

### 10.10 Diagnostic Commands

Discover application processes:

```powershell
dotnet-counters ps
```

Monitor custom application metrics:

```powershell
$apiPid = (Get-NetTCPConnection -LocalPort 5100 -State Listen | Select-Object -First 1).OwningProcess

dotnet-counters monitor --process-id $apiPid --counters Keyloop.DocumentViewer
```

The application must be running before
the diagnostic tool attaches.

### 10.11 Observed Runtime Measurements

| Measurement | Observed Value |
|---|---:|
| Sales operation | 1133 ms |
| Service operation | 1295 ms |
| Overall search | 2732 ms |
| Documents retrieved | 6 |

These measurements represent one successful
observed execution.

They are not formal benchmark results.

Overall duration includes application processing
and attempted persistence.

The stored SearchHistory duration is captured
before persistence.

### 10.12 Future Observability Improvements

- OpenTelemetry exporters.
- Centralized logging.
- Application Insights.
- Latency percentile dashboards.
- Dependency readiness checks.
- Failure-rate alerts.
- Retry attempt metrics.
- Cancellation outcome metrics.
- Persistence failure alerts.

---

## 11. Scalability and Reliability

### 11.1 Concurrent External Processing

Both external operations begin before
their combined completion is awaited.

Task.WhenAll coordinates the tasks.

Asynchronous HTTP operations do not require
dedicated worker threads per request.

### 11.2 Theoretical Latency Benefit

Configured normal mock delays:

Sales:

800 milliseconds.

Service:

1200 milliseconds.

Theoretical sequential external waiting:

800 + 1200 = 2000 milliseconds.

Theoretical concurrent external waiting:

max(800, 1200) = 1200 milliseconds.

Theoretical reduction:

40 percent.

These figures exclude initialization,
network, processing and persistence overhead.

They are not measured production improvements.

### 11.3 Expected Failure Handling

Expected external failure categories include:

- HttpRequestException.
- TimeoutException.
- Independent OperationCanceledException.
- JsonException.

Each source failure is handled independently.

Unexpected application exceptions propagate.

### 11.4 Partial Failure Handling

When one source fails:

- Preserve successful documents.
- Set SearchStatus.PartialSuccess.
- Identify the failed source.
- Attempt search history persistence.
- Return HTTP 200.

### 11.5 Total Failure Handling

When both sources fail:

- Set SearchStatus.Failed.
- Return an empty document collection.
- Identify both failed sources.
- Attempt search history persistence.
- Return HTTP 503.

### 11.6 Cancellation

CancellationToken is propagated through:

- Controller.
- Application service.
- External HTTP clients.
- Repository.

Caller cancellation is propagated instead
of being incorrectly returned as a
partial business outcome.

An independently cancelled external operation
can produce a source failure.

### 11.7 HTTP Client Management

IHttpClientFactory manages client creation
and underlying handler lifetimes.

External endpoint settings are configured
through the Options Pattern.

Each external system has its own
resilience pipeline.

### 11.8 Timeout Strategy

| Setting | Default |
|---|---:|
| Per-attempt timeout | 3 seconds |
| Total pipeline timeout | 8 seconds |

The total timeout wraps the retry strategy.

The per-attempt timeout limits individual
HTTP pipeline attempts.

The default HttpClient timeout is disabled
to avoid competing timeout policies.

Polly TimeoutRejectedException is translated
into System.TimeoutException by Infrastructure.

The Application layer remains independent of Polly.

The total resilience pipeline timeout is not
a strict end-to-end controller deadline.

Response-body buffering, JSON processing,
application processing and persistence are
not all covered by this timeout.

### 11.9 Retry Strategy

Maximum retries:

One.

Maximum attempts:

Two, including the initial attempt.

Retryable failures:

- HttpRequestException.
- Eligible Polly attempt timeout.
- HTTP 408.
- HTTP 429.
- HTTP 500.
- HTTP 502.
- HTTP 503.
- HTTP 504.

Permanent HTTP client errors are not retried.

Caller cancellation is not retried.

Malformed external JSON and response validation
failures are not retried.

Retry configuration:

- Initial delay: 200 milliseconds.
- Exponential backoff.
- Jitter enabled.
- Retry-After support enabled.

Retry delays remain subject to the total
pipeline timeout.

### 11.10 Resilience Pipeline

```mermaid
flowchart TD
    CLIENT["Typed HTTP Client"]
    TOTAL["Total Pipeline Timeout"]
    RETRY["Retry Strategy"]
    ATTEMPT["Per-attempt Timeout"]
    TRANSPORT["HTTP Transport"]

    CLIENT --> TOTAL
    TOTAL --> RETRY
    RETRY --> ATTEMPT
    ATTEMPT --> TRANSPORT
```

### 11.11 Retry Recovery Sequence

```mermaid
sequenceDiagram
    participant C as Typed HTTP Client
    participant P as Polly Pipeline
    participant H as HTTP Transport

    C->>P: Execute request
    P->>H: Initial attempt
    H-->>P: HTTP 503
    P->>P: Evaluate retry eligibility
    P->>P: Apply configured retry delay
    P->>H: Retry attempt
    H-->>P: HTTP 200
    P-->>C: Successful response
    C->>C: Deserialize and validate documents
```

### 11.12 Retry Trade-offs

Retries improve recovery from temporary failures.

They can also increase:

- Latency.
- Network traffic.
- Dependency load.
- Resource consumption.

Bounded attempts, backoff and jitter limit
these effects.

### 11.13 Scalability Strategy

Potential production improvements:

- Horizontal application scaling.
- Load balancing.
- Server-based database.
- Rate limiting.
- Circuit breakers.
- Concurrency limits.
- Centralized monitoring.
- Distributed caching when appropriate.

These should be driven by workload evidence
rather than introduced unnecessarily.

### 11.14 Security Considerations

Current implementation:

- Validates incoming VINs.
- Validates external response data.
- Uses synthetic documents.
- Avoids unnecessary sensitive application logs.
- Uses bounded metric dimensions.
- Externalizes configuration.

Production requirements:

- HTTPS.
- Authentication.
- Authorization.
- Trusted external endpoints.
- Secret management.
- Data retention policies.
- Stored identifier access controls.
- Rate limiting.
- Security monitoring.

The assessment is not presented as a fully
secured production deployment.

---

## 12. AI Collaboration in System Design

### 12.1 Objective

Generative AI supports architectural exploration,
implementation guidance, debugging and verification.

The developer remains responsible for
technical decisions and final code quality.

### 12.2 Requirement Analysis

AI-assisted discussions compared the assessment
scenarios.

Scenario D was selected to demonstrate:

- External integration.
- Concurrent programming.
- Backend development.
- Reliability.
- Persistence.
- Observability.
- Automated testing.

### 12.3 Architecture Exploration

Alternatives considered:

- Single-project versus layered architecture.
- Sequential versus concurrent retrieval.
- SQLite versus server-based databases.
- Live retrieval versus local duplication.
- Local deployment versus cloud deployment.

### 12.4 AI-Assisted Design Decisions

AI contributed to:

- REST API contracts.
- Domain models.
- Component boundaries.
- Database schema.
- External client interfaces.
- Concurrent retrieval.
- Failure handling.
- Timeout policies.
- Retry policies.
- Observability.
- Automated testing.

### 12.5 Assumptions

Ambiguous requirements were addressed by
documenting assumptions for:

- VIN format validation.
- Partial success.
- Total failure.
- Search history persistence.
- Document identity.
- Local deployment.
- Synthetic data.
- Client test harness.

### 12.6 Verification Strategy

AI-generated proposals are verified through:

- Requirement traceability.
- Architecture review.
- Compilation.
- Runtime execution.
- Debugging.
- Unit testing.
- Integration testing.
- Database verification.
- Controlled HTTP simulation.
- Coverage analysis.

Expected AI-generated outputs do not
constitute actual verification evidence.

### 12.7 Observed Engineering Correction

Initial controller activation failed due
to an unresolved IDocumentAggregationService.

Dependency registration was reviewed.

The scoped aggregation registration was
included in the API composition root.

A subsequent successful search demonstrated
working dependency resolution.

Startup dependency validation was introduced.

### 12.8 Additional Lessons

The unit test project setup was revisited
after discovering it had not been created.

Timeout documentation was refined to avoid
claiming a strict end-to-end deadline.

Mocked business logic tests were extended
with real SQLite and HTTP resilience tests.

### 12.9 Engineering Ownership

The developer is responsible for:

- Understanding the architecture.
- Reviewing generated code.
- Executing the application.
- Investigating failures.
- Recording test results.
- Maintaining documentation.
- Explaining implementation decisions.

### 12.10 Implementation Status

| Component | Verification Status |
|---|---|
| Solution structure | Established |
| Domain entities | Implemented |
| Application contracts | Implemented |
| VIN validator | Implemented and tested |
| Document aggregation | Implemented and tested |
| Mock APIs | Implemented |
| Typed HTTP clients | Implemented |
| REST API | Successful runtime execution observed |
| Dependency injection | Subsequent successful execution observed |
| SQLite persistence | Integration tests reported passed |
| EF Core migrations | Integration tests reported passed |
| Retry configuration | Implemented |
| Timeout configuration | Implemented |
| Structured JSON logging | Implemented |
| Application metrics | Implemented |
| Custom tracing | Instrumentation implemented |
| Centralized trace export | Not configured |
| VIN validation tests | 43 passed, reported |
| Aggregation tests | 20 passed, reported |
| Concurrency tests | 10 passed, reported |
| REST integration tests | 18 passed, reported |
| SQLite integration tests | 12 passed, reported |
| HTTP resilience tests | 20 prepared; execution pending |
| Combined code coverage | Pending |
| Final implementation review | Pending |
| Final README | Pending |
| Assessment video | Pending |

### 12.11 AI Collaboration Evidence

AI-Collaboration.md records:

- Development sessions.
- AI contributions.
- Technical decisions.
- Debugging activities.
- Verification results.
- Corrections.
- Engineering lessons.
- Known limitations.

The final README will contain a dedicated
AI Collaboration Narrative.

---

## 13. Testing Strategy

### 13.1 Testing Objectives

The test suite verifies:

- Input validation.
- Business logic.
- Failure handling.
- Document sorting.
- Source identification.
- Concurrent execution.
- Cancellation.
- REST API contracts.
- Database persistence.
- Database constraints.
- External response validation.
- HTTP resilience.

### 13.2 Testing Pyramid

```mermaid
flowchart TD
    E2E["Running-process Smoke Tests"]
    INT["Integration Tests"]
    UNIT["Unit Tests"]

    E2E --> INT
    INT --> UNIT
```

Unit tests verify isolated Application behaviour.

Integration tests verify actual component
interactions and selected Infrastructure behaviour.

Running-process smoke tests verify the
combined application environment.

### 13.3 Testing Technologies

- xUnit.
- Moq.
- Coverlet.
- WebApplicationFactory.
- SQLite.
- TaskCompletionSource.
- Controlled HttpMessageHandler.
- NullLogger.

### 13.4 Unit Test Project

Project:

Keyloop.DocumentViewer.UnitTests

References:

- Application.
- Domain.

The unit test suite does not require
external HTTP services or SQLite.

### 13.5 Test Design Principles

- Arrange, Act, Assert.
- Descriptive test names.
- Independent test initialization.
- Controlled synthetic datasets.
- Explicit expected outcomes.
- Meaningful assertions.
- Dependency interaction verification.
- Bounded asynchronous test waits.

### 13.6 VIN Validation Tests

File:

VinValidatorTests.cs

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

Reported result:

43 passed.

### 13.7 Document Aggregation Tests

File:

DocumentAggregationServiceTests.cs

Coverage:

- Complete success.
- Sales failure.
- Service failure.
- Total failure.
- Empty collections.
- Document sorting.
- Deterministic secondary ordering.
- Duplicate IDs across sources.
- Source assignment.
- Invalid VIN.
- Null request.
- Normalization.
- Successful search history.
- Partial search history.
- Failed search history.
- Persistence failure.
- External timeout.
- Invalid JSON.
- Unexpected error propagation.

Reported result:

20 passed.

### 13.8 Unit Test Isolation

```mermaid
flowchart TD
    TEST["xUnit"]
    APP["DocumentAggregationService"]
    SALES["Mock Sales Client"]
    SERVICE["Mock Service Client"]
    REPO["Mock Repository"]
    LOG["NullLogger"]

    TEST --> APP
    APP --> SALES
    APP --> SERVICE
    APP --> REPO
    APP --> LOG
```

Mocks provide controlled dependency behaviour.

The actual aggregation business logic is tested.

### 13.9 Concurrency and Cancellation Tests

File:

DocumentAggregationConcurrencyTests.cs

| No. | Scenario |
|---:|---|
| 1 | Both external operations start concurrently |
| 2 | Sales completes first |
| 3 | Service completes first |
| 4 | Cancellation before execution |
| 5 | Cancellation during retrieval |
| 6 | Cancellation reaches both APIs |
| 7 | Cancellation reaches repository |
| 8 | Independent external cancellation |
| 9 | Cancellation during persistence |
| 10 | Correct persistence ordering |

Reported result:

10 passed.

### 13.10 Deterministic Concurrency Verification

TaskCompletionSource controls when external
operations start and complete.

Both operations must begin before either
response is released.

```mermaid
sequenceDiagram
    participant T as Unit Test
    participant A as Aggregation Service
    participant S as Sales Mock
    participant V as Service Mock

    T->>A: Start SearchAsync

    par External operations start
        A->>S: Start retrieval
        S-->>T: Started signal
    and
        A->>V: Start retrieval
        V-->>T: Started signal
    end

    T->>T: Verify both operations started
    T->>T: Verify responses remain pending
    T->>S: Release response
    T->>V: Release response
    S-->>A: Sales documents
    V-->>A: Service documents
    A-->>T: Consolidated response
```

A sequential implementation would fail
to start the second operation while the
first remains pending.

A five-second safety timeout prevents
controlled waits from continuing indefinitely.

The timeout is not a performance target.

### 13.11 Cancellation Verification

Tests verify:

- Pre-cancelled requests.
- Cancellation during retrieval.
- Cancellation during persistence.
- Original token propagation.
- Independent external cancellation.

Controlled tasks are released through
finally blocks where appropriate.

### 13.12 Persistence Ordering Verification

The tests verify repository invocation
occurs after external operation completion.

This ensures complete source outcomes
are available before history persistence.

### 13.13 REST API Integration Tests

Project:

Keyloop.DocumentViewer.IntegrationTests

Components:

- CustomWebApplicationFactory.
- VehicleDocumentsControllerTests.

The tests host the real ASP.NET Core
application using WebApplicationFactory.

ConfigureTestServices replaces selected
external dependencies with mocks.

The controller, Application service,
middleware and JSON serialization remain real.

```mermaid
flowchart TD
    TEST["xUnit Integration Test"]
    FACTORY["WebApplicationFactory"]
    PIPELINE["ASP.NET Core Request Pipeline"]
    CONTROLLER["VehicleDocumentsController"]
    APP["DocumentAggregationService"]
    SALES["Mock Sales Client"]
    SERVICE["Mock Service Client"]
    REPO["Mock Repository"]

    TEST --> FACTORY
    FACTORY --> PIPELINE
    PIPELINE --> CONTROLLER
    CONTROLLER --> APP
    APP --> SALES
    APP --> SERVICE
    APP --> REPO
```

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
| 11 | Simulated timeout |
| 12 | Persistence failure tolerance |
| 13 | Unexpected exception |
| 14 | Health endpoint |
| 15 | OpenAPI contract |
| 16 | Correlation header |
| 17 | Unknown route |
| 18 | Search history interaction |

Reported result:

18 passed, included in the cumulative
103 passing automated tests.

These tests verify API and Application
integration with controlled dependencies.

### 13.14 SQLite Persistence Integration Tests

Components:

- SqliteTestDatabase.
- SearchHistoryRepositoryTests.

Each test creates an isolated temporary
SQLite database.

Existing migrations are applied using
Database.MigrateAsync.

Actual components:

- AppDbContext.
- SearchHistoryRepository.
- SearchHistoryConfiguration.
- EF Core migrations.
- SQLite database provider.

```mermaid
flowchart TD
    TEST["xUnit Integration Test"]
    HELPER["SqliteTestDatabase"]
    MIGRATION["EF Core Migrations"]
    REPO["SearchHistoryRepository"]
    CONTEXT["AppDbContext"]
    DB[("Temporary SQLite Database")]

    TEST --> HELPER
    HELPER --> MIGRATION
    MIGRATION --> DB

    TEST --> REPO
    REPO --> CONTEXT
    CONTEXT --> DB
```

| No. | Scenario |
|---:|---|
| 1 | Apply database migrations |
| 2 | Persist successful search |
| 3 | Persist partial search |
| 4 | Persist failed search |
| 5 | Multiple searches for the same VIN |
| 6 | Persistence across reopened connections |
| 7 | VIN length constraint |
| 8 | Non-negative document count |
| 9 | Non-negative duration |
| 10 | Valid SearchStatus constraint |
| 11 | Primary key uniqueness |
| 12 | Pre-cancelled persistence |

Separate DbContext instances are used
to write and read persisted records.

Temporary database connection pooling
is disabled to simplify cleanup.

Reported result:

12 passed.

The tests verify actual relational database
behaviour rather than mocked persistence.

### 13.15 HTTP Resilience Integration Tests

Components:

- ControlledHttpMessageHandler.
- ResilienceTestHost.
- ExternalApiResilienceTests.

The tests retain the actual:

- SalesApiClient.
- ServiceApiClient.
- Infrastructure registration.
- IHttpClientFactory.
- Polly resilience strategies.
- JSON deserialization.
- External response validation.

Only the primary HTTP transport is replaced.

```mermaid
flowchart TD
    TEST["xUnit Integration Test"]
    HOST["ResilienceTestHost"]
    DI["Production AddInfrastructure"]
    CLIENT["Actual External API Client"]
    TOTAL["Total Pipeline Timeout"]
    RETRY["Retry Strategy"]
    ATTEMPT["Per-attempt Timeout"]
    HANDLER["Controlled HTTP Transport"]

    TEST --> HOST
    HOST --> DI
    DI --> CLIENT
    CLIENT --> TOTAL
    TOTAL --> RETRY
    RETRY --> ATTEMPT
    ATTEMPT --> HANDLER
```

ControlledHttpMessageHandler provides:

- Successful HTTP responses.
- HTTP failure responses.
- Network exception simulation.
- Cancellable delayed operations.
- Attempt counting.
- Request URI recording.

ResilienceTestHost executes the production
Infrastructure registration using isolated
test-specific configuration.

| No. | Scenario | Expected Attempts |
|---:|---|---:|
| 1 | Successful Sales request | 1 |
| 2 | Successful Service request | 1 |
| 3 | HTTP 503 followed by success | 2 |
| 4 | Service transient failure recovery | 2 |
| 5 | Retry exhaustion | 2 |
| 6 | HTTP 400 | 1 |
| 7 | HTTP 401 | 1 |
| 8 | HTTP 404 | 1 |
| 9 | HTTP 429 followed by recovery | 2 |
| 10 | Network exception followed by recovery | 2 |
| 11 | Retries disabled | 1 |
| 12 | Attempt timeout followed by recovery | 2 |
| 13 | Both attempts time out | 2 |
| 14 | Total timeout during retry delay | 1 |
| 15 | Pre-cancelled request | 0 |
| 16 | Cancellation during request | 1 |
| 17 | Invalid JSON | 1 |
| 18 | External VIN mismatch | 1 |
| 19 | Empty successful response | 1 |
| 20 | Correct endpoint and source | 1 |

The timeout tests use actual cancellable
pending operations.

The resilience policy is responsible for
enforcing cancellation.

Shorter timeout values are used in tests
to reduce execution time.

Production registration is not replaced
with a separate test-only resilience policy.

Execution status:

20 tests prepared.

Local execution confirmation pending.

### 13.16 Code Coverage

Coverlet collects automated test coverage.

Command:

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

Coverage files are generated in test
result directories.

The combined coverage report will merge
unit and integration test coverage.

ReportGenerator is planned for HTML
report generation.

Specific coverage percentages will only
be recorded after inspecting actual reports.

High coverage does not independently
guarantee correctness.

### 13.17 Current Test Summary

| Test Suite | Cases | Verification |
|---|---:|---|
| VIN validation | 43 | Reported passed |
| Document aggregation | 20 | Reported passed |
| Concurrency and cancellation | 10 | Reported passed |
| REST API integration | 18 | Reported passed |
| SQLite persistence | 12 | Reported passed |
| HTTP resilience | 20 | Execution pending |
| Total | 123 | 103 reported passed |

Expected cumulative result after successful
HTTP resilience testing:

- Total: 123.
- Passed: 123.
- Failed: 0.

Actual local execution must confirm this result.

### 13.18 Testing Limitations

The current suites do not independently
verify all production concerns.

Outstanding limitations:

- DNS resolution.
- TCP and TLS behaviour.
- Real network packet loss.
- Real external server availability.
- High-concurrency database writes.
- Production load performance.
- Full response-body timeout coverage.
- Strict end-to-end deadlines.
- Database backup and recovery.
- Complete production security behaviour.

A final running-process smoke test remains
necessary before assessment submission.

---

## 14. Mock External System Design

### 14.1 MockApis Application

Project:

Keyloop.DocumentViewer.MockApis

Base URL:

http://localhost:5101

Hosts two logical dealership systems.

### 14.2 Sales Endpoint

GET /api/sales/documents/{vin}

Normal response delay:

800 milliseconds.

### 14.3 Service Endpoint

GET /api/service/documents/{vin}

Normal response delay:

1200 milliseconds.

### 14.4 External Contract

| Property | Type |
|---|---|
| id | string |
| vin | string |
| name | string |
| createdAt | datetime |

Infrastructure validates and maps this
contract into VehicleDocument.

### 14.5 Synthetic Dataset

Sample VIN:

1HGCM82633A004352

| ID | Name | Source | Creation Date |
|---|---|---|---|
| SAL-001 | Purchase Invoice | Sales | 2025-01-12 |
| SAL-002 | Sales Agreement | Sales | 2025-01-13 |
| SAL-003 | Delivery Receipt | Sales | 2025-01-15 |
| SER-001 | Service History | Service | 2025-06-20 |
| SER-002 | Repair Invoice | Service | 2025-08-10 |
| SER-003 | Maintenance Report | Service | 2025-11-15 |

Expected normal document count:

Six.

### 14.6 Unknown Vehicle

Example VIN:

1HGCM82633A004353

Expected successful response:

Empty document collection.

### 14.7 Simulation Modes

| Mode | Behaviour |
|---|---|
| success | Return matching documents |
| empty | Return an empty collection |
| failure | Return HTTP 503 |
| timeout | Delay response by 10 seconds |

Unsupported modes return HTTP 400.

### 14.8 Failure Scenario Matrix

| Sales | Service | Status | HTTP | Count |
|---|---|---|---:|---:|
| success | success | Success | 200 | 6 |
| failure | success | PartialSuccess | 200 | 3 |
| success | failure | PartialSuccess | 200 | 3 |
| failure | failure | Failed | 503 | 0 |
| timeout | success | PartialSuccess | 200 | 3 |
| success | timeout | PartialSuccess | 200 | 3 |
| timeout | timeout | Failed | 503 | 0 |
| empty | empty | Success | 200 | 0 |
| empty | success | Success | 200 | 3 |
| success | empty | Success | 200 | 3 |

These values are expected outcomes for
the configured sample VIN.

### 14.9 Limitations

Both mock systems share one process.

Independent process-level availability
is not simulated.

The failure mode always fails.

Controlled HTTP transport tests provide
transient failure followed by recovery.

---

## 15. Configuration Design

### 15.1 Configuration Strategy

Strongly typed external API settings
are bound and validated by Infrastructure.

### 15.2 Example Configuration

```json
{
  "ConnectionStrings": {
    "DocumentViewer": "Data Source=documentviewer.db"
  },
  "ExternalApis": {
    "Sales": {
      "BaseUrl": "http://localhost:5101/",
      "TimeoutSeconds": 3,
      "TotalTimeoutSeconds": 8,
      "MaxRetryAttempts": 1,
      "RetryDelayMilliseconds": 200,
      "Mode": "success"
    },
    "Service": {
      "BaseUrl": "http://localhost:5101/",
      "TimeoutSeconds": 3,
      "TotalTimeoutSeconds": 8,
      "MaxRetryAttempts": 1,
      "RetryDelayMilliseconds": 200,
      "Mode": "success"
    }
  }
}
```

This example focuses on database and
external integration settings.

### 15.3 Configuration Validation

Validation includes:

- Absolute external URLs.
- HTTP or HTTPS schemes.
- Positive attempt timeout.
- Total timeout not less than attempt timeout.
- Supported retry count.
- Positive retry delay.
- Supported simulation modes.

### 15.4 Configuration Changes

Restart the main API after changing
simulation modes or resilience settings
during local manual testing.

### 15.5 Test Configuration

HTTP resilience tests use isolated
in-memory configuration.

Typical test defaults:

| Setting | Production | Test |
|---|---:|---:|
| Attempt timeout | 3 seconds | 1 second |
| Total timeout | 8 seconds | 8 seconds |
| Maximum retries | 1 | 1 |
| Retry delay | 200 ms | 100 ms |

Specific tests override these values
to verify timeout and retry behaviour.

Production configuration remains unchanged.

### 15.6 Environment Separation

Local development uses:

- Synthetic data.
- Local mock endpoints.
- Local SQLite files.

Production environments would require:

- Secure endpoints.
- Managed credentials.
- Authentication and authorization.
- Appropriate database infrastructure.
- Controlled diagnostic access.

---

## 16. Project Structure

```text
KeyLoopAssignment/
|
|-- docs/
|   |-- SystemDesign.md
|   |-- AI-Collaboration.md
|
|-- src/
|   |
|   |-- Keyloop.DocumentViewer.Api/
|   |   |-- Controllers/
|   |   |   |-- VehicleDocumentsController.cs
|   |   |-- Properties/
|   |   |-- Program.cs
|   |   |-- appsettings.json
|   |   |-- appsettings.Development.json
|   |   |-- Keyloop.DocumentViewer.Api.http
|   |   |-- Keyloop.DocumentViewer.Api.csproj
|   |
|   |-- Keyloop.DocumentViewer.Application/
|   |   |-- DTOs/
|   |   |   |-- DocumentSearchRequest.cs
|   |   |   |-- DocumentSearchResponse.cs
|   |   |   |-- DocumentDto.cs
|   |   |   |-- SourceResult.cs
|   |   |-- Interfaces/
|   |   |   |-- ISalesApiClient.cs
|   |   |   |-- IServiceApiClient.cs
|   |   |   |-- ISearchHistoryRepository.cs
|   |   |   |-- IDocumentAggregationService.cs
|   |   |-- Services/
|   |   |   |-- DocumentAggregationService.cs
|   |   |-- Validators/
|   |   |   |-- VinValidator.cs
|   |   |-- Observability/
|   |   |   |-- DocumentViewerMetrics.cs
|   |   |   |-- DocumentViewerTracing.cs
|   |   |-- Keyloop.DocumentViewer.Application.csproj
|   |
|   |-- Keyloop.DocumentViewer.Domain/
|   |   |-- Entities/
|   |   |   |-- VehicleDocument.cs
|   |   |   |-- SearchHistory.cs
|   |   |-- Enums/
|   |   |   |-- DocumentSource.cs
|   |   |   |-- SearchStatus.cs
|   |   |-- Keyloop.DocumentViewer.Domain.csproj
|   |
|   |-- Keyloop.DocumentViewer.Infrastructure/
|   |   |-- Clients/
|   |   |   |-- SalesApiClient.cs
|   |   |   |-- ServiceApiClient.cs
|   |   |-- Configuration/
|   |   |   |-- ExternalApiSettings.cs
|   |   |-- Models/
|   |   |   |-- ExternalDocumentResponse.cs
|   |   |-- Persistence/
|   |   |   |-- AppDbContext.cs
|   |   |   |-- Configurations/
|   |   |   |   |-- SearchHistoryConfiguration.cs
|   |   |   |-- Migrations/
|   |   |-- Repositories/
|   |   |   |-- SearchHistoryRepository.cs
|   |   |-- DependencyInjection.cs
|   |   |-- Keyloop.DocumentViewer.Infrastructure.csproj
|   |
|   |-- Keyloop.DocumentViewer.MockApis/
|       |-- Controllers/
|       |-- Data/
|       |   |-- MockDocumentStore.cs
|       |-- Models/
|       |   |-- ExternalDocument.cs
|       |-- Program.cs
|       |-- Keyloop.DocumentViewer.MockApis.csproj
|
|-- tests/
|   |
|   |-- Keyloop.DocumentViewer.UnitTests/
|   |   |-- Helpers/
|   |   |-- Services/
|   |   |   |-- DocumentAggregationServiceTests.cs
|   |   |   |-- DocumentAggregationConcurrencyTests.cs
|   |   |-- Validators/
|   |   |   |-- VinValidatorTests.cs
|   |   |-- Keyloop.DocumentViewer.UnitTests.csproj
|   |
|   |-- Keyloop.DocumentViewer.IntegrationTests/
|       |-- Controllers/
|       |   |-- VehicleDocumentsControllerTests.cs
|       |-- Factories/
|       |   |-- CustomWebApplicationFactory.cs
|       |-- Helpers/
|       |   |-- SqliteTestDatabase.cs
|       |   |-- ControlledHttpMessageHandler.cs
|       |   |-- ResilienceTestHost.cs
|       |-- Persistence/
|       |   |-- SearchHistoryRepositoryTests.cs
|       |-- Resilience/
|       |   |-- ExternalApiResilienceTests.cs
|       |-- Keyloop.DocumentViewer.IntegrationTests.csproj
|
|-- .gitignore
|-- Keyloop.DocumentViewer.slnx
|-- README.md
```

Generated build directories, database files
and individual migration filenames are omitted.

---

## 17. Local Deployment and Execution

### 17.1 Prerequisites

- .NET 10 SDK.
- Git.
- Visual Studio Code or equivalent IDE.
- EF Core CLI tools.
- NuGet package access.

Optional:

- dotnet-counters.
- dotnet-trace.
- ReportGenerator.

### 17.2 Restore Dependencies

```powershell
dotnet restore
```

### 17.3 Build

```powershell
dotnet build
```

### 17.4 Initialize Database

```powershell
dotnet ef database update --project src/Keyloop.DocumentViewer.Infrastructure --startup-project src/Keyloop.DocumentViewer.Api
```

### 17.5 Start MockApis

Terminal 1:

```powershell
dotnet run --project src/Keyloop.DocumentViewer.MockApis --no-launch-profile --urls http://localhost:5101
```

### 17.6 Start Main API

Terminal 2:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet run --project src/Keyloop.DocumentViewer.Api --no-launch-profile --urls http://localhost:5100
```

### 17.7 Deployment Diagram

```mermaid
flowchart TD
    CLIENT["HTTP Client"]

    subgraph LocalMachine["Local Development Environment"]
        API["Main API - Port 5100"]
        MOCK["MockApis - Port 5101"]
        DB[("documentviewer.db")]
        MONITOR["Diagnostic Tools"]
    end

    CLIENT --> API
    API --> MOCK
    API --> DB
    MONITOR -.-> API
```

### 17.8 Manual Search

```powershell
curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004352/documents
```

Expected normal result:

- HTTP 200.
- Success status.
- Six documents.
- Three Sales documents.
- Three Service documents.

### 17.9 Health Endpoint

```powershell
curl.exe -i http://localhost:5100/health
```

### 17.10 OpenAPI

```powershell
curl.exe http://localhost:5100/openapi/v1.json
```

### 17.11 Execute All Automated Tests

```powershell
dotnet test
```

The automated unit and integration tests
do not require the application processes
to be manually started.

### 17.12 Execute Unit Tests

```powershell
dotnet test tests/Keyloop.DocumentViewer.UnitTests
```

### 17.13 Execute Integration Tests

```powershell
dotnet test tests/Keyloop.DocumentViewer.IntegrationTests
```

### 17.14 Execute SQLite Tests

```powershell
dotnet test --filter "FullyQualifiedName~SearchHistoryRepositoryTests"
```

### 17.15 Execute HTTP Resilience Tests

```powershell
dotnet test --filter "FullyQualifiedName~ExternalApiResilienceTests"
```

### 17.16 Collect Code Coverage

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

### 17.17 Locate Coverage Results

```powershell
Get-ChildItem -Path tests -Recurse -Filter coverage.cobertura.xml
```

### 17.18 Port Conflict Troubleshooting

```powershell
netstat -ano | findstr :5100

netstat -ano | findstr :5101
```

Verify process ownership before stopping
any existing process.

---

## 18. Architecture Decision Records

### ADR-001 - Backend Implementation

Decision:

Implement the backend service.

Reason:

Demonstrate REST APIs, external integration,
concurrency, persistence and reliability.

Trade-off:

A full graphical frontend is not implemented.

### ADR-002 - Lightweight Clean Architecture

Decision:

Separate API, Application, Domain and Infrastructure.

Reason:

Independent responsibilities and testability.

Trade-off:

Additional projects and interfaces.

### ADR-003 - SQLite

Decision:

Use SQLite for persistent search history.

Reason:

Simple local persistence without a database server.

Trade-off:

Limitations for highly concurrent
distributed workloads.

### ADR-004 - Live External Retrieval

Decision:

Retrieve documents directly from external systems.

Reason:

Avoid stale local document copies.

Trade-off:

Availability depends on external system behaviour.

### ADR-005 - Concurrent Retrieval

Decision:

Coordinate asynchronous requests with Task.WhenAll.

Reason:

Reduce sequential external waiting.

Trade-off:

Requires independent failure and cancellation
handling.

### ADR-006 - Partial Success

Decision:

Return HTTP 200 with explicit PartialSuccess.

Reason:

Preserve available document information.

Trade-off:

Clients must inspect status and failedSources.

### ADR-007 - Supporting Persistence

Decision:

Preserve document results when history writes fail.

Reason:

Search history is supporting operational data.

Trade-off:

Some completed searches may not have history records.

### ADR-008 - Typed HTTP Clients

Decision:

Use separate typed Sales and Service clients.

Reason:

Encapsulate source-specific integration behaviour.

Trade-off:

Some client implementation logic is duplicated.

### ADR-009 - Bounded Resilience

Decision:

Use one retry, per-attempt timeouts and total
pipeline timeouts.

Reason:

Handle transient failures while bounding overhead.

Trade-off:

Retries increase latency and external traffic.

### ADR-010 - Local Observability

Decision:

Use built-in .NET diagnostics.

Reason:

Avoid unnecessary paid infrastructure.

Trade-off:

Centralized telemetry export is not configured.

### ADR-011 - Controlled Concurrency Tests

Decision:

Use TaskCompletionSource.

Reason:

Verify operation ordering without relying
on fixed elapsed-time performance assertions.

Trade-off:

Requires careful asynchronous task cleanup.

### ADR-012 - Source-Specific Document Identity

Decision:

Retain identical IDs across different sources.

Reason:

External document IDs are not globally unique.

Trade-off:

Clients must consider both source and ID.

### ADR-013 - Controlled HTTP Transport Testing

Decision:

Replace only the primary HTTP transport while
retaining actual production resilience handlers.

Reason:

Verify retry and timeout execution under
controlled, repeatable conditions.

Trade-off:

Actual DNS, TCP, TLS and network conditions
are not independently verified.

### ADR-014 - Actual SQLite Integration Testing

Decision:

Use isolated file-backed SQLite databases
with actual migrations.

Reason:

Verify persistent storage and relational
integrity constraints.

Trade-off:

Database initialization adds execution
overhead compared with mocked repositories.

### ADR-015 - API Integration Testing

Decision:

Use WebApplicationFactory with controlled
external dependencies.

Reason:

Verify the real REST API request pipeline
and public response contracts.

Trade-off:

Infrastructure behaviour requires separate tests.

---

## 19. Risks and Mitigation

| Risk | Impact | Mitigation |
|---|---|---|
| Sales unavailable | Missing Sales documents | Partial result handling |
| Service unavailable | Missing Service documents | Partial result handling |
| Both systems unavailable | Search failure | HTTP 503 |
| Slow dependency | Increased latency | Timeout policies |
| Transient failure | Temporary unavailability | Bounded retries |
| Retry storm | Increased external load | Backoff and jitter |
| Invalid VIN | Unnecessary communication | Input validation |
| Incorrect external VIN | Invalid vehicle metadata | External response validation |
| Malformed JSON | Deserialization failure | Controlled source failure |
| Duplicate document IDs | Identity ambiguity | Source-specific identity |
| Database unavailable | Missing search history | Persistence tolerance |
| Invalid database data | Data integrity issue | Database constraints |
| Dependency registration error | Runtime failure | Startup validation and integration tests |
| Concurrent DbContext access | Database operation failure | Coordinated persistence |
| Client disconnect | Unnecessary processing | Cancellation propagation |
| Sensitive logging | Privacy risk | Bounded telemetry and logging review |
| Port conflict | Startup failure | Process inspection |
| AI-generated defects | Incorrect implementation | Review and automated verification |
| Response-body processing delays | Increased latency | Future full deadline enforcement |
| Missing telemetry exporters | Limited visibility | Future centralized observability |
| Shared test data | Unreliable tests | Isolated test databases and factories |

---

## 20. Future Enhancements

### 20.1 Frontend

Introduce a graphical client with:

- VIN search.
- Consolidated document list.
- Source indicators.
- Partial failure notifications.
- Document filtering.
- Document rendering.

### 20.2 Authentication and Authorization

Evaluate:

- OAuth 2.0.
- OpenID Connect.
- Role-based authorization.
- Dealership-specific access control.

### 20.3 Production Deployment

Potential options:

- Azure App Service.
- Azure Container Apps.
- AWS ECS.
- Containerized deployment.

### 20.4 Production Database

Evaluate:

- PostgreSQL.
- SQL Server.
- Azure SQL Database.
- Managed relational database services.

### 20.5 Advanced Resilience

Evaluate:

- Circuit breakers.
- Rate limiting.
- Concurrency limiting.
- Strict end-to-end deadlines.
- Complete response-body timeout coverage.
- Adaptive timeout policies.

### 20.6 Centralized Observability

Introduce:

- OpenTelemetry exporters.
- Centralized structured logs.
- Trace collection.
- Monitoring dashboards.
- Automated alerts.

### 20.7 CI/CD

Introduce automated pipelines for:

- Dependency restore.
- Compilation.
- Automated tests.
- Code coverage.
- Static analysis.
- Dependency security scanning.
- Artifact generation.
- Deployment.

### 20.8 Data Management

Evaluate:

- Retention policies.
- Encryption.
- Backup and recovery.
- Mandatory audit persistence.
- Identifier anonymization.

### 20.9 Performance Testing

Measure representative workloads:

- Concurrent request capacity.
- Throughput.
- Average latency.
- P95 latency.
- P99 latency.
- Retry overhead.
- External failure rates.
- Database contention.
- Resource utilization.

---

## 21. Assessment Requirement Traceability

| Requirement | Implementation | Verification |
|---|---|---|
| Unified VIN search | REST endpoint | Runtime success observed |
| Parallel external requests | Concurrent asynchronous retrieval | Unit tests reported passed |
| Sales System | Mock Sales API | Retrieval observed |
| Service System | Mock Service API | Retrieval observed |
| Consolidated document list | Aggregation service | Unit tests reported passed |
| Document source identification | DocumentDto.Source | Tests reported passed |
| Persistent database | SQLite SearchHistories | Integration tests reported passed |
| Client-side stub | HTTP examples and OpenAPI | Manual and integration verification |
| Architecture diagram | SystemDesign.md | Documented |
| Component responsibilities | SystemDesign.md | Documented |
| Data flow | Sequence diagrams | Documented |
| Technology justification | Technology selection section | Documented |
| Observability strategy | Logs, metrics and tracing | Implemented |
| GenAI design collaboration | Dedicated AI section | Documented |
| Core business logic tests | xUnit and Moq | 73 unit tests reported passed |
| REST integration | WebApplicationFactory | 18 tests reported passed |
| Database integration | Actual SQLite | 12 tests reported passed |
| HTTP resilience | Actual Polly pipeline | 20 tests awaiting confirmation |
| README instructions | Final README | Pending |
| AI Collaboration Narrative | Journal and README | Journal maintained; README pending |
| Assessment video | Technical walkthrough | Pending |

---

## 22. Final Quality Gates

Before submission, verify:

- The solution builds successfully.
- Dependencies restore successfully.
- Both application processes start.
- Normal VIN search returns six documents.
- Source identification is correct.
- Invalid VIN values are rejected.
- Successful empty responses remain valid.
- Partial failures preserve available documents.
- Total failures return HTTP 503.
- Concurrent execution tests pass.
- Cancellation tests pass.
- SQLite integration tests pass.
- Actual HTTP resilience tests pass.
- All automated tests pass together.
- Combined code coverage is reviewed.
- Database persistence is verified.
- Configuration is restored to success mode.
- Generated database files are excluded from Git.
- Generated test artifacts are excluded from Git.
- No credentials are committed.
- Sensitive logging risks are reviewed.
- Documentation matches implementation.
- README instructions are reproducible.
- AI collaboration evidence is accurate.
- The developer can explain the solution.
- Assessment video is completed.

---

## 23. Current Development Status

### Implemented Components

- Solution architecture.
- Domain entities.
- Application contracts.
- VIN validation.
- Document aggregation.
- Mock external APIs.
- Typed HTTP clients.
- SQLite persistence.
- EF Core migrations.
- REST API.
- Dependency injection.
- HTTP resilience configuration.
- Structured logging.
- Application metrics.
- Tracing instrumentation.
- Unit testing.
- REST API integration testing.
- SQLite integration testing.

### Reported Passing Tests

| Suite | Passed |
|---|---:|
| VIN validation | 43 |
| Document aggregation | 20 |
| Concurrency and cancellation | 10 |
| REST API integration | 18 |
| SQLite persistence | 12 |
| Total | 103 |

### Prepared for Verification

- HTTP resilience tests: 20.
- Expected cumulative test count: 123.

### Remaining Activities

- Verify HTTP resilience test results.
- Generate combined HTML coverage.
- Review uncovered business logic.
- Perform final source code review.
- Perform security and configuration review.
- Execute final running-process smoke tests.
- Complete README.
- Finalize AI Collaboration Narrative.
- Reconcile documentation.
- Record assessment video.

---

## 24. Conclusion

The Keyloop Unified Document Viewer provides
a backend solution for consolidated vehicle
document retrieval across two mocked
dealership systems.

Lightweight Clean Architecture separates
business logic, HTTP presentation,
external integrations and persistence.

Concurrent external operations reduce
unnecessary sequential waiting.

Independent source outcomes preserve
available documents during partial failures.

SQLite provides persistent search history
without duplicating externally owned
document metadata.

Bounded HTTP retries, timeout strategies,
structured logging, metrics and tracing
instrumentation support reliability
and maintainability.

Automated verification includes isolated
business logic tests, controlled concurrency
tests, real REST API integration and
actual SQLite persistence tests.

Dedicated HTTP resilience tests extend
verification to the real Infrastructure
client and Polly pipeline implementations.

The developer has reported 103 passing
automated tests.

Twenty additional HTTP resilience tests
have been prepared and require execution
confirmation.

Final coverage analysis, smoke testing,
documentation reconciliation and the
assessment video remain necessary before
submission.

Generative AI contributed to design,
implementation, debugging and automated
testing, while developer ownership and
actual verification remain essential
to final solution quality.
