# Keyloop Unified Document Viewer

## System Design Document

| Property | Description |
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
| Testing | xUnit and Moq |
| Resilience | Microsoft HTTP Resilience and Polly |
| Document Status | In Progress |
| Current Stage | Step 5.4 - Concurrency and Cancellation Testing |

---

## 1. Project Overview

### 1.1 Business Context

Automotive dealerships use multiple systems to manage
vehicle sales, service activities and related documents.

Vehicle-related documents may be distributed across
different systems, requiring dealership employees to
access multiple applications to retrieve information
about a single vehicle.

This fragmented workflow increases operational effort
and makes document retrieval less convenient.

### 1.2 Problem Statement

Dealership employees require a unified mechanism
to retrieve documents associated with a vehicle
without independently accessing multiple systems.

The proposed solution retrieves documents from
the Sales System and Service System using a
Vehicle Identification Number (VIN).

The retrieved documents are consolidated into
a single response that clearly identifies the
originating system of each document.

### 1.3 Project Objective

Build a reliable, maintainable and testable backend
service that:

- Accepts a vehicle identification number.
- Validates and normalizes the VIN.
- Retrieves documents from two external systems.
- Executes external API requests concurrently.
- Consolidates the retrieved documents.
- Identifies the source of each document.
- Supports partial external system failures.
- Persists search history.
- Provides observability.
- Supports automated testing.
- Demonstrates responsible AI-assisted engineering.

---

## 2. Scope

### 2.1 Selected Assessment Scenario

Scenario D - Unified Document Viewer.

Business domain: Operate.

The backend implementation is selected as the
primary service layer for this assessment.

### 2.2 In Scope

- ASP.NET Core REST API.
- Unified VIN-based document search.
- Sales System mock API.
- Service System mock API.
- Concurrent external HTTP requests.
- Document aggregation.
- Source identification.
- VIN format validation.
- VIN normalization.
- Document sorting.
- Search history persistence.
- SQLite database.
- Entity Framework Core migrations.
- Dependency injection.
- Configurable retry policies.
- Configurable HTTP timeouts.
- Partial failure handling.
- Total failure handling.
- Cancellation propagation.
- Structured logging.
- Application metrics.
- Request correlation.
- Custom tracing instrumentation.
- Basic application health endpoint.
- OpenAPI documentation.
- HTTP request test harness.
- Automated unit testing.
- Integration testing.
- Technical documentation.

### 2.3 Out of Scope

- Full production frontend implementation.
- Real dealership system integration.
- Actual customer information.
- Document binary storage.
- PDF document rendering.
- Document upload and deletion.
- User authentication.
- Role-based authorization.
- Production identity management.
- Production cloud deployment.
- Distributed caching.
- Message brokers.
- Distributed databases.
- Production disaster recovery infrastructure.
- VIN manufacturer identification.
- VIN checksum validation.
- Actual vehicle existence verification.

These capabilities can be evaluated in future
development phases.

---

## 3. Functional Requirements

### FR-01 - Unified Document Search

The application must expose a single REST endpoint
that accepts a VIN and retrieves associated
vehicle documents.

### FR-02 - VIN Validation

The application must validate the VIN before
initiating external API communication.

Invalid VIN values must produce HTTP 400.

### FR-03 - VIN Normalization

The application must normalize incoming VIN values
by removing surrounding whitespace and converting
letters to uppercase.

### FR-04 - External Sales Integration

The application must retrieve vehicle documents
from the mocked Sales System API.

### FR-05 - External Service Integration

The application must retrieve vehicle documents
from the mocked Service System API.

### FR-06 - Concurrent External Requests

The application must initiate Sales and Service
API operations concurrently.

The application must not unnecessarily wait for
one external request before starting the other.

### FR-07 - Document Aggregation

The application must combine successfully retrieved
documents into a single collection.

### FR-08 - Source Identification

Each returned document must identify its
originating system.

Supported sources:

- Sales.
- Service.

### FR-09 - Document Sorting

Documents must be sorted by creation timestamp
in descending order.

When timestamps are identical, secondary sorting
must be applied using:

1. Document source.
2. Document identifier.

### FR-10 - Partial Failure Handling

When one external system fails, the application
must preserve documents retrieved successfully
from the other system.

The response must identify the failed source.

### FR-11 - Total Failure Handling

When both external systems fail, the application
must return HTTP 503 Service Unavailable.

### FR-12 - Empty Results

A successful search returning no documents
must not be classified as an external failure.

The application must return HTTP 200 with
an empty document collection.

### FR-13 - Search History Persistence

The application must persist completed valid
search attempts using SQLite.

Search history includes successful, partial
and failed search outcomes.

### FR-14 - Persistence Failure Tolerance

Search history persistence failures must not
discard otherwise successfully retrieved documents.

Persistence failures must be recorded through
logging and metrics.

### FR-15 - API Contract Documentation

The application must provide API contract
documentation and HTTP request examples.

### FR-16 - Basic Health Monitoring

The application must expose a basic health
endpoint for application availability checks.

### FR-17 - Request Cancellation

The application must propagate cancellation
through Application and Infrastructure components.

Client cancellation must not be incorrectly
classified as an ordinary external system failure.

---

## 4. Non-Functional Requirements

### 4.1 Performance

- Execute independent external requests concurrently.
- Avoid unnecessary blocking operations.
- Use asynchronous HTTP communication.
- Avoid unnecessary external document duplication.
- Measure external and overall execution durations.
- Use bounded retry and timeout policies.

The initial performance design uses a three-second
per-attempt timeout and an eight-second HTTP
resilience pipeline budget per external source.

These values do not represent a strict end-to-end
controller response deadline.

### 4.2 Reliability

- Handle external system failures independently.
- Preserve available documents during partial failures.
- Retry eligible transient failures.
- Bound retry attempts.
- Propagate client cancellation.
- Tolerate supporting database write failures.

### 4.3 Maintainability

- Separate business logic from infrastructure.
- Use clearly defined project responsibilities.
- Apply dependency inversion.
- Use readable naming conventions.
- Keep configuration outside business logic.
- Avoid unnecessary architectural complexity.

### 4.4 Scalability

- Use stateless request processing.
- Use asynchronous external integrations.
- Manage HTTP handlers through IHttpClientFactory.
- Evaluate database scalability before production.
- Support future horizontal scaling.

### 4.5 Testability

- Define interfaces for external dependencies.
- Support isolated business logic testing.
- Use dependency injection.
- Support controlled failure simulation.
- Verify asynchronous execution ordering.
- Support integration testing through an in-process
  ASP.NET Core test server.

### 4.6 Observability

- Record structured application logs.
- Record external operation durations.
- Record overall search durations.
- Record external and persistence failures.
- Provide request correlation identifiers.
- Provide custom metric instruments.
- Prepare custom tracing instrumentation.

### 4.7 Security

- Validate incoming identifiers.
- Use synthetic data for the assessment.
- Avoid unnecessary sensitive information in logs.
- Keep secrets outside source control.
- Externalize environment configuration.
- Evaluate authentication and authorization
  before production deployment.

### 4.8 Portability

The application should run locally using:

- .NET 10 SDK.
- SQLite.
- Standard ASP.NET Core dependencies.

A separate database server or paid cloud
subscription is not required.

---

## 5. Assumptions and Business Rules

### 5.1 VIN Format

The VIN must contain exactly 17 permitted
alphanumeric characters.

The following letters are prohibited:

- I.
- O.
- Q.

Lowercase VIN values are accepted after normalization.

Leading and trailing whitespace is removed.

Internal spaces and unsupported characters
are not removed or silently repaired.

The application validates format only.

### 5.2 External Systems

The Sales and Service systems expose REST APIs.

Both systems return document metadata rather than
actual document binary content.

The assessment uses synthetic data.

### 5.3 Document Identity

Document identifiers are assumed to be unique
within each external source.

Identifiers are not assumed to be globally unique.

Documents with the same identifier originating
from different systems are retained.

The logical document identity is represented
by the combination of source and document ID.

### 5.4 Source of Truth

External dealership systems remain the source
of truth for vehicle documents.

The local database does not permanently duplicate
externally retrieved document metadata.

### 5.5 Partial Success

Partial success is considered a valid business
response when one external source succeeds.

HTTP 200 is returned with explicit failure
information.

HTTP 206 is not used because that status code
is intended for HTTP partial-content semantics
rather than this business outcome.

### 5.6 Total Failure

When neither external source can return a
successful outcome, the response status is
Failed and HTTP 503 is returned.

### 5.7 Empty Collections

A successful empty response means that no
matching documents were returned.

It does not indicate external unavailability.

### 5.8 Persistence

Search history satisfies the persistent
database requirement.

Search history is supporting operational data
rather than mandatory compliance audit storage.

A failed history write does not invalidate
otherwise available documents.

This assumption must be reconsidered if
mandatory audit requirements are introduced.

### 5.9 Deployment

The main API and mocked external systems
run as separate local application processes.

Both logical mock systems are hosted inside
one MockApis process for assessment simplicity.

### 5.10 Client Implementation

A full frontend is not implemented.

The API is exposed through:

- HTTP request examples.
- OpenAPI documentation.
- Browser requests.
- cURL commands.

These provide the client-side test harness
for the selected backend implementation.

---

## 6. API Contract

### 6.1 Unified Document Search Endpoint

HTTP Method:

GET

Endpoint:

/api/vehicles/{vin}/documents

Local base URL:

http://localhost:5100

Example request:

GET /api/vehicles/1HGCM82633A004352/documents

### 6.2 Request Parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| vin | string | Yes | Vehicle identification number |

### 6.3 Response Model

| Property | Type | Description |
|---|---|---|
| vin | string | Normalized VIN |
| status | string | Search outcome |
| totalDocuments | integer | Number of returned documents |
| isPartialResult | boolean | Indicates partial success |
| failedSources | array | Failed external systems |
| documents | array | Consolidated document collection |

### 6.4 Document Response Model

| Property | Type | Description |
|---|---|---|
| id | string | External document identifier |
| name | string | Document name |
| source | string | Originating system |
| createdAt | datetime | Document creation timestamp |

### 6.5 Successful Response Example

HTTP 200 OK

The following example illustrates the response
contract using a shortened synthetic dataset.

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

### 6.6 Partial Success Response Example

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

### 6.7 Total Failure Response Example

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

### 6.8 Successful Empty Response Example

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

Example ProblemDetails response:

```json
{
  "title": "Invalid VIN",
  "status": 400,
  "detail": "VIN must contain exactly 17 permitted alphanumeric characters and must not contain I, O or Q."
}
```

ASP.NET Core may include additional ProblemDetails
properties and request correlation information.

### 6.10 HTTP Status Mapping

| Outcome | HTTP Status |
|---|---|
| Complete success | 200 OK |
| Partial success | 200 OK |
| Successful empty result | 200 OK |
| Invalid VIN | 400 Bad Request |
| Both external systems fail | 503 Service Unavailable |
| Unexpected application error | 500 Internal Server Error |

### 6.11 Health Endpoint

GET /health

The endpoint provides basic application
availability information.

It does not currently verify the availability
of the database or external systems.

### 6.12 OpenAPI Endpoint

GET /openapi/v1.json

OpenAPI documentation is available in the
Development environment.

### 6.13 Request Correlation

The main API provides the following
HTTP response header:

X-Trace-Id

This identifier can be used to correlate
a client response with application logs.

---

## 7. Technology Selection and Justification

### 7.1 Backend Framework

ASP.NET Core Web API with .NET 10 is selected
for its asynchronous programming capabilities,
built-in dependency injection, middleware,
configuration and testing support.

Controller-based APIs provide a structured
approach to routing, input validation and
HTTP response mapping.

### 7.2 Programming Language

C# provides:

- Strong typing.
- Object-oriented programming.
- Asynchronous programming.
- LINQ.
- Exception handling.
- Mature automated testing support.
- Integration with the .NET ecosystem.

### 7.3 Architecture

Lightweight Clean Architecture is selected
to separate:

- Domain entities.
- Business logic.
- External integrations.
- Persistence.
- HTTP presentation.

The design supports independent testing
and replacement of infrastructure components.

### 7.4 Database

SQLite provides persistent storage without
requiring a separate database server.

It simplifies local execution and assessment
review.

A server-based database can be evaluated
for higher-concurrency production workloads.

### 7.5 Object Relational Mapping

Entity Framework Core provides:

- Entity mapping.
- Database configuration.
- Schema migrations.
- Query support.
- Repository implementation.

The SQLite provider has limitations regarding
true asynchronous database I/O.

This is accepted for the local assessment.

### 7.6 HTTP Communication

IHttpClientFactory is selected to manage
HTTP client creation and underlying handler
lifetimes.

Typed clients encapsulate source-specific
external integration behaviour.

### 7.7 Concurrent Programming

Task.WhenAll coordinates independent external
API operations.

Asynchronous HTTP communication avoids
unnecessary thread blocking.

Task.Run is not required for asynchronous
HTTP I/O.

### 7.8 Resilience

Microsoft.Extensions.Http.Resilience and
Polly provide configurable:

- Retry strategies.
- Per-attempt timeouts.
- Total HTTP pipeline timeouts.
- Backoff.
- Jitter.

A focused custom resilience pipeline is used
rather than enabling every available
resilience strategy.

### 7.9 Observability

Built-in .NET capabilities are used:

- ILogger.
- Structured JSON console logging.
- Stopwatch.
- System.Diagnostics.Metrics.
- ActivitySource.
- ASP.NET Core request tracing.

Local diagnostic tools include:

- dotnet-counters.
- dotnet-trace.

A paid cloud monitoring subscription is
not required.

### 7.10 Automated Testing

xUnit provides automated test execution.

Moq replaces external dependencies for
isolated business logic testing.

Coverlet provides code coverage measurement.

WebApplicationFactory is planned for
REST API integration testing.

### 7.11 API Documentation

OpenAPI provides a structured API contract.

HTTP request examples provide a lightweight
client test harness.

### 7.12 Version Control

Git and GitHub provide:

- Source control.
- Incremental development history.
- Change traceability.
- Assessment repository submission.

### 7.13 AI-Assisted Development

ChatGPT is used as a development collaborator
for requirement analysis, architecture,
implementation, debugging and test design.

AI-generated output is subject to engineering
review and local verification.

### 7.14 Alternatives and Trade-offs

| Selected Approach | Alternative | Justification |
|---|---|---|
| Controllers | Minimal APIs | Explicit endpoint responsibilities |
| SQLite | SQL Server | Simplified local execution |
| Clean Architecture | Single project | Separation and testability |
| REST | GraphQL | Sufficient for VIN search |
| Task.WhenAll | Sequential requests | Overlapping external I/O |
| Typed HTTP clients | Direct HttpClient creation | Handler lifetime management |
| Polly | Manual retry loops | Established resilience strategies |
| ILogger | Serilog | Built-in logging is sufficient |
| Live retrieval | Local document caching | Avoid stale external data |
| Local deployment | Cloud deployment | Assessment simplicity |
| HTTP test harness | Full frontend | Backend implementation focus |

Technology decisions prioritize correctness,
maintainability, testability and ease
of execution.

---

## 8. System Architecture

### 8.1 Architectural Approach

The application follows lightweight
Clean Architecture.

Business rules are separated from HTTP
presentation and infrastructure details.

The Application layer depends on interfaces
rather than concrete infrastructure
implementations.

### 8.2 High-Level Architecture Diagram

```mermaid
flowchart TD
    Client["Client / HTTP Test Harness"]

    subgraph MainAPI["Main API - Port 5100"]
        API["VehicleDocumentsController"]
        APP["DocumentAggregationService"]
        VAL["VinValidator"]

        SALESCLIENT["SalesApiClient"]
        SERVICECLIENT["ServiceApiClient"]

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
    SALESCLIENT -.-> OBS
    SERVICECLIENT -.-> OBS
```

### 8.3 Component Responsibilities

#### API Layer

Responsibilities:

- Expose REST API endpoints.
- Accept incoming VIN requests.
- Validate HTTP input.
- Delegate business processing.
- Map business outcomes to HTTP responses.
- Configure dependency injection.
- Configure middleware.
- Configure JSON serialization.
- Expose health and OpenAPI endpoints.
- Provide request correlation information.

Primary components:

- VehicleDocumentsController.
- Program.cs.
- appsettings.json.
- HTTP request test harness.

#### Application Layer

Responsibilities:

- Define business operations.
- Validate and normalize VIN values.
- Define external dependency interfaces.
- Coordinate concurrent requests.
- Handle independent source outcomes.
- Aggregate documents.
- Sort returned documents.
- Coordinate search history persistence.
- Record application metrics.
- Define custom tracing activities.

Primary components:

- DocumentAggregationService.
- VinValidator.
- Application interfaces.
- Request and response DTOs.
- DocumentViewerMetrics.
- DocumentViewerTracing.

#### Domain Layer

Responsibilities:

- Represent core business entities.
- Define document sources.
- Define search outcomes.
- Remain independent of infrastructure frameworks.

Primary components:

- VehicleDocument.
- SearchHistory.
- DocumentSource.
- SearchStatus.

#### Infrastructure Layer

Responsibilities:

- Implement external API clients.
- Configure typed HTTP clients.
- Configure resilience pipelines.
- Deserialize external responses.
- Validate external document data.
- Map external documents into Domain entities.
- Implement SQLite persistence.
- Configure EF Core entity mapping.
- Manage infrastructure dependency registration.

Primary components:

- SalesApiClient.
- ServiceApiClient.
- ExternalApiSettings.
- ExternalDocumentResponse.
- SearchHistoryRepository.
- AppDbContext.
- SearchHistoryConfiguration.
- DependencyInjection.
- EF Core migrations.

#### MockApis

Responsibilities:

- Simulate the Sales System.
- Simulate the Service System.
- Return synthetic document metadata.
- Simulate normal response delays.
- Simulate empty responses.
- Simulate external failures.
- Simulate timeout scenarios.

Primary components:

- SalesController.
- ServiceController.
- ExternalDocument.
- MockDocumentStore.

### 8.4 Project Dependency Diagram

```mermaid
flowchart TD
    API["API"]
    APP["Application"]
    DOMAIN["Domain"]
    INFRA["Infrastructure"]
    MOCK["MockApis"]
    UNIT["UnitTests"]

    API --> APP
    API --> INFRA

    APP --> DOMAIN

    INFRA --> APP
    INFRA --> DOMAIN

    UNIT --> APP
    UNIT --> DOMAIN
```

MockApis is independent of the main application's
Domain, Application and Infrastructure projects.

The test project references Application
and Domain.

### 8.5 Dependency Rules

- Domain has no project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- API depends on Application and Infrastructure.
- MockApis remains independent.
- UnitTests depend on Application and Domain.

Infrastructure implementations are registered
through the API composition root.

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
    D->>R: Add search history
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
    participant DB as SQLite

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

    D->>D: Status = PartialSuccess
    D->>D: Failed source = Sales
    D->>DB: Persist partial search history
    DB-->>D: Complete persistence
    D-->>A: Partial document response
    A-->>C: HTTP 200 OK
```

### 8.8 Request Processing Flow

1. Client submits a VIN.
2. API controller validates the input.
3. Invalid input produces HTTP 400.
4. Valid requests reach the aggregation service.
5. VIN is normalized and validated.
6. Cancellation is checked.
7. Search timing and metrics are initiated.
8. Sales and Service operations start concurrently.
9. Each operation executes its resilience pipeline.
10. Expected integration failures are handled independently.
11. Task.WhenAll coordinates external completion.
12. The overall search status is determined.
13. Successful documents are consolidated.
14. Documents are sorted.
15. Search history is created.
16. Search history persistence is attempted.
17. Completion metrics and logs are recorded.
18. The controller maps the outcome to an HTTP response.

### 8.9 Application Contracts

#### ISalesApiClient

Defines asynchronous document retrieval from
the Sales System.

#### IServiceApiClient

Defines asynchronous document retrieval from
the Service System.

#### ISearchHistoryRepository

Defines asynchronous search history persistence.

#### IDocumentAggregationService

Defines the unified document retrieval operation.

All asynchronous contracts support
CancellationToken propagation.

### 8.10 Dependency Injection

The API composition root registers concrete
implementations through dependency injection.

| Component | Lifetime |
|---|---|
| DocumentAggregationService | Scoped |
| SearchHistoryRepository | Scoped |
| AppDbContext | Scoped |
| SalesApiClient | Transient typed HTTP client |
| ServiceApiClient | Transient typed HTTP client |

Controllers are activated by ASP.NET Core
for incoming requests.

IHttpClientFactory manages underlying
HTTP handler reuse and lifetimes.

### 8.11 Dependency Validation

The application enables:

- ValidateScopes.
- ValidateOnBuild.

These settings help detect many dependency
registration and lifetime problems during
application startup.

This improvement was introduced following
an observed runtime dependency resolution
failure during development.

Startup validation does not detect every
possible runtime integration issue.

Integration testing remains necessary.

### 8.12 Document Aggregation Implementation

DocumentAggregationService initiates both
external operations before awaiting their
combined completion.

Each external operation returns an independent
SourceResult.

The aggregation service determines the overall
status using the number of failed sources.

| Failed Sources | SearchStatus |
|---:|---|
| 0 | Success |
| 1 | PartialSuccess |
| 2 | Failed |

Documents from successful sources are mapped
to DocumentDto objects.

Source metadata is assigned according to the
actual external operation.

Documents are ordered by:

- CreatedAt descending.
- Source ascending.
- Id ascending.

### 8.13 REST API Implementation

VehicleDocumentsController exposes:

GET /api/vehicles/{vin}/documents

The controller is responsible for HTTP concerns.

Document retrieval, aggregation and search
history coordination remain in Application.

ProblemDetails is used for standardized
invalid-input and unexpected-error responses.

SearchStatus and DocumentSource values are
serialized as readable strings.

The controller passes the incoming request
CancellationToken to the aggregation service.

### 8.14 Architecture Trade-offs

Clean Architecture introduces additional
projects and interfaces.

The separation is justified by:

- Independent external integrations.
- Independent persistence implementation.
- Isolated business logic testing.
- Dependency substitution.
- Maintainability.

The application intentionally avoids unnecessary
microservices, message brokers and distributed
infrastructure.

---

## 9. Database and Entity Design

### 9.1 Persistence Strategy

SQLite is used as the persistent database.

External systems remain the source of truth
for vehicle documents.

The local database persists search history
rather than duplicating external documents.

### 9.2 VehicleDocument Entity

| Property | Data Type | Description |
|---|---|---|
| Id | string | External document identifier |
| Vin | string | Vehicle identification number |
| Name | string | Document name |
| Source | DocumentSource | Originating system |
| CreatedAt | DateTimeOffset | Creation timestamp |

VehicleDocument is not permanently stored
in the local database.

### 9.3 DocumentSource Enumeration

| Value | Numeric Representation |
|---|---:|
| Sales | 1 |
| Service | 2 |

### 9.4 SearchHistory Entity

| Property | Data Type | Description |
|---|---|---|
| Id | Guid | Search identifier |
| Vin | string | Normalized VIN |
| SearchedAt | DateTimeOffset | Search initiation timestamp |
| TotalDocuments | int | Retrieved document count |
| Status | SearchStatus | Overall search outcome |
| SalesSucceeded | bool | Sales outcome |
| ServiceSucceeded | bool | Service outcome |
| DurationMs | long | Duration before persistence |

### 9.5 SearchStatus Enumeration

| Value | Numeric Representation |
|---|---:|
| Success | 1 |
| PartialSuccess | 2 |
| Failed | 3 |

The database stores SearchStatus as an integer.

The public API serializes SearchStatus
as a readable string.

### 9.6 Entity Diagram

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

Table name:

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
because external vehicle documents are
not stored in the local database.

### 9.8 Database Constraints

The database configuration includes:

- Primary key on Id.
- Required VIN.
- Maximum VIN length of 17 characters.
- VIN length check constraint.
- Non-negative document count.
- Non-negative execution duration.
- Supported SearchStatus values.
- Required search timestamp.
- Required source outcome flags.

An index is configured on VIN.

Index name:

IX_SearchHistories_Vin

### 9.9 Repository Implementation

Application defines:

ISearchHistoryRepository

Infrastructure implements:

SearchHistoryRepository

The repository uses AppDbContext and
Entity Framework Core to persist search history.

The Application layer does not directly
depend on Entity Framework Core.

### 9.10 EF Core Integration and Migrations

AppDbContext provides access to SearchHistories.

SearchHistoryConfiguration defines
database mapping and constraints using
the EF Core Fluent API.

The initial database schema is created
through the InitialCreate migration.

Migration files and the model snapshot
are included in source control.

Generated database files are excluded
from source control.

### 9.11 Database Location

Default connection string:

Data Source=documentviewer.db

Relative database paths are resolved
against the main API content root.

Expected database location:

src/Keyloop.DocumentViewer.Api/documentviewer.db

### 9.12 Data Consistency

- VIN values are normalized.
- Search timestamps use UTC.
- Search identifiers are application-generated.
- Valid completed searches attempt one history write.
- Invalid VIN requests do not trigger history writes.
- Cancellation is propagated to persistence.
- External documents are not duplicated locally.

### 9.13 Persistence Ordering

The aggregation service waits for both
external operations to complete before
attempting search history persistence.

This ensures complete search outcome
information is available.

AppDbContext is scoped and is not thread-safe.

The application avoids concurrent database
operations against the same DbContext.

Persistence ordering is covered by the
Step 5.4 concurrency test suite.

### 9.14 Database Failure Handling

Search history persistence failures are
logged and counted separately.

A persistence failure does not invalidate
otherwise successfully retrieved documents.

Client-request cancellation is propagated
rather than suppressed.

### 9.15 Database Scalability

SQLite is appropriate for lightweight
local assessment execution.

Potential production limitations include:

- Concurrent write contention.
- Local filesystem dependencies.
- Multi-instance deployment complexity.
- Operational backup requirements.

PostgreSQL or Azure SQL Database can
be evaluated for production workloads.

The repository abstraction allows database
implementations to evolve independently.

---

## 10. Observability

### 10.1 Observability Strategy

The application uses three observability
mechanisms:

- Logs.
- Metrics.
- Tracing instrumentation.

These provide visibility into document
retrieval, external operations and
application reliability.

### 10.2 Structured Logging

ILogger provides structured logging.

The main API uses JSON console logging
with UTC timestamps and logging scopes.

The application records:

- Search initiation.
- Search completion.
- External operation initiation.
- External operation completion.
- External operation duration.
- External failure information.
- Search outcome.
- Document count.
- Search execution duration.
- Persistence failures.

Exception types are recorded for expected
integration and persistence failures.

Sensitive document content is not
intentionally included in application logs.

Full VIN values are not intentionally
included in custom application logs.

Framework logging, exception messages
and diagnostic output require additional
privacy review before production use.

### 10.3 Logging Levels

| Level | Purpose |
|---|---|
| Information | Normal search and operation events |
| Warning | Expected external failures |
| Error | Persistence and unexpected failures |

### 10.4 Request Correlation

The application uses .NET Activity
trace identifiers where available.

Logging scopes include TraceId.

The main API returns:

X-Trace-Id

This supports correlation between
client responses and application logs.

### 10.5 Application Metrics

The Application layer contains:

DocumentViewerMetrics

Meter name:

Keyloop.DocumentViewer

The application defines the following
metric instruments.

| Metric | Instrument | Purpose |
|---|---|---|
| documentviewer.search.requests | Counter | Valid searches initiated |
| documentviewer.search.results | Counter | Completed search outcomes |
| documentviewer.documents.retrieved | Counter | Retrieved documents |
| documentviewer.external.failures | Counter | Final external failures |
| documentviewer.persistence.failures | Counter | Failed history writes |
| documentviewer.search.duration | Histogram | Completed search durations |
| documentviewer.external.duration | Histogram | External operation durations |

Duration histograms use milliseconds.

### 10.6 Metric Dimensions

Metric dimensions use bounded values:

- Source.
- Search status.

VIN values are not used as metric dimensions.

This reduces unnecessary exposure of
vehicle identifiers and prevents
high-cardinality metric labels.

Initiated search counts may differ from
completed search counts when cancellation
or unexpected exceptions occur.

External failure metrics represent final
source failures observed by Application,
not every individual HTTP retry attempt.

### 10.7 Tracing Instrumentation

The Application layer contains:

DocumentViewerTracing

ActivitySource name:

Keyloop.DocumentViewer

Custom activities:

- DocumentSearch.
- FetchExternalDocuments.
- PersistSearchHistory.

Custom activity tags include bounded
source and outcome information.

An interested ActivityListener or telemetry
collector is required to create and
collect custom activities.

A centralized OpenTelemetry exporter is
not configured in the current implementation.

### 10.8 Tracing Flow

```mermaid
flowchart TD
    REQUEST["ASP.NET Core Request"]
    SEARCH["DocumentSearch Activity"]
    SALES["FetchExternalDocuments - Sales"]
    SERVICE["FetchExternalDocuments - Service"]
    DB["PersistSearchHistory Activity"]

    REQUEST --> SEARCH
    SEARCH --> SALES
    SEARCH --> SERVICE
    SEARCH --> DB
```

The diagram represents the intended
activity hierarchy when tracing
collection is enabled.

### 10.9 Health Monitoring

Endpoint:

GET /health

The health endpoint indicates basic
application availability.

It does not currently verify:

- SQLite readiness.
- Sales API availability.
- Service API availability.

Production environments may introduce
separate liveness and readiness checks.

### 10.10 Diagnostic Tools

Local diagnostic tools include:

- dotnet-counters.
- dotnet-trace.
- Structured console logs.

Example process discovery:

```powershell
dotnet-counters ps
```

Example metric monitoring:

```powershell
dotnet-counters monitor --process-id <API_PID> --counters Keyloop.DocumentViewer
```

The API process must be running
before attaching the diagnostic tool.

### 10.11 Observed Runtime Performance

One successful document search execution
produced the following observed results.

| Measurement | Observed Value |
|---|---:|
| Sales operation duration | 1133 ms |
| Service operation duration | 1295 ms |
| Overall search duration | 2732 ms |
| Retrieved documents | 6 |
| Search status | Success |

The Service API returned HTTP 200
on its initial attempt.

These measurements represent one
observed execution.

They are not average latency,
percentile measurements or formal
performance benchmark results.

The overall duration includes application
processing and attempted persistence.

The exact contribution of individual
initialization and database overhead
was not independently measured.

### 10.12 Future Monitoring Enhancements

Potential enhancements include:

- OpenTelemetry exporters.
- Azure Monitor Application Insights.
- Centralized structured log collection.
- External API failure alerts.
- Elevated partial-result rate alerts.
- Persistence failure alerts.
- Latency percentile monitoring.
- Dependency readiness health checks.
- Retry attempt metrics.
- Cancellation outcome metrics.

---

## 11. Scalability and Reliability

### 11.1 Asynchronous Processing

External operations use asynchronous
HTTP communication.

Both independent operations are initiated
before awaiting their combined completion.

Task.WhenAll is used to coordinate
the external tasks.

Task.Run is not required for
asynchronous HTTP I/O.

### 11.2 Concurrent Execution

The mock Sales API has a configured
normal response delay of 800 milliseconds.

The mock Service API has a configured
normal response delay of 1200 milliseconds.

Theoretical sequential waiting time:

800 + 1200 = 2000 milliseconds.

Theoretical concurrent waiting time:

max(800, 1200) = 1200 milliseconds.

The theoretical external waiting-time
reduction is 40 percent.

These figures are based on mock configuration.

They are not measured application
performance improvements.

### 11.3 Partial Failure Handling

Each external source produces an
independent operation outcome.

Expected integration failures are handled
inside the individual source operation.

Supported expected failure categories
include:

- HttpRequestException.
- TimeoutException.
- Independent OperationCanceledException.
- JsonException.

Successful results remain available
when another external source fails.

Unexpected application errors propagate
instead of being silently converted
into partial results.

### 11.4 Total Failure Handling

When both external operations fail,
the application returns:

SearchStatus.Failed

The controller maps this outcome to:

HTTP 503 Service Unavailable

A failed search history record is
attempted for the completed valid search.

### 11.5 Cancellation Strategy

CancellationToken is propagated through:

- VehicleDocumentsController.
- DocumentAggregationService.
- External API clients.
- Repository operations.

Cancellation is checked before external
communication and at appropriate
processing boundaries.

Client-request cancellation is propagated.

Independent external cancellation is
classified as a source failure when
the original request token has not
been cancelled.

### 11.6 Database Reliability

Supporting history persistence failures
are logged and measured separately.

A successful document retrieval remains
available even if its history write fails.

A mandatory compliance audit requirement
would require a different persistence
and failure-handling strategy.

### 11.7 HTTP Client Management

IHttpClientFactory manages typed
HTTP client creation and underlying
handler lifetimes.

Typed clients provide independent
integration behaviour for each
external system.

External settings are configurable
through the Options Pattern.

Configuration validation helps
identify invalid endpoint and
resilience settings.

### 11.8 Timeout Strategy

Each external source uses a
resilience pipeline with:

- Per-attempt timeout: 3 seconds.
- Total HTTP pipeline timeout: 8 seconds.

The total timeout wraps the retry strategy.

The per-attempt timeout applies separately
to individual HTTP pipeline attempts.

The default HttpClient timeout is disabled
to avoid competing timeout policies.

Polly-specific timeout exceptions are
translated into System.TimeoutException
inside Infrastructure.

The Application layer does not depend
directly on Polly.

The eight-second pipeline timeout is not
a guaranteed deadline for the entire
controller operation.

Response-body buffering, JSON processing,
application logic and database persistence
are not all covered by that timeout.

A strict end-to-end execution deadline
and full response-body timeout coverage
remain potential reliability improvements.

### 11.9 Retry Strategy

Each external source has a separate
resilience pipeline.

The maximum number of retries is one.

Maximum HTTP attempts:

- One original attempt.
- One eligible retry.

Retryable failures include:

- HTTP request exceptions.
- Eligible per-attempt timeout exceptions.
- HTTP 408.
- HTTP 429.
- HTTP 500.
- HTTP 502.
- HTTP 503.
- HTTP 504.

Permanent client errors are not retried.

Client cancellation is not retried.

Invalid JSON is not retried by the
current HTTP resilience policy.

Retry delay configuration:

- Initial delay: 200 milliseconds.
- Backoff: Exponential.
- Jitter: Enabled.
- Retry-After header support: Enabled.

Retry-After delays remain subject
to the overall pipeline budget.

### 11.10 Resilience Pipeline Diagram

```mermaid
flowchart TD
    REQUEST["External HTTP Operation"]
    TOTAL["Total Pipeline Timeout - 8 seconds"]
    RETRY["Retry Strategy - Maximum 1 retry"]
    ATTEMPT["Per-attempt Timeout - 3 seconds"]
    HTTP["HTTP Request"]

    REQUEST --> TOTAL
    TOTAL --> RETRY
    RETRY --> ATTEMPT
    ATTEMPT --> HTTP
```

The outer total timeout constrains
the retry strategy and individual
pipeline attempts.

### 11.11 Retry Trade-offs

Retries improve the likelihood of
recovering from temporary failures.

However, retries can increase:

- Response latency.
- External system load.
- Network traffic.
- Resource consumption.

Bounded retry attempts and jitter
reduce these risks.

Successful recovery after an initial
failure requires controlled testing.

The current mock failure mode always
fails and therefore primarily supports
retry-exhaustion scenarios.

### 11.12 Scalability Strategy

The application uses stateless
request processing.

Potential production scaling
improvements include:

- Multiple application instances.
- Load balancing.
- Server-based relational database.
- External dependency rate limiting.
- Circuit breaker policies.
- Connection and concurrency limits.
- Centralized observability.
- Distributed caching where appropriate.

These improvements should be introduced
based on measured workload requirements.

### 11.13 Security Considerations

- Validate incoming VIN values.
- Use synthetic data.
- Avoid logging document content.
- Avoid unnecessary full VIN logging.
- Use bounded metric and trace dimensions.
- Validate external responses.
- Validate configured external URLs.
- Keep secrets outside source control.

The current local implementation uses HTTP.

Production deployment would require:

- HTTPS.
- Authentication.
- Authorization.
- Trusted external endpoint configuration.
- Appropriate secret management.
- Data retention policies.
- Access controls for stored identifiers.
- Security monitoring.
- Request rate limiting.

The assessment implementation is not
presented as a fully secured production
deployment.

---

## 12. AI Collaboration in System Design

### 12.1 Objective

Generative AI is used as an essential
development collaborator.

AI assistance supports architectural
exploration, implementation guidance,
debugging and verification planning.

The developer remains responsible
for technical decisions and final
application quality.

### 12.2 Requirement Analysis

ChatGPT assisted with comparing the
available assessment scenarios.

Scenario D was selected because it
demonstrates:

- Backend development.
- External REST API integration.
- Concurrent programming.
- Failure handling.
- Persistence.
- Observability.
- Automated testing.

### 12.3 Architecture Exploration

AI-assisted discussions compared:

- Single-project architecture.
- Layered Clean Architecture.
- Sequential API communication.
- Concurrent API communication.
- SQLite.
- Server-based databases.
- Live document retrieval.
- Local document duplication.

The selected architecture balances
assessment scope, maintainability
and independent testability.

### 12.4 AI-Assisted Design Decisions

AI assistance contributed to:

- REST API contract design.
- Architecture diagrams.
- Sequence diagrams.
- Domain modelling.
- Database schema design.
- External client abstractions.
- Concurrent execution.
- Search outcome mapping.
- Persistence failure handling.
- Resilience pipeline configuration.
- Observability instrumentation.
- Automated test design.

### 12.5 Assumptions and Ambiguity

The assessment leaves certain
implementation details open.

The design documents assumptions
for:

- VIN format-only validation.
- Partial success behaviour.
- Total failure HTTP responses.
- Search history persistence.
- Duplicate external identifiers.
- Local deployment.
- Synthetic test data.

### 12.6 AI Output Verification

AI-generated suggestions are evaluated
through:

- Requirement traceability.
- Architecture review.
- Code understanding.
- Compilation.
- Runtime execution.
- Manual smoke testing.
- Automated unit testing.
- Integration testing.
- Failure simulation.
- Database verification.
- Code coverage analysis.

Expected results generated by AI
are not treated as actual evidence.

### 12.7 AI-Assisted Debugging

During initial REST API integration,
the application encountered an
InvalidOperationException.

The running dependency injection
container could not resolve
IDocumentAggregationService while
activating VehicleDocumentsController.

AI assistance identified the
dependency resolution issue and
proposed reviewing Program.cs.

The correction focused on:

- Scoped aggregation service registration.
- Required namespace imports.
- Registration before application build.
- Rebuilding and restarting the API.

A subsequent successful search
demonstrated that controller activation
and aggregation were working.

Startup dependency validation was
introduced as a preventive improvement.

The exact original source-code cause
was not independently established.

### 12.8 Additional Development Challenges

A port conflict occurred while starting
another MockApis instance on port 5101.

The issue was investigated through
process and port inspection.

A separate diagnostic-tool connection
problem occurred while attempting to
monitor the main API.

The proposed correction used the
process listening on port 5100.

The developer reported completing
the troubleshooting steps.

### 12.9 Engineering Ownership

AI-generated code remains subject to
developer review.

The developer is responsible for:

- Understanding requirements.
- Understanding implementation behaviour.
- Evaluating trade-offs.
- Correcting runtime issues.
- Executing automated tests.
- Recording actual results.
- Maintaining documentation.
- Explaining the architecture independently.

### 12.10 Implementation and Verification Status

| Component | Status |
|---|---|
| Initial solution structure | Established |
| System architecture | Documented |
| Domain entities | Implemented |
| Application interfaces | Implemented |
| Request and response DTOs | Implemented |
| VIN validator | Implemented |
| Document aggregation service | Implemented |
| Mock external APIs | Implemented |
| Typed HTTP clients | Implemented |
| SQLite integration | Reported completed |
| EF Core migrations | Reported completed |
| REST API controller | Successful execution observed |
| Dependency injection correction | Subsequent successful search observed |
| Retry configuration | Implemented |
| Timeout configuration | Implemented |
| Successful Polly execution | Observed |
| Structured JSON logging | Implemented |
| Application metrics | Implemented |
| Monitoring setup | Reported completed |
| Request correlation | Implemented |
| Custom tracing instrumentation | Implemented |
| Centralized tracing export | Not configured |
| VIN unit tests | 43 passed, reported |
| Aggregation unit tests | 20 passed, reported |
| Concurrency and cancellation tests | 10 prepared; execution pending |
| REST API integration tests | Pending |
| SQLite integration tests | Pending |
| HTTP resilience integration tests | Pending |
| Final coverage report | Pending |
| Final documentation review | Pending |
| Video submission | Pending |

### 12.11 Collaboration Evidence

A separate AI-Collaboration.md
journal records:

- Development objectives.
- AI assistance.
- Technical decisions.
- Debugging activities.
- Corrections.
- Verification results.
- Engineering lessons.
- Known limitations.

The final README will summarize
the AI collaboration narrative.

---

## 13. Testing Strategy

### 13.1 Testing Objectives

The automated test suite is designed
to verify:

- Business rule correctness.
- Expected failure behaviour.
- External dependency coordination.
- Input validation.
- Cancellation propagation.
- Concurrent execution.
- Persistence interactions.
- REST API contracts.
- Actual infrastructure integration.

### 13.2 Testing Pyramid

```mermaid
flowchart TD
    E2E["End-to-End Smoke Tests"]
    INTEGRATION["Integration Tests"]
    UNIT["Unit Tests"]

    E2E --> INTEGRATION
    INTEGRATION --> UNIT
```

Unit tests provide isolated business
logic verification.

Integration tests validate interactions
between application components.

End-to-end smoke tests validate the
running application and mock systems.

### 13.3 Testing Technologies

| Technology | Purpose |
|---|---|
| xUnit | Automated test framework |
| Moq | Dependency mocking |
| Coverlet | Code coverage |
| WebApplicationFactory | Planned API integration hosting |
| TaskCompletionSource | Controlled asynchronous testing |
| NullLogger | Isolated business logic testing |

### 13.4 Unit Test Project

Project:

Keyloop.DocumentViewer.UnitTests

The project references:

- Keyloop.DocumentViewer.Application.
- Keyloop.DocumentViewer.Domain.

Unit tests do not require actual
HTTP services or SQLite.

### 13.5 Test Design Principles

Tests use the following principles:

- Arrange, Act, Assert.
- Descriptive test names.
- Independent test initialization.
- Controlled synthetic data.
- Deterministic dependency responses.
- Explicit result assertions.
- Dependency interaction verification.
- No real network communication
  in Application unit tests.
- No real database connections
  in Application unit tests.

### 13.6 VIN Validation Tests

Test file:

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

Reported execution result:

- Passed: 43.
- Failed: 0.

### 13.7 Document Aggregation Tests

Test file:

DocumentAggregationServiceTests.cs

| No. | Test Scenario |
|---:|---|
| 1 | Both external systems succeed |
| 2 | Sales API fails |
| 3 | Service API fails |
| 4 | Both external systems fail |
| 5 | Both systems return empty collections |
| 6 | One system returns an empty collection |
| 7 | Newest-first document sorting |
| 8 | Deterministic secondary sorting |
| 9 | Duplicate IDs across sources |
| 10 | Correct source identification |
| 11 | Invalid VIN rejection |
| 12 | Null request rejection |
| 13 | VIN normalization |
| 14 | Successful search history |
| 15 | Partial search history |
| 16 | Failed search history |
| 17 | Persistence failure tolerance |
| 18 | External timeout handling |
| 19 | Invalid external JSON handling |
| 20 | Unexpected exception propagation |

Reported execution result:

- Passed: 20.
- Failed: 0.

### 13.8 Unit Test Dependency Isolation

The actual DocumentAggregationService
is tested using mocked dependencies.

```mermaid
flowchart TD
    TEST["xUnit Test"]
    SUT["DocumentAggregationService"]
    SALES["Mock ISalesApiClient"]
    SERVICE["Mock IServiceApiClient"]
    REPO["Mock ISearchHistoryRepository"]
    LOGGER["NullLogger"]

    TEST --> SUT
    SUT --> SALES
    SUT --> SERVICE
    SUT --> REPO
    SUT --> LOGGER
```

Mock responses simulate successful
retrieval, empty collections and
expected external failures.

Repository interactions verify
search history creation without
requiring a real database.

### 13.9 Concurrency and Cancellation Tests

Test file:

DocumentAggregationConcurrencyTests.cs

| No. | Test Scenario |
|---:|---|
| 1 | Both external operations start concurrently |
| 2 | Sales completes before Service |
| 3 | Service completes before Sales |
| 4 | Cancellation before execution |
| 5 | Cancellation during external retrieval |
| 6 | Cancellation token reaches both APIs |
| 7 | Cancellation token reaches repository |
| 8 | Independent external cancellation |
| 9 | Cancellation during persistence |
| 10 | Persistence after external completion |

Expected additional test cases:

10.

Execution status:

Pending local confirmation.

### 13.10 Deterministic Concurrency Verification

The concurrency test uses
TaskCompletionSource to control
external dependency completion.

Both external operations must start
before either operation is released.

The test does not depend on fixed
application performance thresholds.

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
    T->>T: Verify both responses are pending

    T->>S: Release Sales response
    T->>V: Release Service response

    S-->>A: Sales documents
    V-->>A: Service documents

    A-->>T: Consolidated response
    T->>T: Verify expected result
```

A sequential implementation would
prevent the second operation from
starting while the first remains pending.

The test uses a five-second safety
timeout to prevent indefinite waiting.

This timeout is a test safeguard,
not an application latency target.

### 13.11 Cancellation Verification

Cancellation tests cover:

- Request cancelled before execution.
- Cancellation during external retrieval.
- Cancellation during persistence.
- Original token propagation.
- Independent external cancellation.

ThrowsAnyAsync is used where derived
cancellation exceptions are acceptable.

Controlled operations are released
in finally blocks where appropriate.

### 13.12 Persistence Ordering Verification

The concurrency test suite checks
repository interaction ordering.

Search history persistence must
occur after both external operations
have completed.

The test records external completion
state when the repository is invoked.

This verifies the expected coordination
between retrieval and persistence.

### 13.13 Planned REST API Integration Tests

A separate integration test project
will use WebApplicationFactory.

Planned coverage:

- Application startup.
- Dependency injection resolution.
- Controller activation.
- REST API routing.
- HTTP 200 success responses.
- HTTP 200 partial responses.
- HTTP 200 empty responses.
- HTTP 400 invalid VIN responses.
- HTTP 503 total failure responses.
- JSON serialization.
- ProblemDetails responses.
- Request correlation headers.
- Health endpoint.
- OpenAPI availability.

### 13.14 SQLite Persistence Integration Tests

The integration test project uses the actual
SQLite database provider and Entity Framework
Core persistence implementation.

Each test creates a unique temporary database
using SqliteTestDatabase.

Existing application migrations are applied
using Database.MigrateAsync.

The tests use the actual:

- AppDbContext.
- SearchHistoryRepository.
- SearchHistoryConfiguration.
- EF Core migrations.
- SQLite database provider.

```mermaid
flowchart TD
    TEST["xUnit Integration Test"]
    HELPER["SqliteTestDatabase"]
    REPO["SearchHistoryRepository"]
    CONTEXT["AppDbContext"]
    MIGRATION["EF Core Migrations"]
    DB[("Temporary SQLite Database")]

    TEST --> HELPER
    HELPER --> MIGRATION
    MIGRATION --> DB

    TEST --> REPO
    REPO --> CONTEXT
    CONTEXT --> DB
```

Separate DbContext instances are used for writing
and reading persisted records.

The test suite verifies:

- Migration execution.
- Successful search persistence.
- Partial search persistence.
- Failed search persistence.
- Multiple searches for the same VIN.
- Persistence across database connections.
- VIN length constraints.
- Non-negative document counts.
- Non-negative search durations.
- Supported SearchStatus values.
- Primary key uniqueness.
- Pre-cancelled persistence operations.

Temporary database files are isolated from
the application database.

Connection pooling is disabled for test databases
to simplify file cleanup.

The database helper removes temporary files
following test execution.

The SQLite integration suite contains 12 tests.

Execution status:

Pending local verification.

The tests verify actual relational database
behaviour rather than mocked repository
interactions.

High-concurrency workload testing and full
HTTP-to-database end-to-end testing remain
outside this specific test suite.


### 13.15 Planned HTTP Resilience Tests

Planned resilience verification includes:

- Successful initial HTTP attempt.
- Transient HTTP failure.
- Retry success after initial failure.
- Retry exhaustion.
- Permanent HTTP failure without retry.
- Per-attempt timeout behaviour.
- Total pipeline timeout behaviour.
- Request cancellation.
- Partial result preservation.
- Invalid external responses.

Actual retry and timeout policy
execution must be verified through
Infrastructure-level tests.

Application-layer mocks alone
cannot prove Polly execution.

### 13.16 Code Coverage

Coverlet is used to collect
code coverage information.

Example command:

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

Generated coverage reports are
excluded from normal source control.

Coverage reports will be evaluated
alongside meaningful assertions
and business scenario coverage.

A specific coverage percentage
will only be recorded after
inspecting actual test results.

### 13.17 Current Test Summary

| Test Suite | Total Cases | Confirmed Status |
|---|---:|---|
| VIN validation | 43 | Reported passed |
| Document aggregation | 20 | Reported passed |
| Concurrency and cancellation | 10 | Execution pending |
| Total current unit test cases | 73 | 63 reported passed |

The expected cumulative result
after completing Step 5.4 is:

- Total tests: 73.
- Passed: 73.
- Failed: 0.

This is an expected result until
local execution confirms it.

### 13.18 Testing Limitations

Current unit tests do not independently
verify:

- Actual network communication.
- Real SQLite persistence.
- HTTP middleware behaviour.
- Controller response serialization.
- Polly retry execution.
- Actual HTTP transport cancellation.
- SQLite transaction cancellation.
- Production workload performance.

These concerns require integration,
diagnostic or workload testing.

---

## 14. Mock External System Design

### 14.1 Mock API Application

Project:

Keyloop.DocumentViewer.MockApis

Local base URL:

http://localhost:5101

The mock application hosts two logical
external dealership systems.

### 14.2 Sales System Endpoint

GET /api/sales/documents/{vin}

Default successful response delay:

800 milliseconds.

### 14.3 Service System Endpoint

GET /api/service/documents/{vin}

Default successful response delay:

1200 milliseconds.

### 14.4 External Response Contract

| Property | Type |
|---|---|
| id | string |
| vin | string |
| name | string |
| createdAt | datetime |

Infrastructure maps this contract
to the internal VehicleDocument entity.

Source information is assigned
by the corresponding client and
aggregation operation.

### 14.5 Synthetic Dataset

Sample VIN:

1HGCM82633A004352

Sales documents:

| ID | Name |
|---|---|
| SAL-001 | Purchase Invoice |
| SAL-002 | Sales Agreement |
| SAL-003 | Delivery Receipt |

Service documents:

| ID | Name |
|---|---|
| SER-001 | Service History |
| SER-002 | Repair Invoice |
| SER-003 | Maintenance Report |

Expected total documents in
normal success mode:

6.

### 14.6 Unknown Vehicle

Example VIN:

1HGCM82633A004353

Expected response:

An empty document collection
when both systems operate successfully.

### 14.7 Simulation Modes

| Mode | Behaviour |
|---|---|
| success | Return matching documents |
| empty | Return an empty collection |
| failure | Return HTTP 503 |
| timeout | Delay response by 10 seconds |

Invalid modes produce HTTP 400.

Simulation modes are configured
through external API settings.

### 14.8 Failure Scenario Matrix

| Sales Mode | Service Mode | Outcome | HTTP Status | Documents |
|---|---|---|---:|---:|
| success | success | Success | 200 | 6 |
| failure | success | PartialSuccess | 200 | 3 |
| success | failure | PartialSuccess | 200 | 3 |
| failure | failure | Failed | 503 | 0 |
| timeout | success | PartialSuccess | 200 | 3 |
| success | timeout | PartialSuccess | 200 | 3 |
| timeout | timeout | Failed | 503 | 0 |
| empty | empty | Success | 200 | 0 |

These are expected outcomes using
the configured synthetic dataset.

### 14.9 Mock System Limitations

The Sales and Service systems
are hosted in the same process.

This simplifies assessment execution
but does not simulate independent
deployment or process-level isolation.

The current failure mode always fails.

A transient failure followed by
successful recovery requires a
controlled HTTP test handler or
an additional mock simulation mode.

---

## 15. Configuration Design

### 15.1 External Configuration

The Application uses strongly typed
external API settings.

The Infrastructure layer binds and
validates configuration values.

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

This example focuses on database
and external integration settings.

Logging and other API configuration
are defined separately in the
complete application configuration.

### 15.3 Configuration Validation

Validation includes:

- Absolute external endpoint URLs.
- HTTP or HTTPS URL schemes.
- Positive attempt timeout.
- Total timeout not less than attempt timeout.
- Maximum retry attempts within supported bounds.
- Positive retry delay.
- Supported simulation modes.

Invalid external configuration
should prevent normal application startup.

### 15.4 Configuration Changes

Current resilience settings are
configured during application startup.

The main API should be restarted
after changing simulation modes or
resilience configuration for manual tests.

### 15.5 Environment Separation

Local development uses:

- Local mock API endpoints.
- Local SQLite database.
- Synthetic document metadata.

Production environments would require:

- Secure external endpoints.
- Managed secrets.
- Environment-specific authentication.
- Appropriate database infrastructure.
- Restricted access to diagnostic data.

---

## 16. Project Structure

```text
KeyLoopAssignment/
│
├── docs/
│   ├── SystemDesign.md
│   └── AI-Collaboration.md
│
├── src/
│   │
│   ├── Keyloop.DocumentViewer.Api/
│   │   ├── Controllers/
│   │   │   └── VehicleDocumentsController.cs
│   │   ├── Properties/
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   └── Keyloop.DocumentViewer.Api.http
│   │
│   ├── Keyloop.DocumentViewer.Application/
│   │   ├── DTOs/
│   │   │   ├── DocumentSearchRequest.cs
│   │   │   ├── DocumentSearchResponse.cs
│   │   │   ├── DocumentDto.cs
│   │   │   └── SourceResult.cs
│   │   ├── Interfaces/
│   │   │   ├── ISalesApiClient.cs
│   │   │   ├── IServiceApiClient.cs
│   │   │   ├── ISearchHistoryRepository.cs
│   │   │   └── IDocumentAggregationService.cs
│   │   ├── Services/
│   │   │   └── DocumentAggregationService.cs
│   │   ├── Validators/
│   │   │   └── VinValidator.cs
│   │   └── Observability/
│   │       ├── DocumentViewerMetrics.cs
│   │       └── DocumentViewerTracing.cs
│   │
│   ├── Keyloop.DocumentViewer.Domain/
│   │   ├── Entities/
│   │   │   ├── VehicleDocument.cs
│   │   │   └── SearchHistory.cs
│   │   └── Enums/
│   │       ├── DocumentSource.cs
│   │       └── SearchStatus.cs
│   │
│   ├── Keyloop.DocumentViewer.Infrastructure/
│   │   ├── Clients/
│   │   │   ├── SalesApiClient.cs
│   │   │   └── ServiceApiClient.cs
│   │   ├── Configuration/
│   │   │   └── ExternalApiSettings.cs
│   │   ├── Models/
│   │   │   └── ExternalDocumentResponse.cs
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── Configurations/
│   │   │   │   └── SearchHistoryConfiguration.cs
│   │   │   └── Migrations/
│   │   ├── Repositories/
│   │   │   └── SearchHistoryRepository.cs
│   │   └── DependencyInjection.cs
│   │
│   └── Keyloop.DocumentViewer.MockApis/
│       ├── Controllers/
│       │   ├── SalesController.cs
│       │   └── ServiceController.cs
│       ├── Data/
│       │   └── MockDocumentStore.cs
│       ├── Models/
│       │   └── ExternalDocument.cs
│       └── Program.cs
│
├── tests/
│   └── Keyloop.DocumentViewer.UnitTests/
│       ├── Helpers/
│       ├── Services/
│       │   ├── DocumentAggregationServiceTests.cs
│       │   └── DocumentAggregationConcurrencyTests.cs
│       ├── Validators/
│       │   └── VinValidatorTests.cs
│       └── Keyloop.DocumentViewer.UnitTests.csproj
│
├── .gitignore
├── Keyloop.DocumentViewer.slnx
└── README.md
```

Project files, generated build directories
and additional framework-generated files
are omitted from this simplified diagram.

The integration test project will be
introduced during Step 5.5.

---

## 17. Local Deployment and Execution

### 17.1 Prerequisites

- .NET 10 SDK.
- Git.
- Code editor or IDE.
- EF Core CLI tools.
- Access to NuGet package sources.

Optional diagnostic tools:

- dotnet-counters.
- dotnet-trace.

### 17.2 Restore Dependencies

```powershell
dotnet restore
```

### 17.3 Build Solution

```powershell
dotnet build
```

### 17.4 Initialize SQLite Database

```powershell
dotnet ef database update --project src/Keyloop.DocumentViewer.Infrastructure --startup-project src/Keyloop.DocumentViewer.Api
```

The existing committed migrations
are used to initialize the database.

### 17.5 Start Mock External Systems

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

Both application processes must
remain running for manual
end-to-end testing.

### 17.7 Local Deployment Diagram

```mermaid
flowchart TD
    CLIENT["Browser / HTTP Client"]

    subgraph LocalMachine["Local Development Environment"]
        API["Main API - localhost:5100"]
        MOCK["MockApis - localhost:5101"]
        DB[("documentviewer.db")]
        MONITOR["Local Diagnostic Tools"]
    end

    CLIENT --> API
    API --> MOCK
    API --> DB
    MONITOR -.-> API
```

### 17.8 Manual Smoke Test

```powershell
curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004352/documents
```

Expected normal response:

- HTTP 200.
- SearchStatus.Success.
- Six documents.
- Three Sales documents.
- Three Service documents.
- No failed sources.

### 17.9 Health Check

```powershell
curl.exe -i http://localhost:5100/health
```

### 17.10 Run Automated Tests

```powershell
dotnet test
```

The Application unit tests do not
require the main API or MockApis
processes to be running.

### 17.11 Port Conflict Troubleshooting

If a local port is already in use,
identify the process occupying it.

```powershell
netstat -ano | findstr :5101
```

```powershell
netstat -ano | findstr :5100
```

Verify process ownership before
stopping any process.

Avoid starting duplicate application
instances on the same port.

---

## 18. Architecture Decision Records

### ADR-001 - Backend Implementation

Decision:

Implement the backend service
rather than a full frontend.

Reason:

Demonstrate backend architecture,
concurrent external communication,
persistence and reliability.

Trade-off:

A full interactive user interface
is outside the selected scope.

### ADR-002 - Lightweight Clean Architecture

Decision:

Separate API, Application, Domain
and Infrastructure projects.

Reason:

Support independent component
responsibilities and testability.

Trade-off:

Additional projects and abstractions
increase structural complexity.

### ADR-003 - SQLite Persistence

Decision:

Use SQLite to persist search history.

Reason:

Simplify local setup while satisfying
the persistent database requirement.

Trade-off:

SQLite has limitations for distributed
and highly concurrent workloads.

### ADR-004 - Live External Retrieval

Decision:

Retrieve document metadata directly
from external systems during searches.

Reason:

Avoid stale local document copies.

Trade-off:

Search availability depends on
external system behaviour.

### ADR-005 - Concurrent Retrieval

Decision:

Use asynchronous external operations
coordinated through Task.WhenAll.

Reason:

Reduce unnecessary sequential waiting.

Trade-off:

Requires careful independent failure
and cancellation handling.

### ADR-006 - Partial Success

Decision:

Return HTTP 200 with PartialSuccess
when one external system succeeds.

Reason:

Preserve useful documents while
explicitly identifying missing sources.

Trade-off:

Clients must inspect the response
status and failedSources collection.

### ADR-007 - Supporting Persistence

Decision:

Allow document retrieval to succeed
when search history persistence fails.

Reason:

Search history is supporting
operational information.

Trade-off:

Some completed searches may not
have persisted history records.

### ADR-008 - Typed HTTP Clients

Decision:

Use separate typed HTTP clients.

Reason:

Encapsulate source-specific contracts
and independently configurable
external behaviour.

Trade-off:

Some initial client implementation
logic is duplicated.

### ADR-009 - Bounded Resilience

Decision:

Use a maximum of one retry,
three-second attempt timeouts and
eight-second HTTP pipeline budgets.

Reason:

Improve transient failure handling
while limiting retry overhead.

Trade-off:

Retries increase latency and
external traffic.

### ADR-010 - Local Observability

Decision:

Use built-in .NET instrumentation
and local diagnostic tools.

Reason:

Provide observability without
requiring cloud infrastructure.

Trade-off:

Centralized dashboards and tracing
export are not currently configured.

### ADR-011 - Deterministic Concurrency Tests

Decision:

Use TaskCompletionSource instead
of fixed elapsed-time assertions.

Reason:

Verify asynchronous execution
ordering independently of normal
machine performance differences.

Trade-off:

Controlled asynchronous tests
require careful completion and
cleanup logic.

### ADR-012 - Source-Specific Document Identity

Decision:

Retain documents with identical
IDs from different external systems.

Reason:

External document identifiers are
not assumed to be globally unique.

Trade-off:

Clients must use source and ID
together when identifying documents.

---

## 19. Risks and Mitigation

| Risk | Impact | Mitigation |
|---|---|---|
| Sales API unavailable | Missing Sales documents | Partial result handling |
| Service API unavailable | Missing Service documents | Partial result handling |
| Both APIs unavailable | Search unavailable | HTTP 503 |
| Slow external API | Increased latency | Configured timeout policies |
| Transient external failure | Temporary retrieval failure | Bounded retries |
| Retry storm | Increased dependency load | Backoff and jitter |
| Invalid VIN | Unnecessary external communication | Input validation |
| Malformed external JSON | Invalid document data | Response validation |
| Duplicate external IDs | Document identity ambiguity | Source-specific identity |
| Database unavailable | Missing search history | Failure logging and tolerance |
| Incorrect DI registration | Runtime activation failure | Startup validation and integration tests |
| Concurrent DbContext access | Invalid database operations | Persist after external completion |
| Client cancellation | Unnecessary processing | CancellationToken propagation |
| Sensitive identifier exposure | Privacy risk | Logging and telemetry review |
| Port conflict | Local startup failure | Process and port inspection |
| AI-generated implementation defects | Incorrect application behaviour | Review, build and automated tests |
| Unbounded response processing | Increased request latency | Future end-to-end deadline enforcement |
| Missing centralized telemetry | Limited production visibility | Future OpenTelemetry integration |

---

## 20. Future Enhancements

### 20.1 Frontend

Introduce a dedicated user interface
supporting:

- VIN search.
- Consolidated document display.
- Source-specific indicators.
- Partial failure notifications.
- Document filtering.
- Document viewing.

### 20.2 Authentication and Authorization

Introduce:

- OAuth 2.0 or OpenID Connect.
- Appropriate access tokens.
- Role-based authorization.
- Dealership-specific access controls.

### 20.3 Cloud Deployment

Evaluate deployment through:

- Azure App Service.
- Azure Container Apps.
- AWS ECS.
- Containerized environments.

Cloud deployment is not required
for the current assessment.

### 20.4 Production Database

Evaluate:

- PostgreSQL.
- Azure SQL Database.
- Managed database services.

Selection would depend on workload,
availability and operational requirements.

### 20.5 Advanced Resilience

Evaluate:

- Circuit breakers.
- Concurrency limiting.
- Rate limiting.
- End-to-end execution deadlines.
- Full response-body timeout coverage.
- Adaptive timeout configuration.

### 20.6 Centralized Observability

Introduce:

- OpenTelemetry.
- Centralized logging.
- Distributed trace exporters.
- Monitoring dashboards.
- Automated alerts.

### 20.7 CI/CD

Introduce automated pipelines for:

- Dependency restore.
- Compilation.
- Automated testing.
- Code coverage.
- Static analysis.
- Security scanning.
- Artifact generation.
- Deployment.

### 20.8 Data Management

Evaluate:

- Search history retention policies.
- Data encryption.
- Backup and recovery.
- Mandatory audit persistence.
- Identifier anonymization where appropriate.

### 20.9 Performance Testing

Introduce representative workload
testing to evaluate:

- Concurrent request capacity.
- Throughput.
- Average latency.
- P95 and P99 latency.
- External failure rates.
- Retry overhead.
- Database write contention.
- Resource utilization.

---

## 21. Assessment Requirement Traceability

| Assessment Requirement | Implementation | Verification |
|---|---|---|
| Unified VIN search | REST document search endpoint | Successful runtime search observed |
| Parallel external requests | Task.WhenAll and independent retrieval | Controlled concurrency tests prepared |
| Mock Sales System | SalesController | Successful source retrieval observed |
| Mock Service System | ServiceController | Successful source retrieval observed |
| Consolidated document list | DocumentAggregationService | Aggregation tests reported passed |
| Document source identification | DocumentDto.Source | Unit tests reported passed |
| Persistent database | SQLite SearchHistories | Integration verification pending |
| Client-side stub | HTTP test harness and OpenAPI | Manual API execution |
| Architecture diagram | SystemDesign.md | Documented |
| Component responsibilities | SystemDesign.md | Documented |
| Data flow | Sequence and flow diagrams | Documented |
| Technology justification | Technology selection section | Documented |
| Reliability strategy | Polly and independent failures | Further integration testing pending |
| Observability strategy | Logging, metrics and tracing instrumentation | Implemented; full verification pending |
| GenAI design collaboration | Dedicated AI section | Documented |
| Core business logic tests | xUnit and Moq | 63 tests reported passed |
| Build, run and test instructions | README and local execution design | Final README pending |
| AI collaboration narrative | AI-Collaboration.md and planned README summary | In progress |
| Video submission | Planned assessment walkthrough | Pending |

---

## 22. Final Quality Gates

Before assessment submission, verify:

- The complete solution builds successfully.
- All project dependencies resolve.
- Both applications start successfully.
- Unified VIN search returns expected documents.
- Document sources are correctly identified.
- Invalid VIN values are rejected.
- Empty results remain successful.
- Partial failures preserve available documents.
- Total failures return HTTP 503.
- Concurrent execution tests pass.
- Cancellation tests pass.
- Search history is persisted in SQLite.
- HTTP resilience policies are verified.
- REST integration tests pass.
- Code coverage results are reviewed.
- Configuration is restored to success mode.
- Generated database files are excluded from Git.
- No credentials or sensitive information are committed.
- Documentation matches the implementation.
- README instructions are reproducible.
- AI collaboration evidence is accurate.
- The developer can explain the solution independently.
- The assessment video is completed.

---

## 23. Current Development Status

Completed according to development progress:

- Initial solution setup.
- System design.
- Domain implementation.
- Application contracts.
- VIN validation.
- Document aggregation.
- Mock external APIs.
- Infrastructure clients.
- SQLite integration.
- REST API integration.
- Resilience configuration.
- Observability instrumentation.
- Unit test project setup.

Reported successful automated tests:

- VIN validation: 43.
- Document aggregation: 20.
- Confirmed cumulative total: 63.

Prepared for verification:

- Concurrency and cancellation tests: 10.
- Expected cumulative unit test total: 73.

Remaining activities:

- REST API integration tests.
- SQLite integration tests.
- HTTP resilience integration tests.
- Final coverage analysis.
- Final implementation review.
- README completion.
- Documentation reconciliation.
- Video presentation.

---

## 24. Conclusion

The Keyloop Unified Document Viewer provides
a backend architecture for consolidated
vehicle document retrieval across two
independent dealership systems.

The design separates business logic,
HTTP presentation, external integrations
and persistence responsibilities.

Concurrent asynchronous operations improve
the theoretical external waiting time
compared with sequential retrieval.

Independent source outcomes allow the
application to preserve available
documents during partial failures.

SQLite provides persistent search history
without duplicating externally owned
document metadata.

Bounded retry policies, timeout configuration,
structured logging, metrics and tracing
instrumentation support application
reliability and maintainability.

Automated unit tests provide verification
of VIN validation and document aggregation.

Dedicated concurrency and cancellation tests
extend verification of asynchronous
execution behaviour.

Integration testing and final quality
verification remain necessary before
assessment submission.

Generative AI has contributed to design,
implementation and debugging activities,
while engineering review and actual
test execution remain essential to
the quality of the final solution.
