# Keyloop Unified Document Viewer

## System Design Document

| Property | Details |
|---|---|
| Project | Keyloop Unified Document Viewer |
| Scenario | Scenario D |
| Business Domain | Operate |
| Implementation | Backend Service |
| Language | C# |
| Framework | ASP.NET Core Web API |
| Runtime | .NET 10 |
| Architecture | Lightweight Clean Architecture |
| Database | SQLite |
| ORM | Entity Framework Core |
| HTTP Resilience | Microsoft HTTP Resilience and Polly |
| Unit Testing | xUnit and Moq |
| Integration Testing | WebApplicationFactory, SQLite and controlled HTTP transport |
| Code Coverage | Coverlet and ReportGenerator |
| Automated Tests | 123 reported passed |
| Current Stage | Coverage and Final Engineering Review |

---

## Table of Contents

1. Project Overview
2. Scope
3. Functional Requirements
4. Non-Functional Requirements
5. Assumptions and Business Rules
6. REST API Contract
7. Technology Selection
8. System Architecture
9. Database Design
10. Observability
11. Scalability and Reliability
12. AI Collaboration
13. Testing Strategy
14. Mock External Systems
15. Configuration
16. Project Structure
17. Local Deployment
18. Architecture Decision Records
19. Risks and Mitigation
20. Future Enhancements
21. Assessment Requirement Traceability
22. Final Quality Gates
23. Development Status
24. Conclusion

---

## 1. Project Overview

### 1.1 Business Context

Automotive dealerships use multiple systems to
manage vehicle sales, service operations and
associated documents.

Vehicle-related documents may be distributed
across independent dealership applications.

Employees may need to access multiple systems
to obtain information about a single vehicle.

This fragmented workflow increases operational
effort and reduces convenience.

### 1.2 Problem Statement

Dealership employees require a unified mechanism
to retrieve vehicle-related documents without
independently accessing multiple applications.

The proposed solution retrieves document
metadata from the Sales System and Service
System using a Vehicle Identification Number.

Retrieved documents are consolidated into
one response with explicit source identification.

### 1.3 Project Objective

Build a reliable, maintainable and testable
backend service that:

- Accepts a VIN.
- Validates and normalizes input.
- Retrieves documents from two external systems.
- Initiates external requests concurrently.
- Consolidates successful responses.
- Identifies document sources.
- Handles partial external failures.
- Persists search history.
- Supports cancellation.
- Provides observability.
- Includes automated testing.
- Demonstrates responsible AI collaboration.

---

## 2. Scope

### 2.1 Selected Scenario

Scenario D - Unified Document Viewer.

Business domain:

Operate.

The backend service is selected as the
primary implementation layer.

### 2.2 In Scope

- REST API.
- VIN-based document search.
- VIN validation and normalization.
- Mock Sales System API.
- Mock Service System API.
- Concurrent external retrieval.
- Document aggregation.
- Source identification.
- Document sorting.
- Partial failure handling.
- Total failure handling.
- Persistent search history.
- SQLite.
- EF Core migrations.
- Typed HTTP clients.
- Dependency injection.
- Configurable retries and timeouts.
- Cancellation propagation.
- Structured logging.
- Application metrics.
- Custom tracing instrumentation.
- Request correlation.
- Basic health endpoint.
- OpenAPI documentation.
- HTTP request test harness.
- Unit testing.
- REST API integration testing.
- SQLite integration testing.
- HTTP resilience integration testing.
- Code coverage reporting.
- Technical documentation.

### 2.3 Out of Scope

- Full production frontend.
- Real dealership integrations.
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
- Production disaster recovery.
- Formal production workload testing.

These capabilities may be considered in future
development phases.

---

## 3. Functional Requirements

| ID | Requirement | Description |
|---|---|---|
| FR-01 | Unified search | Expose one VIN-based search endpoint |
| FR-02 | VIN validation | Reject invalid VIN formats |
| FR-03 | VIN normalization | Trim and uppercase VIN input |
| FR-04 | Sales integration | Retrieve Sales documents |
| FR-05 | Service integration | Retrieve Service documents |
| FR-06 | Concurrent retrieval | Start independent operations concurrently |
| FR-07 | Aggregation | Consolidate successful document responses |
| FR-08 | Source identification | Identify each originating system |
| FR-09 | Sorting | Return documents newest first |
| FR-10 | Partial failure | Preserve documents from healthy sources |
| FR-11 | Total failure | Return HTTP 503 when both systems fail |
| FR-12 | Empty results | Return successful empty document collections |
| FR-13 | Persistence | Attempt to persist completed valid searches |
| FR-14 | Persistence tolerance | Preserve documents when history writes fail |
| FR-15 | API documentation | Provide OpenAPI and HTTP request examples |
| FR-16 | Health monitoring | Expose basic application health information |
| FR-17 | Cancellation | Propagate request cancellation |
| FR-18 | Resilience | Retry eligible transient HTTP failures |
| FR-19 | Correlation | Provide request trace identifiers |

### 3.1 Document Sorting

Documents are ordered by:

1. CreatedAt descending.
2. Source ascending.
3. Id ascending.

Secondary sorting provides deterministic ordering
when timestamps are identical.

### 3.2 Partial Failure

When one external source fails, documents
retrieved successfully from the other source
remain available.

The response identifies the failed source.

### 3.3 Total Failure

When both external sources fail, the
application returns HTTP 503.

### 3.4 Search History

Completed valid searches attempt to persist:

- Normalized VIN.
- Search initiation timestamp.
- Retrieved document count.
- Overall search outcome.
- Sales outcome.
- Service outcome.
- Execution duration before persistence.

Search history is supporting operational data.

A persistence failure does not invalidate
otherwise successful document retrieval.

---

## 4. Non-Functional Requirements

### 4.1 Performance

- Execute independent external operations concurrently.
- Use asynchronous HTTP communication.
- Avoid unnecessary thread blocking.
- Avoid external document duplication.
- Record operation durations.
- Bound retries and HTTP pipeline timeouts.

Each source uses a three-second attempt timeout
and an eight-second total HTTP resilience
pipeline timeout by default.

These values do not represent a strict
end-to-end controller response deadline.

### 4.2 Reliability

- Handle source failures independently.
- Preserve available documents.
- Retry eligible transient failures.
- Bound retry attempts.
- Propagate caller cancellation.
- Handle history persistence failures separately.

### 4.3 Maintainability

- Separate business logic from infrastructure.
- Define clear component responsibilities.
- Apply dependency inversion.
- Use externalized configuration.
- Keep code readable.
- Avoid unnecessary abstraction.

### 4.4 Scalability

- Use stateless request processing.
- Use asynchronous external integrations.
- Manage HTTP handler lifetimes.
- Support future horizontal scaling.
- Evaluate database limitations before production.

### 4.5 Testability

- Define external dependency interfaces.
- Support isolated business logic testing.
- Support controlled failure simulation.
- Verify actual REST contracts.
- Verify real relational database behaviour.
- Verify actual HTTP resilience execution.

### 4.6 Observability

- Provide structured logs.
- Record search and source metrics.
- Record operation durations.
- Record external and persistence failures.
- Provide request correlation.
- Provide custom tracing instrumentation.

### 4.7 Security

- Validate incoming identifiers.
- Validate external response metadata.
- Use synthetic development data.
- Avoid unnecessary sensitive logging.
- Keep credentials outside source control.
- Externalize configuration.
- Evaluate production authentication and authorization.

### 4.8 Portability

The application runs locally using:

- .NET 10 SDK.
- SQLite.
- Standard NuGet dependencies.

A separate database server or paid cloud
subscription is not required.

---

## 5. Assumptions and Business Rules

### 5.1 VIN Format

A normalized VIN contains exactly
17 permitted alphanumeric characters.

The following letters are prohibited:

- I.
- O.
- Q.

Lowercase input is normalized to uppercase.

Surrounding whitespace is removed.

Malformed internal characters are not
silently repaired.

The implementation verifies format only.

### 5.2 External System Contract

The external systems expose REST APIs
returning document metadata.

Actual document binary content is outside
the selected assessment implementation.

### 5.3 Document Identity

Document identifiers are unique within
their originating source system.

Identifiers are not assumed to be globally unique.

Logical document identity consists of:

- DocumentSource.
- External document ID.

Duplicate IDs across different sources
are retained.

### 5.4 Source of Truth

External dealership systems remain authoritative
for document metadata.

Documents are retrieved on demand rather
than permanently duplicated locally.

### 5.5 Partial Success

Partial business success returns HTTP 200
with explicit failed-source information.

HTTP 206 is not used because it represents
HTTP partial-content semantics.

### 5.6 Empty Results

Successful empty collections are valid
source outcomes.

An unknown VIN may return HTTP 200
with zero documents.

### 5.7 Supporting Persistence

Search history satisfies the persistent
database requirement.

History is not assumed to be mandatory
compliance audit storage.

A mandatory audit requirement would require
reconsidering persistence failure behaviour.

### 5.8 Mock Deployment

The main API and MockApis run in separate
local application processes.

The two logical dealership mock systems
share the MockApis process.

### 5.9 Client Implementation

The backend is the selected implementation.

The client-side stub consists of:

- HTTP request examples.
- OpenAPI.
- Browser requests.
- cURL.

---

## 6. REST API Contract

### 6.1 Unified Document Search

Method:

GET

Endpoint:

/api/vehicles/{vin}/documents

Base URL:

http://localhost:5100

Example:

GET /api/vehicles/1HGCM82633A004352/documents

### 6.2 Request Parameter

| Parameter | Type | Required |
|---|---|---|
| vin | string | Yes |

### 6.3 Response Model

| Property | Type | Description |
|---|---|---|
| vin | string | Normalized VIN |
| status | string | Overall search outcome |
| totalDocuments | integer | Retrieved document count |
| isPartialResult | boolean | Partial success indicator |
| failedSources | array | Failed external sources |
| documents | array | Consolidated documents |

### 6.4 Document Model

| Property | Type |
|---|---|
| id | string |
| name | string |
| source | string |
| createdAt | datetime |

### 6.5 Successful Response

HTTP 200 OK.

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

HTTP 200 OK.

```json
{
  "vin": "1HGCM82633A004352",
  "status": "PartialSuccess",
  "totalDocuments": 1,
  "isPartialResult": true,
  "failedSources": ["Sales"],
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

HTTP 503 Service Unavailable.

```json
{
  "vin": "1HGCM82633A004352",
  "status": "Failed",
  "totalDocuments": 0,
  "isPartialResult": false,
  "failedSources": ["Sales", "Service"],
  "documents": []
}
```

### 6.8 Empty Successful Response

HTTP 200 OK.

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

HTTP 400 Bad Request.

Illustrative ProblemDetails response:

```json
{
  "title": "Invalid VIN",
  "status": 400,
  "detail": "VIN must contain exactly 17 permitted alphanumeric characters and must not contain I, O or Q."
}
```

ASP.NET Core may include additional
ProblemDetails properties.

### 6.10 HTTP Status Mapping

| Outcome | HTTP Status |
|---|---|
| Complete success | 200 OK |
| Partial success | 200 OK |
| Successful empty result | 200 OK |
| Invalid VIN | 400 Bad Request |
| Unknown route | 404 Not Found |
| Both external systems fail | 503 Service Unavailable |
| Unexpected application exception | 500 Internal Server Error |

### 6.11 Health Endpoint

GET /health

Provides a basic application availability check.

External API and database readiness checks
are not currently configured.

### 6.12 OpenAPI Endpoint

GET /openapi/v1.json

Available in the Development environment.

### 6.13 Request Correlation

The main API returns:

X-Trace-Id

This supports correlation between API responses
and application diagnostic information.

---

## 7. Technology Selection and Justification

### 7.1 ASP.NET Core Web API

Selected for:

- REST API support.
- Middleware.
- Dependency injection.
- Asynchronous processing.
- Configuration management.
- Structured logging.
- Integration testing.

### 7.2 C# and .NET 10

Selected for:

- Strong typing.
- Asynchronous programming.
- LINQ.
- Exception handling.
- Mature development ecosystem.
- Long-term runtime support.
- Automated testing support.

### 7.3 Lightweight Clean Architecture

Separates:

- Domain entities.
- Application business logic.
- HTTP presentation.
- External integrations.
- Persistence.

Supports independent component evolution
and dependency replacement.

### 7.4 SQLite

Provides persistent storage without a
separate database server.

Suitable for the assessment's local deployment.

A server-based database may be more appropriate
for production multi-instance workloads.

### 7.5 Entity Framework Core

Provides:

- Entity mapping.
- Database migrations.
- Fluent API configuration.
- Query support.
- Persistence implementation.

SQLite has limitations regarding asynchronous
database I/O.

This is accepted for local assessment execution.

### 7.6 IHttpClientFactory

Manages HTTP client creation and underlying
handler lifetimes.

Typed clients encapsulate source-specific
integration behaviour.

### 7.7 Task.WhenAll

Coordinates independently initiated
asynchronous external operations.

This reduces unnecessary sequential waiting.

Task.Run is not required for asynchronous HTTP I/O.

### 7.8 Polly and Microsoft HTTP Resilience

Provide:

- Bounded retry strategies.
- Per-attempt timeouts.
- Total pipeline timeouts.
- Exponential backoff.
- Jitter.
- Retry-After support.

The application uses a focused custom
resilience pipeline.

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

### 7.10 Testing Technologies

| Technology | Purpose |
|---|---|
| xUnit | Automated test execution |
| Moq | Dependency isolation |
| WebApplicationFactory | REST API integration |
| SQLite | Actual relational integration |
| HttpMessageHandler | Controlled HTTP transport |
| TaskCompletionSource | Controlled asynchronous testing |
| Coverlet | Coverage collection |
| ReportGenerator | Combined coverage reporting |

### 7.11 API Documentation

OpenAPI provides a machine-readable API contract.

HTTP examples provide a lightweight client harness.

### 7.12 Version Control

Git and GitHub provide:

- Source control.
- Incremental development history.
- Change traceability.
- Assessment repository submission.

### 7.13 AI-Assisted Development

ChatGPT supports design, implementation,
debugging, test development and documentation.

AI-generated proposals require technical
review and execution verification.

### 7.14 Alternatives and Trade-offs

| Selected | Alternative | Reason |
|---|---|---|
| Controllers | Minimal APIs | Explicit endpoint structure |
| Clean Architecture | Single project | Independent testability |
| SQLite | SQL Server | Simplified local setup |
| REST | GraphQL | Sufficient for VIN-based retrieval |
| Concurrent retrieval | Sequential retrieval | Reduced external waiting |
| Typed HTTP clients | Direct HttpClient construction | Managed handler lifetimes |
| Polly | Manual retries | Composable resilience strategies |
| ILogger | Serilog | Built-in logging is sufficient |
| Live retrieval | Cached documents | Avoid stale metadata |
| Local deployment | Cloud deployment | Assessment simplicity |
| HTTP test harness | Full frontend | Backend implementation focus |

---

## 8. System Architecture

### 8.1 Architectural Approach

The application follows lightweight
Clean Architecture.

Business logic depends on Application
interfaces rather than concrete Infrastructure
implementations.

Dependency injection connects contracts
to their implementations.

### 8.2 High-Level Architecture Diagram

```mermaid
flowchart TD
    CLIENT["Client / HTTP Test Harness"]

    subgraph APIHOST["Main API - Port 5100"]
        API["VehicleDocumentsController"]
        APP["DocumentAggregationService"]
        VAL["VinValidator"]
        SALESCLIENT["SalesApiClient"]
        SERVICECLIENT["ServiceApiClient"]
        REPO["SearchHistoryRepository"]
        EF["AppDbContext"]
        OBS["Logging / Metrics / Tracing"]
    end

    subgraph MOCKHOST["MockApis - Port 5101"]
        SALES["Mock Sales System"]
        SERVICE["Mock Service System"]
        STORE["Synthetic Document Store"]
    end

    DB[("SQLite Database")]

    CLIENT --> API
    API --> VAL
    API --> APP
    APP --> VAL

    APP --> SALESCLIENT
    APP --> SERVICECLIENT

    SALESCLIENT --> SALES
    SERVICECLIENT --> SERVICE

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
- HTTP request validation.
- Controller activation.
- HTTP status mapping.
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

- VIN validation and normalization.
- Business logic.
- External dependency interfaces.
- Concurrent source retrieval.
- Independent failure handling.
- Document aggregation.
- Document sorting.
- Search history coordination.
- Metrics and tracing instrumentation.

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
- Strongly typed business enumerations.
- Framework-independent domain representation.

Primary components:

- VehicleDocument.
- SearchHistory.
- DocumentSource.
- SearchStatus.

#### Infrastructure Layer

Responsibilities:

- External HTTP client implementation.
- Resilience pipeline configuration.
- External JSON deserialization.
- Response validation.
- Domain mapping.
- SQLite persistence.
- EF Core configuration.
- Database migrations.
- Infrastructure dependency registration.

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

- Simulate Sales and Service dealership systems.
- Return synthetic document metadata.
- Simulate normal response delays.
- Simulate empty results.
- Simulate external failures.
- Simulate timeouts.

#### UnitTests

Responsibilities:

- Verify VIN validation.
- Verify aggregation business logic.
- Verify concurrent operation initiation.
- Verify cancellation propagation.
- Verify repository interactions.

#### IntegrationTests

Responsibilities:

- Verify public REST contracts.
- Verify actual SQLite persistence.
- Verify actual HTTP client behaviour.
- Verify actual resilience strategies.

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

MockApis remains independent of the main
application projects.

### 8.5 Dependency Rules

- Domain has no project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- API depends on Application and Infrastructure.
- MockApis remains independent.
- UnitTests reference Application and Domain.
- IntegrationTests reference required production projects.

The production composition root is located
in the API project.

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

    C->>A: GET documents by VIN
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

    D->>D: Determine search status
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

    C->>A: Search documents by VIN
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

    D->>D: Determine PartialSuccess
    D->>D: Identify failed Sales source
    D->>R: Persist partial search history
    R-->>D: Persistence outcome
    D-->>A: Available documents
    A-->>C: HTTP 200 OK
```

### 8.8 Request Processing Flow

1. Client submits a VIN.
2. Controller validates the input.
3. Invalid input produces HTTP 400.
4. Valid input reaches Application.
5. VIN is normalized and validated.
6. Cancellation is checked.
7. Search instrumentation starts.
8. Both external operations begin.
9. Each operation executes its resilience policy.
10. Expected failures are handled independently.
11. Task.WhenAll coordinates completion.
12. Overall search status is determined.
13. Successful documents are consolidated.
14. Documents are sorted.
15. Search history is constructed.
16. Persistence is attempted.
17. Completion metrics and logs are recorded.
18. The controller maps the result to HTTP.

### 8.9 Application Contracts

ISalesApiClient:

Defines asynchronous Sales document retrieval.

IServiceApiClient:

Defines asynchronous Service document retrieval.

ISearchHistoryRepository:

Defines asynchronous search history persistence.

IDocumentAggregationService:

Defines unified document retrieval behaviour.

All asynchronous contracts support
CancellationToken propagation.

### 8.10 Dependency Injection

| Component | Lifetime |
|---|---|
| DocumentAggregationService | Scoped |
| SearchHistoryRepository | Scoped |
| AppDbContext | Scoped |
| SalesApiClient | Transient typed client |
| ServiceApiClient | Transient typed client |

IHttpClientFactory manages underlying
handler lifetimes.

### 8.11 Startup Dependency Validation

The application enables:

- ValidateScopes.
- ValidateOnBuild.

These settings help detect incorrect
dependency registrations and lifetimes.

Integration testing remains necessary
to verify runtime component activation.

### 8.12 Document Aggregation

Each external operation returns an
independent SourceResult.

The overall search status is determined
by the number of failed external sources.

| Failed Sources | SearchStatus |
|---:|---|
| 0 | Success |
| 1 | PartialSuccess |
| 2 | Failed |

Successful documents are mapped into
DocumentDto objects.

Source metadata is assigned according
to the actual originating operation.

### 8.13 REST API Implementation

VehicleDocumentsController exposes:

GET /api/vehicles/{vin}/documents

The controller handles HTTP concerns.

Business processing remains in Application.

ProblemDetails is used for invalid input
and unexpected error responses.

DocumentSource and SearchStatus are
serialized as readable strings.

### 8.14 Architecture Trade-offs

Layer separation adds projects and interfaces.

The trade-off is justified by:

- Independent component responsibilities.
- Testability.
- Replaceable integrations.
- Maintainable business logic.

Unnecessary distributed infrastructure
is intentionally avoided.

---

## 9. Database and Entity Design

### 9.1 Persistence Strategy

SQLite stores search history.

External systems remain the source of
truth for vehicle documents.

Documents are retrieved on demand.

### 9.2 VehicleDocument

| Property | Type | Description |
|---|---|---|
| Id | string | External document identifier |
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
| Id | Guid | Unique search identifier |
| Vin | string | Normalized VIN |
| SearchedAt | DateTimeOffset | Search initiation timestamp |
| TotalDocuments | int | Retrieved document count |
| Status | SearchStatus | Overall search outcome |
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

The public API serializes readable status strings.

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

External vehicle documents are not
persisted locally.

No document-related foreign key
relationships are required.

### 9.8 Database Constraints

- Id is the primary key.
- VIN is required.
- VIN length equals 17.
- TotalDocuments is non-negative.
- DurationMs is non-negative.
- Status is a supported enum value.
- Timestamp is required.
- Source outcome flags are required.

VIN index:

IX_SearchHistories_Vin

### 9.9 Repository Implementation

Application defines:

ISearchHistoryRepository

Infrastructure implements:

SearchHistoryRepository

The repository uses AppDbContext
and Entity Framework Core.

Application does not directly depend
on EF Core.

### 9.10 Database Migrations

The initial database schema is created
using the InitialCreate migration.

Migration files and the model snapshot
are included in source control.

Generated database files are excluded
from source control.

### 9.11 Database Location

Connection string:

Data Source=documentviewer.db

Relative database paths are resolved
against the API content root.

Expected database location:

src/Keyloop.DocumentViewer.Api/documentviewer.db

### 9.12 Persistence Ordering

Both external operations complete before
search history persistence is attempted.

AppDbContext is scoped and is not thread-safe.

The external operations do not independently
write through the shared DbContext.

### 9.13 Persistence Failure Handling

Search history failures are logged
and measured independently.

Successfully retrieved documents
remain available.

Caller cancellation is propagated.

### 9.14 Database Scalability

SQLite is appropriate for local assessment use.

Production limitations may include:

- Concurrent write contention.
- Local filesystem dependencies.
- Multi-instance deployment.
- Backup and recovery requirements.

Potential production alternatives:

- PostgreSQL.
- SQL Server.
- Azure SQL Database.

### 9.15 Database Verification

Actual SQLite tests use temporary
database files and existing migrations.

Independent write and read contexts
verify persisted records.

The 12 SQLite integration tests were
reported passed.

---

## 10. Observability

### 10.1 Observability Strategy

The application uses:

- Structured logging.
- Metrics.
- Tracing instrumentation.

These support diagnosis of external retrieval,
business outcomes and persistence failures.

### 10.2 Structured Logging

The main API uses JSON console logging.

Logs include UTC timestamps and scopes.

Recorded events include:

- Search initiation.
- Search completion.
- External operation initiation.
- External operation completion.
- Source operation duration.
- External failure information.
- Search outcome.
- Retrieved document count.
- Overall search duration.
- Persistence failures.

Expected integration exception types
are recorded.

Full VIN values are not intentionally
included in custom application logs.

Framework logging and diagnostic output
require additional production privacy review.

### 10.3 Logging Levels

| Level | Purpose |
|---|---|
| Information | Normal operation |
| Warning | Expected external failures |
| Error | Persistence and unexpected failures |

### 10.4 Request Correlation

The current .NET Activity trace identifier
is used where available.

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
| documentviewer.external.failures | Counter | Final external source failures |
| documentviewer.persistence.failures | Counter | Failed history writes |
| documentviewer.search.duration | Histogram | Completed search duration |
| documentviewer.external.duration | Histogram | Source operation duration |

Duration histograms use milliseconds.

### 10.6 Metric Dimensions

Bounded dimensions include:

- Document source.
- Search status.

VIN values are not metric dimensions.

This avoids unnecessary high-cardinality
telemetry labels.

External failure counters represent final
Application-observed source failures,
not individual retry attempts.

Initiated search counts may differ from
completed searches because of cancellation
or unexpected errors.

### 10.7 Custom Tracing

ActivitySource name:

Keyloop.DocumentViewer

Custom activities:

- DocumentSearch.
- FetchExternalDocuments.
- PersistSearchHistory.

An interested ActivityListener or telemetry
collector is required to collect custom activities.

Centralized trace export is not currently configured.

### 10.8 Tracing Diagram

```mermaid
flowchart TD
    REQUEST["ASP.NET Core Request"]
    SEARCH["DocumentSearch"]
    SALES["FetchExternalDocuments - Sales"]
    SERVICE["FetchExternalDocuments - Service"]
    PERSIST["PersistSearchHistory"]

    REQUEST --> SEARCH
    SEARCH --> SALES
    SEARCH --> SERVICE
    SEARCH --> PERSIST
```

### 10.9 Health Monitoring

GET /health

The endpoint provides basic application
availability information.

It does not independently verify:

- SQLite readiness.
- Sales API availability.
- Service API availability.

Separate readiness checks may be
introduced for production deployment.

### 10.10 Diagnostic Commands

```powershell
dotnet-counters ps
```

```powershell
$apiPid = (Get-NetTCPConnection -LocalPort 5100 -State Listen | Select-Object -First 1).OwningProcess

dotnet-counters monitor --process-id $apiPid --counters Keyloop.DocumentViewer
```

The API process must be running before
diagnostic attachment.

### 10.11 Observed Runtime Measurements

| Measurement | Observed Value |
|---|---:|
| Sales operation duration | 1133 ms |
| Service operation duration | 1295 ms |
| Overall search duration | 2732 ms |
| Retrieved documents | 6 |
| Overall status | Success |

These measurements represent one successful
observed runtime execution.

They are not formal benchmark results.

Overall duration includes application processing
and attempted database persistence.

SearchHistory.DurationMs is captured
before persistence.

### 10.12 Future Observability Improvements

- OpenTelemetry exporters.
- Centralized logging.
- Application Insights.
- Latency percentile dashboards.
- Dependency readiness checks.
- Retry attempt metrics.
- Cancellation metrics.
- Failure-rate alerting.
- Persistence failure alerts.

---

## 11. Scalability and Reliability

### 11.1 Concurrent External Processing

Both external operations begin before
their combined completion is awaited.

Task.WhenAll coordinates the independently
initiated operations.

### 11.2 Theoretical Latency Benefit

Configured normal mock delays:

Sales:

800 milliseconds.

Service:

1200 milliseconds.

Sequential external waiting:

800 + 1200 = 2000 milliseconds.

Concurrent external waiting:

max(800, 1200) = 1200 milliseconds.

Theoretical reduction:

40 percent.

These figures exclude initialization,
network overhead, application processing
and persistence.

They are not measured production
performance improvements.

### 11.3 Expected Failure Handling

Expected external failure categories:

- HttpRequestException.
- TimeoutException.
- Independent OperationCanceledException.
- JsonException.

Each source failure is handled independently.

Unexpected programming errors propagate.

### 11.4 Partial Failure

When one external source fails:

- Preserve successful documents.
- Set PartialSuccess.
- Identify the failed source.
- Attempt history persistence.
- Return HTTP 200.

### 11.5 Total Failure

When both external sources fail:

- Set Failed.
- Return an empty document collection.
- Identify both failed sources.
- Attempt history persistence.
- Return HTTP 503.

### 11.6 Cancellation

CancellationToken is propagated through:

- Controller.
- Application service.
- External HTTP clients.
- Repository.

Caller cancellation is not treated as
ordinary external unavailability.

Independent external cancellation can
produce a failed source outcome.

### 11.7 HTTP Client Management

IHttpClientFactory manages typed HTTP
clients and underlying handler lifetimes.

Each external system has separately
configurable integration behaviour.

### 11.8 Timeout Strategy

| Setting | Default |
|---|---:|
| Per-attempt timeout | 3 seconds |
| Total pipeline timeout | 8 seconds |

The total timeout wraps the retry strategy.

The per-attempt timeout constrains
individual HTTP pipeline attempts.

The default HttpClient timeout is disabled
to avoid competing timeout policies.

Polly TimeoutRejectedException is translated
into System.TimeoutException in Infrastructure.

The Application layer remains independent of Polly.

The resilience timeout does not guarantee
a strict end-to-end controller deadline.

Response-body buffering, JSON processing,
Application logic and persistence are
not all covered by the resilience timeout.

### 11.9 Retry Strategy

Maximum retries:

One.

Maximum attempts:

Two, including the initial attempt.

Retryable outcomes:

- HttpRequestException.
- Eligible Polly attempt timeout.
- HTTP 408.
- HTTP 429.
- HTTP 500.
- HTTP 502.
- HTTP 503.
- HTTP 504.

Non-retryable outcomes:

- Permanent HTTP client errors.
- Caller cancellation.
- Malformed external JSON.
- External response validation errors.

Configuration:

- Initial delay: 200 milliseconds.
- Exponential backoff.
- Jitter enabled.
- Retry-After support enabled.

Retry delays remain subject to
the total pipeline timeout.

### 11.10 Resilience Pipeline

```mermaid
flowchart TD
    CLIENT["Typed HTTP Client"]
    TOTAL["Total Timeout - 8 seconds"]
    RETRY["Retry - Maximum one retry"]
    ATTEMPT["Per-attempt Timeout - 3 seconds"]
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
    P->>P: Apply retry delay
    P->>H: Retry attempt
    H-->>P: HTTP 200
    P-->>C: Successful response
    C->>C: Deserialize and validate documents
```

### 11.12 Retry Trade-offs

Retries can improve transient failure recovery.

They may also increase:

- Latency.
- Network traffic.
- External system load.
- Resource consumption.

Bounded attempts, backoff and jitter
reduce these risks.

### 11.13 Scalability Strategy

Potential production improvements:

- Horizontal application scaling.
- Load balancing.
- Server-based database.
- External dependency rate limiting.
- Circuit breakers.
- Concurrency limits.
- Centralized observability.
- Distributed caching where appropriate.

These improvements should be based on
measured workload requirements.

### 11.14 Security Considerations

Current controls:

- VIN input validation.
- External response validation.
- Synthetic data.
- Externalized configuration.
- Bounded metric dimensions.
- Reduced unnecessary sensitive logging.

Production requirements:

- HTTPS.
- Authentication.
- Authorization.
- Trusted external endpoints.
- Secret management.
- Data retention policies.
- Stored identifier access controls.
- Request rate limiting.
- Security monitoring.

The current assessment is not a fully
hardened production deployment.

---

## 12. AI Collaboration in System Design

### 12.1 Objective

Generative AI supports architectural
exploration, implementation, debugging
and automated verification.

The developer retains responsibility for
technical decisions and final correctness.

### 12.2 Requirement Analysis

AI-assisted discussions compared the
available assessment scenarios.

Scenario D was selected to demonstrate:

- Backend architecture.
- External integration.
- Concurrent programming.
- Persistence.
- Reliability.
- Observability.
- Automated testing.

### 12.3 Architecture Exploration

Alternatives considered:

- Single-project versus layered architecture.
- Sequential versus concurrent retrieval.
- SQLite versus server-based databases.
- Live retrieval versus local duplication.
- Local versus cloud deployment.

### 12.4 AI-Assisted Decisions

AI contributed to:

- REST API contracts.
- Domain modelling.
- Component responsibilities.
- Database schema.
- External client abstractions.
- Concurrent retrieval.
- Failure handling.
- Retry and timeout policies.
- Observability.
- Automated test design.
- Coverage reporting.

### 12.5 Assumptions

Ambiguous requirements were addressed through
documented assumptions for:

- VIN format validation.
- Partial failure.
- Total failure.
- Search history persistence.
- Source-specific document identity.
- Local deployment.
- Synthetic data.
- Client-side test harness.

### 12.6 Verification Strategy

AI-generated proposals are evaluated through:

- Requirement traceability.
- Architecture review.
- Compilation.
- Runtime execution.
- Debugging.
- Unit tests.
- REST integration tests.
- SQLite integration tests.
- HTTP resilience integration tests.
- Code coverage analysis.

Expected AI-generated outputs are not
treated as measured evidence.

### 12.7 Observed Engineering Correction

Initial controller activation failed because
IDocumentAggregationService could not be resolved.

Dependency registration was reviewed.

The scoped aggregation service registration
was included in the API composition root.

A subsequent successful search demonstrated
working dependency resolution.

Startup dependency validation was introduced.

### 12.8 Additional Engineering Lessons

The unit test project setup was revisited
after discovering it had not been created.

Timeout documentation was corrected to
distinguish HTTP pipeline timeouts from
end-to-end controller deadlines.

Mocked business logic tests were extended
with actual Infrastructure verification.

Coverage analysis distinguishes executed code
from verified business correctness.

### 12.9 Developer Ownership

The developer is responsible for:

- Understanding requirements.
- Understanding generated code.
- Evaluating technical decisions.
- Running and debugging the application.
- Executing automated tests.
- Recording actual results.
- Maintaining documentation.
- Explaining the architecture.

### 12.10 Implementation Status

| Component | Verification |
|---|---|
| Solution architecture | Established |
| Domain entities | Implemented |
| Application contracts | Implemented |
| VIN validator | Implemented and tested |
| Aggregation service | Implemented and tested |
| Mock APIs | Implemented |
| Typed HTTP clients | Implemented and tested |
| REST API | Runtime and integration verification |
| SQLite persistence | Integration tests reported passed |
| EF Core migrations | Integration tests reported passed |
| Polly retries | Integration tests reported passed |
| Timeout policies | Integration tests reported passed |
| Cancellation | Unit and integration tests reported passed |
| Structured logging | Implemented |
| Application metrics | Implemented |
| Custom tracing | Instrumentation implemented |
| Centralized tracing | Not configured |
| Unit tests | 73 reported passed |
| Integration tests | 50 reported passed |
| Total automated tests | 123 reported passed |
| Coverage reporting procedure | Prepared |
| Actual coverage measurements | Pending report review |
| Final engineering review | Pending |
| Final README | Pending |
| Assessment video | Pending |

### 12.11 AI Collaboration Evidence

AI-Collaboration.md records:

- AI contributions.
- Development sessions.
- Engineering decisions.
- Debugging activities.
- Corrections.
- Verification results.
- Limitations.

README.md will contain the dedicated
AI Collaboration Narrative.

---

## 13. Testing Strategy

### 13.1 Testing Objectives

Verify:

- Input validation.
- Document aggregation.
- Source identification.
- Failure handling.
- Concurrent execution.
- Cancellation propagation.
- Public REST contracts.
- Database persistence.
- Database integrity.
- Actual HTTP resilience.
- External response validation.

### 13.2 Testing Pyramid

```mermaid
flowchart TD
    E2E["Running-process Smoke Tests"]
    INT["Integration Tests - 50"]
    UNIT["Unit Tests - 73"]

    E2E --> INT
    INT --> UNIT
```

Unit tests verify isolated business logic.

Integration tests verify interactions and
actual selected Infrastructure behaviour.

Running-process smoke tests verify the
combined application environment.

### 13.3 Testing Technologies

- xUnit.
- Moq.
- WebApplicationFactory.
- SQLite.
- TaskCompletionSource.
- Controlled HttpMessageHandler.
- NullLogger.
- Coverlet.
- ReportGenerator.

### 13.4 Unit Test Project

Project:

Keyloop.DocumentViewer.UnitTests

References:

- Application.
- Domain.

Unit tests do not require real external
HTTP services or SQLite.

### 13.5 Test Design Principles

- Arrange, Act, Assert.
- Descriptive names.
- Independent test initialization.
- Controlled synthetic datasets.
- Explicit expected outcomes.
- Meaningful assertions.
- Dependency interaction verification.
- Bounded asynchronous waits.
- Isolated test resources.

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

| No. | Scenario |
|---:|---|
| 1 | Both sources succeed |
| 2 | Sales source fails |
| 3 | Service source fails |
| 4 | Both sources fail |
| 5 | Both return empty collections |
| 6 | One returns an empty collection |
| 7 | Newest-first sorting |
| 8 | Deterministic secondary sorting |
| 9 | Duplicate IDs across sources |
| 10 | Correct source mapping |
| 11 | Invalid VIN |
| 12 | Null request |
| 13 | VIN normalization |
| 14 | Successful search history |
| 15 | Partial search history |
| 16 | Failed search history |
| 17 | Persistence failure tolerance |
| 18 | External timeout |
| 19 | Invalid JSON |
| 20 | Unexpected exception propagation |

Reported result:

20 passed.

### 13.8 Unit Test Isolation

```mermaid
flowchart TD
    TEST["xUnit Test"]
    SUT["DocumentAggregationService"]
    SALES["Mock Sales API Client"]
    SERVICE["Mock Service API Client"]
    REPO["Mock Repository"]
    LOGGER["NullLogger"]

    TEST --> SUT
    SUT --> SALES
    SUT --> SERVICE
    SUT --> REPO
    SUT --> LOGGER
```

The actual aggregation service is tested.

Dependencies provide controlled behaviour.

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
| 6 | Cancellation token reaches APIs |
| 7 | Cancellation token reaches repository |
| 8 | Independent external cancellation |
| 9 | Cancellation during persistence |
| 10 | Persistence ordering |

Reported result:

10 passed.

### 13.10 Deterministic Concurrency Verification

TaskCompletionSource controls asynchronous
operation initiation and completion.

Both operations must start before either
operation is allowed to complete.

```mermaid
sequenceDiagram
    participant T as Unit Test
    participant A as Aggregation Service
    participant S as Sales Mock
    participant V as Service Mock

    T->>A: Start SearchAsync

    par Sales operation
        A->>S: Start retrieval
        S-->>T: Started signal
    and Service operation
        A->>V: Start retrieval
        V-->>T: Started signal
    end

    T->>T: Verify both operations started
    T->>T: Verify responses remain pending

    T->>S: Release Sales response
    T->>V: Release Service response

    S-->>A: Sales documents
    V-->>A: Service documents

    A-->>T: Consolidated response
```

A sequential implementation would prevent
the second operation from starting while
the first remains pending.

A five-second safety timeout prevents
indefinite test waits.

The timeout is not an application
performance requirement.

### 13.11 Cancellation Verification

Tests cover:

- Pre-cancelled requests.
- Cancellation during external retrieval.
- Cancellation during persistence.
- Original token propagation.
- Independent external cancellation.

Controlled operations are released through
finally blocks where appropriate.

### 13.12 Persistence Ordering

Repository invocation must occur after
both external operations complete.

This ensures complete source outcome
information is available.

### 13.13 REST API Integration Tests

Project:

Keyloop.DocumentViewer.IntegrationTests

Components:

- CustomWebApplicationFactory.
- VehicleDocumentsControllerTests.

The real ASP.NET Core application is
hosted using WebApplicationFactory.

ConfigureTestServices replaces external
API clients and repository dependencies.

The actual controller, middleware,
Application service and JSON serialization
remain active.

```mermaid
flowchart TD
    TEST["xUnit Integration Test"]
    FACTORY["WebApplicationFactory"]
    PIPELINE["ASP.NET Core Pipeline"]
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
| 10 | Both sources fail |
| 11 | Simulated timeout |
| 12 | Persistence failure |
| 13 | Unexpected exception |
| 14 | Health endpoint |
| 15 | OpenAPI contract |
| 16 | Trace header |
| 17 | Unknown route |
| 18 | Repository interaction |

Reported result:

18 passed.

### 13.14 SQLite Integration Tests

Components:

- SqliteTestDatabase.
- SearchHistoryRepositoryTests.

Each test creates an isolated temporary
SQLite database.

Actual application migrations are applied
using Database.MigrateAsync.

The tests retain:

- AppDbContext.
- SearchHistoryRepository.
- SearchHistoryConfiguration.
- EF Core migrations.
- SQLite provider.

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
| 5 | Multiple searches for one VIN |
| 6 | Persistence across connections |
| 7 | VIN length constraint |
| 8 | Non-negative document count |
| 9 | Non-negative duration |
| 10 | Valid SearchStatus constraint |
| 11 | Primary key uniqueness |
| 12 | Pre-cancelled persistence |

Separate DbContext instances verify
actual persisted records.

Temporary files isolate tests from the
application database.

Reported result:

12 passed.

### 13.15 HTTP Resilience Integration Tests

Components:

- ControlledHttpMessageHandler.
- ResilienceTestHost.
- ExternalApiResilienceTests.

The actual Infrastructure registration,
typed HTTP clients and Polly policies
remain active.

Only the primary HTTP transport is replaced.

```mermaid
flowchart TD
    TEST["xUnit Integration Test"]
    HOST["ResilienceTestHost"]
    DI["Production AddInfrastructure"]
    CLIENT["Actual Typed HTTP Client"]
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

The controlled handler provides:

- Synthetic HTTP responses.
- Network exception simulation.
- Cancellable delays.
- HTTP attempt counting.
- Request URI recording.

| No. | Scenario | Expected Attempts |
|---:|---|---:|
| 1 | Successful Sales request | 1 |
| 2 | Successful Service request | 1 |
| 3 | HTTP 503 followed by recovery | 2 |
| 4 | Service transient failure recovery | 2 |
| 5 | Retry exhaustion | 2 |
| 6 | HTTP 400 | 1 |
| 7 | HTTP 401 | 1 |
| 8 | HTTP 404 | 1 |
| 9 | HTTP 429 recovery | 2 |
| 10 | Network failure recovery | 2 |
| 11 | Retry disabled | 1 |
| 12 | Attempt timeout recovery | 2 |
| 13 | Both attempts time out | 2 |
| 14 | Total timeout during retry delay | 1 |
| 15 | Pre-cancelled operation | 0 |
| 16 | Cancellation during request | 1 |
| 17 | Malformed JSON | 1 |
| 18 | External VIN mismatch | 1 |
| 19 | Successful empty response | 1 |
| 20 | Correct endpoint and source | 1 |

The timeout tests use pending operations
that observe cancellation tokens.

Actual resilience strategies enforce
configured timeouts.

Shorter timeout values are used during testing.

Reported result:

20 passed.

### 13.16 Code Coverage

Coverlet collects coverage from the
unit and integration test projects.

ReportGenerator merges coverage files
into a consolidated HTML report.

Coverage configuration:

coverlet.runsettings

Coverage scope:

- Project production assemblies.
- Excludes test assemblies.
- Excludes code marked with GeneratedCodeAttribute.

A fresh coverage run avoids merging
stale reports from earlier development stages.

Expected report formats:

- HTML.
- TextSummary.
- MarkdownSummary.
- Cobertura.
- Badges.

Coverage evaluation includes:

- Line coverage.
- Branch coverage.
- Assembly-level coverage.
- Class-level coverage.
- Uncovered code paths.

Internal engineering targets:

| Coverage Metric | Target |
|---|---:|
| Overall production line coverage | 85% |
| Overall branch coverage | 80% |
| Application line coverage | 90% |
| Aggregation service line coverage | 95% |

These are project-specific engineering goals,
not official Keyloop requirements.

### Actual Coverage Measurements

| Metric | Result |
|---|---|
| Overall line coverage | Pending report review |
| Overall branch coverage | Pending report review |
| API line coverage | Pending report review |
| Application line coverage | Pending report review |
| Domain line coverage | Pending report review |
| Infrastructure line coverage | Pending report review |
| MockApis coverage | Not yet established |

Assemblies that are not loaded by the tests
may be absent from coverage output.

An absent assembly must not be treated
as fully covered.

### 13.17 Automated Test Summary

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

### 13.18 Testing Limitations

The current automated test suites do not
independently verify every production concern.

Outstanding limitations:

- DNS resolution.
- TCP and TLS behaviour.
- Real network packet loss.
- Real external server availability.
- High-concurrency database workloads.
- Production workload scalability.
- Full response-body timeout coverage.
- Strict end-to-end execution deadlines.
- Complete production security behaviour.
- Database backup and recovery.

A final running-process smoke test is
necessary before submission.

### 13.19 Preliminary Coverage Gap Review

Potential additional verification areas:

| Component | Potential Gap |
|---|---|
| SalesApiClient | Null JSON responses |
| ServiceApiClient | Malformed external metadata |
| External clients | Missing document ID |
| External clients | Missing document name |
| External clients | Null documents in response |
| DependencyInjection | Invalid configuration values |
| DocumentViewerMetrics | Emitted counter and histogram values |
| DocumentViewerTracing | Activity tags and statuses |
| MockApis | Simulation endpoint behaviour |

These are preliminary review candidates.

Actual uncovered lines and branches must
be established from the generated report.

Additional tests should prioritize business
impact and meaningful verification.

---

## 14. Mock External System Design

### 14.1 Mock Application

Project:

Keyloop.DocumentViewer.MockApis

Base URL:

http://localhost:5101

The application hosts two logical systems.

### 14.2 Sales Endpoint

GET /api/sales/documents/{vin}

Normal response delay:

800 milliseconds.

### 14.3 Service Endpoint

GET /api/service/documents/{vin}

Normal response delay:

1200 milliseconds.

### 14.4 External Response Model

| Property | Type |
|---|---|
| id | string |
| vin | string |
| name | string |
| createdAt | datetime |

Infrastructure validates and maps these
responses into VehicleDocument entities.

### 14.5 Synthetic Dataset

Sample VIN:

1HGCM82633A004352

| ID | Name | Source | CreatedAt |
|---|---|---|---|
| SAL-001 | Purchase Invoice | Sales | 2025-01-12 |
| SAL-002 | Sales Agreement | Sales | 2025-01-13 |
| SAL-003 | Delivery Receipt | Sales | 2025-01-15 |
| SER-001 | Service History | Service | 2025-06-20 |
| SER-002 | Repair Invoice | Service | 2025-08-10 |
| SER-003 | Maintenance Report | Service | 2025-11-15 |

Normal expected result:

Six documents.

### 14.6 Unknown VIN

Example:

1HGCM82633A004353

Expected successful result:

Zero documents.

### 14.7 Simulation Modes

| Mode | Behaviour |
|---|---|
| success | Return matching documents |
| empty | Return an empty collection |
| failure | Return HTTP 503 |
| timeout | Delay response by 10 seconds |

Unsupported modes return HTTP 400.

### 14.8 Failure Scenario Matrix

| Sales Mode | Service Mode | Status | HTTP | Documents |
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

These are expected outcomes for the
configured sample VIN.

### 14.9 Mock Limitations

Both logical systems share a process.

Independent process-level failure isolation
is not simulated.

The failure mode always fails.

Controlled HTTP transport tests provide
transient failure followed by recovery.

---

## 15. Configuration Design

### 15.1 Configuration Strategy

Infrastructure binds strongly typed
external API configuration.

Configuration is validated during
application initialization.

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
external API configuration.

### 15.3 Configuration Validation

Validation includes:

- Absolute external endpoint URLs.
- HTTP or HTTPS schemes.
- Positive per-attempt timeouts.
- Total timeout not less than attempt timeout.
- Supported retry counts.
- Positive retry delay.
- Supported simulation modes.

### 15.4 Configuration Changes

Restart the main API after modifying
simulation modes or resilience settings
for manual testing.

### 15.5 Test Configuration

HTTP resilience tests use isolated configuration.

Typical test values:

| Setting | Production | Tests |
|---|---:|---:|
| Attempt timeout | 3 seconds | 1 second |
| Total timeout | 8 seconds | 8 seconds |
| Maximum retries | 1 | 1 |
| Initial retry delay | 200 ms | 100 ms |

Individual tests override values where required.

Production configuration remains unchanged.

### 15.6 Environment Separation

Local development:

- Synthetic data.
- Local mock endpoints.
- Local SQLite storage.

Production would require:

- Secure external endpoints.
- Managed credentials.
- Authentication and authorization.
- Appropriate database infrastructure.
- Restricted diagnostic access.

---

## 16. Project Structure

```text
KeyLoopAssignment/
|
|-- docs/
|   |-- AI-Collaboration.md
|   |-- SystemDesign.md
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
|-- coverlet.runsettings
|-- .gitignore
|-- Keyloop.DocumentViewer.slnx
|-- README.md
```

Generated build directories, database files
and test result artifacts are excluded
from this simplified repository structure.

The coverage configuration is part of Step 5.7
and should be committed after local verification.

---

## 17. Local Deployment and Execution

### 17.1 Prerequisites

- .NET 10 SDK.
- Git.
- Visual Studio Code or equivalent IDE.
- EF Core CLI tools.
- NuGet package access.

Optional diagnostic tools:

- dotnet-counters.
- dotnet-trace.

Coverage reporting tool:

- ReportGenerator.

### 17.2 Restore Dependencies

```powershell
dotnet restore
```

### 17.3 Build Solution

```powershell
dotnet build
```

### 17.4 Initialize SQLite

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

### 17.7 Local Deployment Diagram

```mermaid
flowchart TD
    CLIENT["HTTP Client"]

    subgraph LOCAL["Local Development Environment"]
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

### 17.8 Successful Manual Search

```powershell
curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004352/documents
```

Expected result:

- HTTP 200.
- Success.
- Six documents.
- Three Sales documents.
- Three Service documents.
- No failed sources.

### 17.9 Unknown VIN

```powershell
curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004353/documents
```

Expected:

HTTP 200 with zero documents.

### 17.10 Invalid VIN

```powershell
curl.exe -i http://localhost:5100/api/vehicles/ABC123/documents
```

Expected:

HTTP 400.

### 17.11 Health Endpoint

```powershell
curl.exe -i http://localhost:5100/health
```

### 17.12 OpenAPI

```powershell
curl.exe http://localhost:5100/openapi/v1.json
```

### 17.13 Execute All Tests

```powershell
dotnet test
```

Reported cumulative result:

123 passed.

### 17.14 Execute Unit Tests

```powershell
dotnet test tests/Keyloop.DocumentViewer.UnitTests
```

### 17.15 Execute Integration Tests

```powershell
dotnet test tests/Keyloop.DocumentViewer.IntegrationTests
```

### 17.16 Execute SQLite Tests

```powershell
dotnet test --filter "FullyQualifiedName~SearchHistoryRepositoryTests"
```

### 17.17 Execute HTTP Resilience Tests

```powershell
dotnet test --filter "FullyQualifiedName~ExternalApiResilienceTests"
```

### 17.18 Install ReportGenerator

```powershell
dotnet tool install --global dotnet-reportgenerator-globaltool
```

### 17.19 Generate Fresh Coverage

From the solution root:

```powershell
$coverageRun = Join-Path (Get-Location).Path ("TestResults/CoverageRun-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
```

Unit test coverage:

```powershell
dotnet test tests/Keyloop.DocumentViewer.UnitTests --collect:"XPlat Code Coverage" --settings coverlet.runsettings --results-directory "$coverageRun/UnitTests" --logger "trx;LogFileName=UnitTests.trx"
```

Integration test coverage:

```powershell
dotnet test tests/Keyloop.DocumentViewer.IntegrationTests --collect:"XPlat Code Coverage" --settings coverlet.runsettings --results-directory "$coverageRun/IntegrationTests" --logger "trx;LogFileName=IntegrationTests.trx"
```

Verify both test executions succeed before
generating the combined report.

### 17.20 Generate Combined HTML Report

```powershell
$coverageFiles = @(Get-ChildItem -Path $coverageRun -Recurse -Filter coverage.cobertura.xml)

if ($coverageFiles.Count -ne 2) {
    throw "Expected two coverage files."
}

$reports = ($coverageFiles | ForEach-Object { $_.FullName }) -join ";"

$reportDirectory = Join-Path $coverageRun "CoverageReport"

reportgenerator "-reports:$reports" "-targetdir:$reportDirectory" "-reporttypes:Html;TextSummary;MarkdownSummary;Cobertura;Badges" "-assemblyfilters:+Keyloop.DocumentViewer.*;-Keyloop.DocumentViewer.UnitTests;-Keyloop.DocumentViewer.IntegrationTests" "-title:Keyloop Unified Document Viewer - Code Coverage"
```

### 17.21 View Coverage Report

```powershell
Start-Process (Join-Path $reportDirectory "index.html")
```

### 17.22 View Coverage Summary

```powershell
Get-Content (Join-Path $reportDirectory "Summary.txt")
```

### 17.23 Generated Artifact Management

Generated artifacts include:

- bin.
- obj.
- SQLite database files.
- TestResults.
- CoverageReport.
- TRX results.
- Generated coverage files.

Generated artifacts should not be
committed to the source repository.

Coverage configuration and a concise verified
summary may be committed.

### 17.24 Port Conflict Troubleshooting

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

Demonstrate REST APIs, integration,
concurrency, persistence and reliability.

Trade-off:

A full graphical frontend is not implemented.

### ADR-002 - Lightweight Clean Architecture

Decision:

Separate API, Application, Domain
and Infrastructure.

Reason:

Independent responsibilities and testability.

Trade-off:

Additional projects and interfaces.

### ADR-003 - SQLite Persistence

Decision:

Persist search history in SQLite.

Reason:

Persistent local storage without a database server.

Trade-off:

Limitations for distributed and
highly concurrent workloads.

### ADR-004 - Live External Retrieval

Decision:

Retrieve external documents on demand.

Reason:

Avoid stale document duplication.

Trade-off:

Search availability depends on external systems.

### ADR-005 - Concurrent Retrieval

Decision:

Use independently initiated asynchronous
operations coordinated through Task.WhenAll.

Reason:

Reduce unnecessary external waiting.

Trade-off:

Requires careful failure and cancellation handling.

### ADR-006 - Partial Success

Decision:

Return HTTP 200 with PartialSuccess.

Reason:

Preserve available documents.

Trade-off:

Clients must inspect status and failedSources.

### ADR-007 - Supporting Persistence

Decision:

Preserve documents when search history writes fail.

Reason:

History is supporting operational information.

Trade-off:

Some completed searches may not be persisted.

### ADR-008 - Typed HTTP Clients

Decision:

Use separate Sales and Service HTTP clients.

Reason:

Encapsulate source-specific integration behaviour.

Trade-off:

Some implementation logic is duplicated.

### ADR-009 - Bounded Resilience

Decision:

Use one retry, per-attempt timeouts
and total pipeline timeouts.

Reason:

Improve recovery while bounding retry overhead.

Trade-off:

Retries increase latency and dependency traffic.

### ADR-010 - Local Observability

Decision:

Use built-in .NET diagnostic capabilities.

Reason:

Avoid unnecessary monitoring infrastructure.

Trade-off:

Centralized telemetry export is not configured.

### ADR-011 - Controlled Concurrency Testing

Decision:

Use TaskCompletionSource.

Reason:

Verify operation ordering without
fixed elapsed-time assertions.

Trade-off:

Requires careful asynchronous cleanup.

### ADR-012 - Source-Specific Document Identity

Decision:

Retain identical document IDs across sources.

Reason:

External IDs are not globally unique.

Trade-off:

Consumers must consider both source and ID.

### ADR-013 - Controlled HTTP Transport Testing

Decision:

Replace the primary transport while retaining
production HTTP resilience handlers.

Reason:

Verify actual retry and timeout behaviour
under repeatable conditions.

Trade-off:

Actual DNS, TCP and TLS are not verified.

### ADR-014 - Actual SQLite Integration Testing

Decision:

Use isolated file-backed SQLite databases
and committed migrations.

Reason:

Verify actual relational storage and constraints.

Trade-off:

Database initialization adds test overhead.

### ADR-015 - REST API Integration Testing

Decision:

Use WebApplicationFactory with controlled
external dependencies.

Reason:

Verify real ASP.NET Core request processing.

Trade-off:

Actual Infrastructure behaviour requires
separate integration tests.

### ADR-016 - Coverage-Based Engineering Review

Decision:

Use Coverlet and ReportGenerator to
measure combined production coverage.

Reason:

Identify meaningful uncovered code paths
and support final engineering verification.

Trade-off:

Coverage percentages cannot independently
guarantee correctness.

---

## 19. Risks and Mitigation

| Risk | Impact | Mitigation |
|---|---|---|
| Sales unavailable | Missing Sales documents | Partial success |
| Service unavailable | Missing Service documents | Partial success |
| Both systems unavailable | Search failure | HTTP 503 |
| Slow external dependency | Increased latency | Timeout policies |
| Transient failure | Temporary failure | Bounded retry |
| Retry storm | Increased dependency load | Backoff and jitter |
| Invalid VIN | Unnecessary external communication | Input validation |
| Incorrect external VIN | Invalid vehicle metadata | Response validation |
| Malformed JSON | Integration failure | Independent source handling |
| Duplicate document IDs | Identity ambiguity | Source-specific identity |
| Database unavailable | Missing history | Persistence tolerance |
| Invalid database data | Integrity failure | Database constraints |
| DI registration error | Runtime failure | Startup validation and tests |
| Concurrent DbContext access | Database failure | Coordinated persistence |
| Client disconnect | Unnecessary processing | Cancellation propagation |
| Sensitive logging | Privacy risk | Logging review |
| Port conflict | Local startup failure | Process inspection |
| AI-generated defects | Incorrect behaviour | Review and automated testing |
| Unbounded response processing | Increased latency | Future deadline enforcement |
| Missing centralized telemetry | Limited production visibility | Future OpenTelemetry integration |
| Shared test state | Unreliable results | Isolated resources |
| Missing coverage assemblies | Misleading coverage interpretation | Explicit scope review |

---

## 20. Future Enhancements

### 20.1 Frontend

Introduce a graphical client supporting:

- VIN search.
- Consolidated document display.
- Source indicators.
- Partial failure notifications.
- Filtering.
- Document rendering.

### 20.2 Authentication and Authorization

Evaluate:

- OAuth 2.0.
- OpenID Connect.
- Role-based authorization.
- Dealership-specific access controls.

### 20.3 Production Deployment

Evaluate:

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
- Full response-body timeout coverage.
- Adaptive timeout policies.

### 20.6 Centralized Observability

Introduce:

- OpenTelemetry exporters.
- Centralized structured logs.
- Distributed trace collection.
- Monitoring dashboards.
- Automated alerting.

### 20.7 CI/CD

Introduce automated pipelines for:

- Dependency restoration.
- Compilation.
- Automated testing.
- Coverage reporting.
- Static analysis.
- Security scanning.
- Artifact generation.
- Deployment.

### 20.8 Data Management

Evaluate:

- Search history retention.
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
| Unified VIN search | REST search endpoint | Runtime and integration verification |
| Parallel external requests | Task.WhenAll coordination | Concurrency tests reported passed |
| Mock Sales System | Sales mock endpoint | Successful retrieval observed |
| Mock Service System | Service mock endpoint | Successful retrieval observed |
| Consolidated document list | Aggregation service | Unit tests reported passed |
| Document source identification | DocumentDto.Source | Tests reported passed |
| Persistent database | SQLite SearchHistories | Integration tests reported passed |
| Client-side stub | HTTP examples and OpenAPI | API execution and contract tests |
| Architecture diagram | SystemDesign.md | Documented |
| Component roles | Architecture section | Documented |
| Data flow | Sequence diagrams | Documented |
| Technology justification | Technology selection | Documented |
| Observability | Logs, metrics and tracing | Instrumentation implemented |
| GenAI design collaboration | Dedicated AI section | Documented |
| Core business logic tests | xUnit and Moq | 73 unit tests reported passed |
| REST integration | WebApplicationFactory | 18 tests reported passed |
| SQLite integration | Real database provider | 12 tests reported passed |
| HTTP resilience | Real Polly pipeline | 20 tests reported passed |
| Code coverage | Coverlet and ReportGenerator | Reporting procedure prepared |
| Build and run instructions | System design and README | Final README review pending |
| AI Collaboration Narrative | Journal and README | README narrative pending |
| Video submission | Technical walkthrough | Pending |

---

## 22. Final Quality Gates

Before assessment submission, verify:

- [ ] Fresh solution build succeeds.
- [ ] Dependencies restore successfully.
- [ ] Both application processes start.
- [ ] Normal search returns six documents.
- [ ] Source identification is correct.
- [ ] Invalid VIN values are rejected.
- [ ] Unknown VIN returns a successful empty result.
- [ ] Partial failures preserve available documents.
- [ ] Total failures return HTTP 503.
- [x] VIN validation tests reported passed.
- [x] Document aggregation tests reported passed.
- [x] Concurrency and cancellation tests reported passed.
- [x] REST API integration tests reported passed.
- [x] SQLite integration tests reported passed.
- [x] HTTP resilience tests reported passed.
- [x] All 123 automated tests reported passed.
- [ ] Fresh coverage execution succeeds.
- [ ] Combined coverage report is reviewed.
- [ ] Meaningful coverage gaps are evaluated.
- [ ] Final code review is completed.
- [ ] Security and configuration review is completed.
- [ ] Final running-process persistence is verified.
- [ ] Simulation modes are restored to success.
- [ ] Generated artifacts are excluded from Git.
- [ ] No credentials are committed.
- [ ] Documentation matches the final implementation.
- [ ] README instructions are reproducible.
- [ ] AI Collaboration Narrative is included in README.
- [ ] Final Git repository status is reviewed.
- [ ] Assessment video is completed.

---

## 23. Current Development Status

### 23.1 Implemented Components

- Lightweight Clean Architecture.
- Domain entities.
- Application contracts.
- VIN validation.
- Document aggregation.
- Mock Sales and Service APIs.
- Typed HTTP clients.
- SQLite persistence.
- EF Core migrations.
- REST API.
- Dependency injection.
- HTTP resilience.
- Structured logging.
- Application metrics.
- Tracing instrumentation.
- Request correlation.
- Basic health monitoring.
- Unit tests.
- REST API integration tests.
- SQLite integration tests.
- HTTP resilience integration tests.

### 23.2 Reported Automated Verification

| Test Suite | Passed |
|---|---:|
| VIN validation | 43 |
| Document aggregation | 20 |
| Concurrency and cancellation | 10 |
| REST API integration | 18 |
| SQLite persistence | 12 |
| HTTP resilience | 20 |
| Total | 123 |

Failed tests:

0, according to the reported execution results.

### 23.3 Coverage Status

Coverage collection and reporting
procedures have been prepared.

Actual line and branch coverage percentages
require inspection of the generated report.

### 23.4 Remaining Submission Activities

- Review actual coverage results.
- Evaluate meaningful uncovered code paths.
- Complete final code review.
- Complete security review.
- Perform final running-process smoke tests.
- Complete README.md.
- Complete README AI Collaboration Narrative.
- Reconcile documentation with the final repository.
- Record the assessment video.
- Prepare for the technical walkthrough.

---

## 24. Conclusion

The Keyloop Unified Document Viewer provides
a backend solution for consolidated vehicle
document retrieval across two mocked
dealership systems.

Lightweight Clean Architecture separates
HTTP presentation, Application business logic,
Domain entities and Infrastructure.

Concurrent asynchronous external operations
reduce unnecessary sequential waiting.

Independent source outcomes preserve
available documents during partial failures.

SQLite provides persistent search history
without duplicating externally owned
document metadata.

Bounded HTTP retries, timeout policies,
cancellation propagation, structured logging,
metrics and tracing instrumentation support
application reliability and maintainability.

The automated verification strategy includes:

- 43 VIN validation tests.
- 20 document aggregation tests.
- 10 concurrency and cancellation tests.
- 18 REST API integration tests.
- 12 SQLite integration tests.
- 20 HTTP resilience integration tests.

The developer reported successful execution
of all 123 automated tests.

Combined coverage reporting supports further
review of exercised and uncovered code paths.

Final coverage measurements, source review
and running-process smoke testing remain
necessary before assessment submission.

Generative AI contributed to architecture,
implementation, debugging, testing and
documentation while developer ownership
and verification remain central to
final solution quality.
