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
| Resilience | Microsoft HTTP Resilience and Polly |
| Testing | xUnit and Moq |
| Coverage | Coverlet and ReportGenerator |
| Current Stage | Final Repository Readiness |

---

## Table of Contents

1. Project Overview
2. Scope
3. Functional Requirements
4. Non-Functional Requirements
5. Assumptions
6. REST API Contract
7. Technology Selection
8. System Architecture
9. Database Design
10. Observability
11. Reliability and Security
12. AI Collaboration
13. Testing Strategy
14. Mock External Systems
15. Configuration
16. Project Structure
17. Local Deployment
18. Architecture Decision Records
19. Risks and Mitigation
20. Future Enhancements
21. Assessment Traceability
22. Final Quality Gates
23. Development Status
24. Conclusion

---

## 1. Project Overview

### 1.1 Business Context

Automotive dealerships use multiple applications to manage vehicle sales, service operations and related documents.

Employees may need to access independent systems to retrieve information about one vehicle.

A unified retrieval service reduces this fragmented workflow.

### 1.2 Problem Statement

Provide one VIN-based interface for retrieving documents from the Sales System and Service System.

The service consolidates document metadata and identifies the originating system.

### 1.3 Objective

Build a maintainable backend service that:

- Accepts a VIN.
- Validates and normalizes input.
- Retrieves documents concurrently.
- Consolidates successful responses.
- Identifies source systems.
- Handles partial failures.
- Persists search history.
- Provides observability.
- Supports automated verification.
- Demonstrates responsible AI collaboration.

---

## 2. Scope

### 2.1 Selected Scenario

Scenario D - Unified Document Viewer.

Business domain: Operate.

The backend is the selected implementation layer.

### 2.2 In Scope

- VIN-based REST API.
- Input validation.
- Mock Sales and Service APIs.
- Concurrent retrieval.
- Aggregation.
- Source identification.
- Deterministic sorting.
- Partial and total failure handling.
- SQLite persistence.
- EF Core migrations.
- Typed HTTP clients.
- HTTP resilience.
- Cancellation.
- Structured logging.
- Metrics and tracing.
- Request correlation.
- Basic health monitoring.
- OpenAPI.
- HTTP client stub.
- Unit and integration testing.
- Code coverage.
- Running-process smoke testing.
- Actual database verification.
- Fresh clone verification.

### 2.3 Out of Scope

- Complete graphical frontend.
- Real dealership systems.
- Real customer documents.
- Document binary storage.
- Document rendering.
- Document upload and deletion.
- Production authentication and authorization.
- Production cloud deployment.
- Distributed caching.
- Message brokers.
- VIN checksum verification.
- Actual vehicle existence verification.
- Formal production load testing.
- Production disaster recovery.

---

## 3. Functional Requirements

| ID | Requirement |
|---|---|
| FR-01 | Provide unified VIN search |
| FR-02 | Reject invalid VIN formats |
| FR-03 | Normalize VIN input |
| FR-04 | Retrieve Sales documents |
| FR-05 | Retrieve Service documents |
| FR-06 | Initiate external operations concurrently |
| FR-07 | Consolidate successful responses |
| FR-08 | Identify originating systems |
| FR-09 | Sort documents deterministically |
| FR-10 | Preserve documents during partial failure |
| FR-11 | Return HTTP 503 during total source failure |
| FR-12 | Return successful empty collections |
| FR-13 | Attempt persistent search history storage |
| FR-14 | Preserve results during history persistence failure |
| FR-15 | Provide OpenAPI and HTTP examples |
| FR-16 | Expose basic application health |
| FR-17 | Propagate cancellation |
| FR-18 | Retry eligible transient failures |
| FR-19 | Provide request correlation |

### 3.1 Sorting

Documents are ordered by:

1. CreatedAt descending.
2. DocumentSource ascending.
3. Document ID using ordinal comparison.

### 3.2 Partial Failure

A failed source does not invalidate documents retrieved from the other source.

### 3.3 Total Failure

If both external sources fail, return HTTP 503 with a Failed search outcome.

### 3.4 Persistence

Completed valid searches attempt to persist:

- Normalized VIN.
- Search timestamp.
- Document count.
- Search status.
- Sales outcome.
- Service outcome.
- Duration before persistence.

---

## 4. Non-Functional Requirements

### 4.1 Performance

- Execute independent external requests concurrently.
- Use asynchronous HTTP communication.
- Avoid unnecessary blocking.
- Bound retries.
- Record operation durations.

### 4.2 Reliability

- Handle source failures independently.
- Preserve available results.
- Propagate caller cancellation.
- Handle persistence failures separately.

### 4.3 Maintainability

- Separate responsibilities.
- Apply dependency inversion.
- Externalize configuration.
- Use explicit dependencies.
- Avoid unnecessary abstractions.

### 4.4 Scalability

- Stateless API request processing.
- Managed HTTP handler lifetimes.
- Future horizontal scaling.
- Appropriate database selection for production.

### 4.5 Testability

- Replaceable dependency interfaces.
- Deterministic failure simulation.
- Actual REST contract verification.
- Relational persistence verification.
- Actual resilience policy verification.
- Test discovery and coverage inspection.

### 4.6 Observability

- Structured logging.
- Request correlation.
- Source-specific metrics.
- Search outcome metrics.
- Duration histograms.
- Custom tracing instrumentation.

### 4.7 Security

- VIN validation.
- External response validation.
- Synthetic development data.
- Restricted sensitive logging.
- Secrets outside source control.
- Standardized error responses.

### 4.8 Portability

Local execution requires .NET 10, SQLite and standard NuGet dependencies.

No separate database server is required.

### 4.9 Reproducibility

The repository should support independent restoration, compilation, database initialization, testing and execution.

Committed migrations replace dependency on an existing local database.

---

## 5. Assumptions and Business Rules

### 5.1 VIN Format

A normalized VIN contains exactly 17 permitted alphanumeric characters.

I, O and Q are prohibited.

Lowercase input is normalized to uppercase.

Surrounding whitespace is removed.

Malformed internal characters are not repaired.

VIN format validation does not establish checksum validity or vehicle existence.

### 5.2 External Contract

External systems return document metadata.

Document binary retrieval is outside the selected implementation.

### 5.3 Document Identity

Document identifiers are assumed unique within their originating systems.

Logical identity consists of source and document ID.

Duplicate IDs across sources are retained.

### 5.4 Source of Truth

External systems remain authoritative for documents.

Documents are retrieved on demand.

### 5.5 Partial Success

Partial business success returns HTTP 200 with PartialSuccess and failed source information.

HTTP 206 represents HTTP partial-content semantics and is not used.

### 5.6 Empty Results

Successful empty responses are valid business outcomes.

### 5.7 Supporting Persistence

Search history is supporting operational data, not mandatory compliance audit storage.

A history write failure does not invalidate successfully retrieved documents.

### 5.8 Mock Deployment

The main API and MockApis run in separate processes.

The two logical external systems share MockApis.

### 5.9 Client Stub

The backend implementation provides:

- HTTP request examples.
- OpenAPI.
- Browser requests.
- cURL examples.

---

## 6. REST API Contract

### 6.1 Endpoint

GET /api/vehicles/{vin}/documents

Base URL:

http://localhost:5100

### 6.2 Request

| Parameter | Type | Required |
|---|---|---|
| vin | string | Yes |

### 6.3 Response

| Property | Type |
|---|---|
| vin | string |
| status | string |
| totalDocuments | integer |
| isPartialResult | boolean |
| failedSources | array |
| documents | array |

### 6.4 Document Model

| Property | Type |
|---|---|
| id | string |
| name | string |
| source | string |
| createdAt | datetime |

### 6.5 Success Example

HTTP 200.

Illustrative reduced dataset:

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

The normal configured dataset contains six documents.

### 6.6 Partial Success Example

HTTP 200.

Illustrative reduced dataset:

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

### 6.7 Total Failure

HTTP 503.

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

### 6.8 Empty Result

HTTP 200.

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

### 6.9 Invalid VIN

HTTP 400.

Illustrative ProblemDetails response:

```json
{
  "title": "Invalid VIN",
  "status": 400,
  "detail": "VIN must contain exactly 17 permitted alphanumeric characters and must not contain I, O or Q."
}
```

Additional ProblemDetails properties may be included.

### 6.10 HTTP Mapping

| Outcome | HTTP |
|---|---:|
| Success | 200 |
| PartialSuccess | 200 |
| Empty success | 200 |
| Invalid VIN | 400 |
| Unknown route | 404 |
| Total failure | 503 |
| Unexpected exception | 500 |

### 6.11 Health

GET /health

Basic application availability only.

### 6.12 OpenAPI

GET /openapi/v1.json

Available in Development.

### 6.13 Correlation

Response header:

X-Trace-Id

The corrective middleware design uses Response.OnStarting to preserve correlation for normal and handled error responses.

---

## 7. Technology Selection

| Technology | Justification |
|---|---|
| ASP.NET Core | REST and dependency injection |
| C# | Strong typing and asynchronous programming |
| .NET 10 | Modern .NET platform |
| Clean Architecture | Separation and testability |
| SQLite | Persistent local storage |
| EF Core | Relational mapping and migrations |
| IHttpClientFactory | Managed handler lifetimes |
| Task.WhenAll | Concurrent I/O coordination |
| Polly | Configurable resilience |
| ILogger | Structured logging |
| System.Diagnostics.Metrics | Application metrics |
| ActivitySource | Custom tracing |
| xUnit | Automated tests |
| Moq | Dependency isolation |
| WebApplicationFactory | Actual REST pipeline testing |
| Controlled HTTP transport | Actual resilience verification |
| Coverlet | Coverage collection |
| ReportGenerator | Combined coverage reporting |
| Git and GitHub | Source control |
| ChatGPT | AI-assisted engineering |

### 7.1 Alternatives

| Selected | Alternative | Reason |
|---|---|---|
| Controllers | Minimal APIs | Explicit endpoint responsibilities |
| Clean Architecture | Single project | Independent testing |
| SQLite | SQL Server | Local simplicity |
| REST | GraphQL | Sufficient query requirements |
| Concurrent retrieval | Sequential retrieval | Reduced waiting |
| Polly | Manual retries | Composable strategies |
| Built-in logging | Serilog | Sufficient functionality |
| Live retrieval | Cached documents | Avoid stale metadata |
| Local deployment | Cloud | Assessment simplicity |

---

## 8. System Architecture

### 8.1 Approach

Lightweight Clean Architecture separates HTTP presentation, Application logic, Domain models and Infrastructure.

Application depends on interfaces.

Infrastructure provides concrete implementations.

Dependency injection connects these contracts.

### 8.2 Architecture Diagram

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
        SALES["Sales System"]
        SERVICE["Service System"]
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

### 8.3 API Layer

Responsibilities:

- HTTP endpoints.
- Request validation.
- HTTP status mapping.
- JSON serialization.
- Error handling.
- Dependency injection composition.
- OpenAPI.
- Health.
- Correlation.

### 8.4 Application Layer

Responsibilities:

- VIN normalization.
- Business validation.
- External dependency interfaces.
- Concurrent retrieval.
- Independent source handling.
- Aggregation and sorting.
- Search history coordination.
- Metrics and tracing.

### 8.5 Domain Layer

Components:

- VehicleDocument.
- SearchHistory.
- DocumentSource.
- SearchStatus.

Domain remains independent of Infrastructure.

### 8.6 Infrastructure Layer

Responsibilities:

- External HTTP clients.
- Resilience policies.
- JSON deserialization.
- External response validation.
- Domain mapping.
- SQLite persistence.
- EF Core migrations.
- Dependency registration.

### 8.7 MockApis

Responsibilities:

- Sales simulation.
- Service simulation.
- Synthetic documents.
- Normal delays.
- Empty results.
- HTTP failures.
- Timeouts.

### 8.8 Dependency Diagram

```mermaid
flowchart TD
    API["API"]
    APP["Application"]
    DOMAIN["Domain"]
    INFRA["Infrastructure"]
    MOCK["MockApis"]
    UNIT["UnitTests"]
    INT["IntegrationTests"]

    API --> APP
    API --> INFRA
    APP --> DOMAIN
    INFRA --> APP
    INFRA --> DOMAIN
    UNIT --> APP
    UNIT --> DOMAIN
    INT --> API
    INT --> APP
    INT --> DOMAIN
    INT --> INFRA
```

MockApis remains independent.

### 8.9 Successful Sequence

```mermaid
sequenceDiagram
    participant C as Client
    participant A as API
    participant D as Aggregation Service
    participant S as Sales API
    participant V as Service API
    participant R as Repository
    participant DB as SQLite

    C->>A: Search by VIN
    A->>A: Validate VIN
    A->>D: SearchAsync
    D->>D: Normalize VIN

    par Sales retrieval
        D->>S: Retrieve documents
        S-->>D: Sales documents
    and Service retrieval
        D->>V: Retrieve documents
        V-->>D: Service documents
    end

    D->>D: Aggregate and sort
    D->>R: Persist history
    R->>DB: SaveChangesAsync
    DB-->>R: Persistence outcome
    R-->>D: Complete
    D-->>A: Search response
    A-->>C: HTTP 200
```

### 8.10 Partial Failure Sequence

```mermaid
sequenceDiagram
    participant C as Client
    participant A as API
    participant D as Aggregation Service
    participant S as Sales API
    participant V as Service API
    participant R as Repository

    C->>A: Search documents
    A->>D: SearchAsync

    par Sales retrieval
        D->>S: Request documents
        S-->>D: HTTP 503
        D->>S: Retry
        S-->>D: HTTP 503
    and Service retrieval
        D->>V: Request documents
        V-->>D: Successful documents
    end

    D->>D: Determine PartialSuccess
    D->>R: Persist partial history
    R-->>D: Complete
    D-->>A: Available documents
    A-->>C: HTTP 200
```

### 8.11 Request Processing

1. Receive VIN.
2. Validate input.
3. Normalize VIN.
4. Check cancellation.
5. Start instrumentation.
6. Initiate both external operations.
7. Execute resilience strategies.
8. Handle expected failures independently.
9. Await Task.WhenAll.
10. Determine overall status.
11. Consolidate and sort documents.
12. Construct history.
13. Attempt persistence.
14. Record telemetry.
15. Return HTTP response.

### 8.12 Dependency Injection

| Component | Lifetime |
|---|---|
| DocumentAggregationService | Scoped |
| SearchHistoryRepository | Scoped |
| AppDbContext | Scoped |
| SalesApiClient | Transient typed client |
| ServiceApiClient | Transient typed client |

ValidateScopes and ValidateOnBuild help identify incorrect registrations.

---

## 9. Database Design

### 9.1 Persistence Strategy

SQLite stores search history.

External systems remain authoritative for documents.

### 9.2 VehicleDocument

| Property | Type |
|---|---|
| Id | string |
| Vin | string |
| Name | string |
| Source | DocumentSource |
| CreatedAt | DateTimeOffset |

VehicleDocument is not persisted locally.

### 9.3 DocumentSource

| Value | Number |
|---|---:|
| Sales | 1 |
| Service | 2 |

### 9.4 SearchHistory

| Property | Type | Purpose |
|---|---|---|
| Id | Guid | Unique search identity |
| Vin | string | Normalized VIN |
| SearchedAt | DateTimeOffset | Search initiation |
| TotalDocuments | int | Retrieved document count |
| Status | SearchStatus | Overall outcome |
| SalesSucceeded | bool | Sales outcome |
| ServiceSucceeded | bool | Service outcome |
| DurationMs | long | Duration before persistence |

### 9.5 SearchStatus

| Value | Number |
|---|---:|
| Success | 1 |
| PartialSuccess | 2 |
| Failed | 3 |

SQLite stores numeric values.

The public API serializes readable strings.

### 9.6 Domain Diagram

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

External documents are not stored locally.

No document foreign key relationships are required.

### 9.8 Constraints

- Unique primary key.
- Required VIN.
- VIN length equals 17.
- Non-negative document count.
- Non-negative duration.
- Supported SearchStatus values.
- Required timestamp.
- Required source flags.

VIN index:

IX_SearchHistories_Vin

### 9.9 Repository

Application defines ISearchHistoryRepository.

Infrastructure implements SearchHistoryRepository.

AppDbContext provides relational persistence.

Application remains independent of EF Core.

### 9.10 Migrations

InitialCreate defines the initial schema.

EF Core migration history is stored in:

__EFMigrationsHistory

Migration files and model snapshot are included in source control.

Generated databases are excluded.

### 9.11 Database Location

Connection string:

Data Source=documentviewer.db

Relative paths are resolved against the API content root.

Expected location:

src/Keyloop.DocumentViewer.Api/documentviewer.db

### 9.12 Persistence Ordering

Both external operations complete before persistence.

AppDbContext is scoped and is not thread-safe.

External retrieval operations do not independently write through the same database context.

### 9.13 Persistence Failure Handling

History failures are logged and measured.

Successfully retrieved documents remain available.

Caller cancellation propagates.

Broad persistence exception handling can conceal unexpected repository defects and is an explicit assessment trade-off.

### 9.14 Database Scalability

SQLite is appropriate for local assessment use.

Production considerations include concurrent writes, multi-instance deployment, backup and recovery.

Potential alternatives:

- PostgreSQL.
- SQL Server.
- Azure SQL Database.

### 9.15 Business Consistency

| Status | Sales | Service | Documents |
|---|---:|---:|---|
| Success | 1 | 1 | Non-negative |
| PartialSuccess | 0 | 1 | Non-negative |
| PartialSuccess | 1 | 0 | Non-negative |
| Failed | 0 | 0 | 0 |

Application logic establishes these outcomes.

Not every rule is independently enforced by a database CHECK constraint.

### 9.16 Schema Inspection

```sql
SELECT name
FROM sqlite_master
WHERE type = 'table';

PRAGMA table_info('SearchHistories');

PRAGMA index_list('SearchHistories');

SELECT *
FROM __EFMigrationsHistory;
```

### 9.17 Search History Inspection

```sql
SELECT
    Id,
    Vin,
    SearchedAt,
    TotalDocuments,
    CASE Status
        WHEN 1 THEN 'Success'
        WHEN 2 THEN 'PartialSuccess'
        WHEN 3 THEN 'Failed'
        ELSE 'Unknown'
    END AS SearchStatus,
    SalesSucceeded,
    ServiceSucceeded,
    DurationMs
FROM SearchHistories
ORDER BY SearchedAt DESC
LIMIT 30;
```

### 9.18 Search Outcome Summary

```sql
SELECT
    COUNT(*) AS TotalSearches,
    SUM(CASE
        WHEN Status = 1 THEN 1 ELSE 0
    END) AS SuccessfulSearches,
    SUM(CASE
        WHEN Status = 2 THEN 1 ELSE 0
    END) AS PartialSearches,
    SUM(CASE
        WHEN Status = 3 THEN 1 ELSE 0
    END) AS FailedSearches,
    SUM(TotalDocuments) AS RetrievedDocuments,
    ROUND(AVG(DurationMs), 2) AS AverageDurationMs
FROM SearchHistories;
```

The summary includes simulated failures and timeouts.

It is not a formal performance benchmark.

### 9.19 Business Consistency Query

```sql
SELECT *
FROM SearchHistories
WHERE
    LENGTH(Vin) <> 17
    OR Vin GLOB '*[^A-HJ-NPR-Z0-9]*'
    OR TotalDocuments < 0
    OR DurationMs < 0
    OR Status NOT IN (1, 2, 3)
    OR SalesSucceeded NOT IN (0, 1)
    OR ServiceSucceeded NOT IN (0, 1)
    OR (
        Status = 1
        AND (
            SalesSucceeded <> 1
            OR ServiceSucceeded <> 1
        )
    )
    OR (
        Status = 2
        AND (
            SalesSucceeded + ServiceSucceeded
        ) <> 1
    )
    OR (
        Status = 3
        AND (
            SalesSucceeded <> 0
            OR ServiceSucceeded <> 0
            OR TotalDocuments <> 0
        )
    );
```

Expected: zero inconsistent rows.

### 9.20 Invalid Request Verification

Record the existing history count.

Execute invalid VIN requests.

Expected HTTP status: 400.

Verify the history count remains unchanged when no other searches execute.

### 9.21 Valid Request Verification

Record the existing history count.

Execute a valid lowercase VIN search.

Expected:

- HTTP 200.
- Six documents.
- Normalized VIN.
- One additional history record.

### 9.22 Restart Verification

```mermaid
flowchart TD
    SEARCH["Valid search"]
    WRITE["Persist history"]
    DB[("SQLite file")]
    STOP["Stop API"]
    START["Restart API"]
    READ["Verify existing history"]
    NEW["Execute another search"]

    SEARCH --> WRITE
    WRITE --> DB
    DB --> STOP
    STOP --> START
    START --> READ
    READ --> NEW
    NEW --> WRITE
```

Existing records should survive restart.

### 9.23 Integrity Verification

```sql
PRAGMA integrity_check;
```

Expected:

ok

### 9.24 Reported Database Verification

| Check | Result |
|---|---|
| Database exists | Passed |
| SearchHistories exists | Passed |
| Migration applied | Passed |
| VIN index exists | Passed |
| Successful records | Passed |
| Partial records | Passed |
| Failed records | Passed |
| Empty successful records | Passed |
| Business consistency | Passed |
| Invalid VIN exclusion | Passed |
| Valid record creation | Passed |
| VIN normalization | Passed |
| Restart persistence | Passed |
| SQLite integrity | Passed |
| Database Git exclusion | Passed |

Total: 15 of 15 developer-reported checks passed.

Raw SQL output has not been independently inspected.

---

## 10. Observability

### 10.1 Strategy

Use structured logging, metrics and tracing.

### 10.2 Logging

JSON console logs use UTC timestamps.

Events include:

- Search initiation.
- External request initiation.
- External operation completion.
- Source failure.
- Search outcome.
- Document count.
- Duration.
- Persistence failure.

Complete VIN values are not intentionally recorded in custom application logs.

Framework diagnostics require further privacy review.

### 10.3 Correlation

Use Activity trace identifiers where available.

Logging scopes include TraceId.

Response header:

X-Trace-Id

### 10.4 Metrics

Meter:

Keyloop.DocumentViewer

| Metric | Type |
|---|---|
| documentviewer.search.requests | Counter |
| documentviewer.search.results | Counter |
| documentviewer.documents.retrieved | Counter |
| documentviewer.external.failures | Counter |
| documentviewer.persistence.failures | Counter |
| documentviewer.search.duration | Histogram |
| documentviewer.external.duration | Histogram |

Duration values use milliseconds.

Metric labels use bounded status and source values.

VIN values are not metric labels.

### 10.5 Tracing

ActivitySource:

Keyloop.DocumentViewer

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

An interested listener is required.

Centralized telemetry export is not configured.

### 10.6 Health

GET /health

Basic application availability.

Database and external dependency readiness are not independently checked.

### 10.7 Runtime Observation

| Measurement | Value |
|---|---:|
| Sales duration | 1133 ms |
| Service duration | 1295 ms |
| Overall duration | 2732 ms |
| Documents | 6 |

These values describe one observed execution rather than benchmark results.

SearchHistory.DurationMs is captured before persistence.

Overall logged duration includes attempted persistence.

### 10.8 Diagnostics

```powershell
dotnet-counters ps
```

```powershell
$apiPid = (Get-NetTCPConnection -LocalPort 5100 -State Listen |
    Select-Object -First 1).OwningProcess

dotnet-counters monitor --process-id $apiPid --counters Keyloop.DocumentViewer
```

---

## 11. Reliability and Security

### 11.1 Concurrency

Both external operations start independently.

Task.WhenAll coordinates completion.

Task.Run is unnecessary for asynchronous HTTP I/O.

### 11.2 Theoretical Latency

Sales mock delay: 800 ms.

Service mock delay: 1200 ms.

Sequential waiting: 2000 ms.

Concurrent waiting: 1200 ms.

Theoretical reduction: 40 percent.

This excludes initialization, network overhead, Application processing and persistence.

It is not a measured production improvement.

### 11.3 Expected External Failures

- HttpRequestException.
- TimeoutException.
- Independent OperationCanceledException.
- JsonException.

Expected failures are handled independently.

Unexpected programming exceptions propagate.

### 11.4 Cancellation

CancellationToken propagates through:

- Controller.
- Application.
- HTTP clients.
- Repository.

Caller cancellation is not treated as ordinary external unavailability.

### 11.5 Timeout Strategy

| Setting | Default |
|---|---:|
| Attempt timeout | 3 seconds |
| Total pipeline timeout | 8 seconds |

HttpClient.Timeout is disabled to avoid competing timeout strategies.

The resilience pipeline timeout does not guarantee a strict end-to-end deadline.

Response buffering, deserialization, aggregation and persistence are not all covered by this timeout.

### 11.6 Retry Strategy

Maximum retries: one.

Maximum attempts: two.

Retryable outcomes:

- HttpRequestException.
- Eligible attempt timeout.
- HTTP 408.
- HTTP 429.
- HTTP 500.
- HTTP 502.
- HTTP 503.
- HTTP 504.

Initial delay: 200 milliseconds.

Exponential backoff, jitter and Retry-After are enabled.

Permanent client errors, caller cancellation and malformed JSON are not retried.

### 11.7 Resilience Pipeline

```mermaid
flowchart TD
    CLIENT["Typed HTTP Client"]
    TOTAL["Total Timeout - 8 seconds"]
    RETRY["Retry - Maximum one"]
    ATTEMPT["Attempt Timeout - 3 seconds"]
    TRANSPORT["HTTP Transport"]

    CLIENT --> TOTAL
    TOTAL --> RETRY
    RETRY --> ATTEMPT
    ATTEMPT --> TRANSPORT
```

### 11.8 Timeout Consistency

Source review identified inconsistent timeout translation between SalesApiClient and ServiceApiClient.

The corrective design translates Polly-specific timeout exceptions into standard TimeoutException in both clients.

Two additional Service timeout regression tests were proposed.

### 11.9 Deterministic Sorting

Document identifier sorting uses StringComparer.Ordinal in the corrective implementation.

### 11.10 Error Handling

ASP.NET Core exception middleware provides standardized error responses.

Internal exception details should not be exposed.

### 11.11 Correlation

Response.OnStarting registers X-Trace-Id before the response begins.

An existing error integration test is extended to verify the correlation header.

### 11.12 Security Controls

- Strict VIN validation.
- External metadata validation.
- EF Core persistence.
- Database constraints.
- Bounded retries.
- Standardized error responses.
- Synthetic development data.
- Development-only OpenAPI.
- Externalized configuration.

### 11.13 Security Review

Final checks include:

- Credential inspection.
- NuGet vulnerability inspection.
- Database artifact exclusion.
- Generated artifact exclusion.
- Configuration inspection.
- Error response verification.

Final scan outputs require confirmation.

### 11.14 Production Requirements

- HTTPS.
- Authentication.
- Authorization.
- Restricted host configuration.
- Trusted external endpoints.
- Secret management.
- Rate limiting.
- Data retention.
- Database access controls.
- Security monitoring.
- Full request deadline enforcement.

The assessment is not a fully hardened production deployment.

---

## 12. AI Collaboration

### 12.1 Objective

Use generative AI while retaining developer ownership.

### 12.2 Contributions

AI assisted with requirements, architecture, implementation, debugging, tests, coverage, source inspection, security review, database inspection and repository readiness planning.

### 12.3 Verification

Proposals are evaluated through compilation, runtime execution, automated tests, source inspection and generated verification artifacts.

### 12.4 Engineering Corrections

Identified issues included:

- Initial unresolved dependency injection.
- Missing aggregation tests.
- Inconsistent Service timeout handling.
- Obsolete MockApis HTTP examples.
- Culture-dependent identifier sorting.
- Potential correlation header loss.

### 12.5 Developer Ownership

The developer is responsible for understanding, reviewing, executing and explaining the solution.

### 12.6 Collaboration Evidence

AI-Collaboration.md records development sessions.

README.md will contain the required dedicated AI Collaboration Narrative.

---

## 13. Testing Strategy

### 13.1 Testing Pyramid

```mermaid
flowchart TD
    E2E["Running-process and Fresh Clone Verification"]
    INT["Integration Tests"]
    UNIT["Unit Tests"]

    E2E --> INT
    INT --> UNIT
```

### 13.2 Principles

- Arrange, Act, Assert.
- Independent initialization.
- Controlled synthetic data.
- Descriptive test names.
- Meaningful assertions.
- Bounded asynchronous waits.
- Isolated resources.

### 13.3 VIN Tests

VinValidatorTests.cs

43 cases covering validation and normalization.

### 13.4 Aggregation Tests

DocumentAggregationServiceTests.cs

Twenty intended scenarios cover:

- Complete success.
- Partial failure in both directions.
- Total failure.
- Empty results.
- Deterministic sorting.
- Cross-source duplicate IDs.
- Source assignment.
- Invalid VIN.
- Null request.
- Normalization.
- History outcomes.
- Persistence failure.
- Timeout handling.
- Invalid JSON.
- Unexpected exception propagation.

The tests were missing from the uploaded source snapshot and were proposed for restoration.

### 13.5 Concurrency Tests

DocumentAggregationConcurrencyTests.cs

Ten cases covering:

- Independent operation initiation.
- Completion ordering.
- Pre-cancellation.
- Retrieval cancellation.
- Token propagation.
- Independent source cancellation.
- Persistence cancellation.
- Persistence ordering.

TaskCompletionSource controls operation timing.

### 13.6 REST Integration

WebApplicationFactory hosts the actual API.

Controller, middleware and Application logic remain active.

External clients and repository are replaced.

Expected count: 18 tests.

### 13.7 SQLite Integration

Temporary file-backed databases use actual migrations and repository implementation.

Expected count: 12 tests.

Coverage includes history outcomes, reopened connections, repeated searches, database constraints and cancellation.

### 13.8 HTTP Resilience Integration

Actual typed clients and Polly policies remain active.

Only primary HTTP transport is replaced.

```mermaid
flowchart TD
    TEST["xUnit"]
    HOST["ResilienceTestHost"]
    DI["Production Registration"]
    CLIENT["Actual Typed Client"]
    TOTAL["Total Timeout"]
    RETRY["Retry"]
    ATTEMPT["Attempt Timeout"]
    HANDLER["Controlled HTTP Transport"]

    TEST --> HOST
    HOST --> DI
    DI --> CLIENT
    CLIENT --> TOTAL
    TOTAL --> RETRY
    RETRY --> ATTEMPT
    ATTEMPT --> HANDLER
```

Initial count: 20 cases.

Additional scenarios:

- Service timeout exhaustion.
- Service timeout recovery.

Corrected expected count: 22.

### 13.9 Automated Test Reconciliation

| Suite | Uploaded Passed | Corrected Target |
|---|---:|---:|
| VIN validation | 43 | 43 |
| Aggregation | 0 | 20 |
| Concurrency | 10 | 10 |
| REST integration | 18 | 18 |
| SQLite | 12 | 12 |
| HTTP resilience | 20 | 22 |
| Total | 103 | 125 |

Earlier milestones reported 123 tests.

The uploaded snapshot contained 103 passing tests.

The corrected target is 125.

Final execution requires confirmation.

### 13.10 Coverage Tools

Coverlet collects execution coverage.

ReportGenerator merges unit and integration Cobertura reports.

Configuration:

coverlet.runsettings

### 13.11 Internal Coverage Targets

| Metric | Target |
|---|---:|
| Overall line coverage | 85% |
| Branch coverage | 80% |
| Application line coverage | 90% |
| Aggregation line coverage | 95% |

These are internal targets, not official assessment requirements.

### 13.12 Uploaded Coverage Baseline

| Metric | Result |
|---|---:|
| Line coverage | 96.9% |
| Branch coverage | 64.5% |
| Method coverage | 98.7% |
| Full method coverage | 92.5% |
| Covered lines | 849 |
| Coverable lines | 876 |
| Covered branches | 80 |
| Total branches | 124 |

### 13.13 Assembly Coverage

| Assembly | Line Coverage |
|---|---:|
| API | 95.5% |
| Application | 98.6% |
| Domain | 100% |
| Infrastructure | 95.9% |

MockApis was absent from the report.

Duplicated coverage attachments were merged in the baseline.

A fresh report is required for corrected results.

### 13.14 Coverage Limitations

Coverage does not guarantee correctness.

Potential gaps include external response validation, configuration validation, metric values, activity attributes and mock simulation endpoints.

### 13.15 Smoke Test Matrix

| Scenario | Expected HTTP | Documents |
|---|---:|---:|
| Normal search | 200 | 6 |
| Lowercase VIN | 200 | 6 |
| Unknown VIN | 200 | 0 |
| Invalid length | 400 | N/A |
| Prohibited character | 400 | N/A |
| Health | 200 | N/A |
| OpenAPI | 200 | N/A |
| Unknown route | 404 | N/A |
| Sales failure | 200 | 3 |
| Service failure | 200 | 3 |
| Both fail | 503 | 0 |
| Sales timeout | 200 | 3 |
| Service timeout | 200 | 3 |
| Both time out | 503 | 0 |
| Sales empty | 200 | 3 |
| Service empty | 200 | 3 |
| Both empty | 200 | 0 |
| Mock process stopped | 503 | 0 |
| Recovery | 200 | 6 |
| Restore configuration | N/A | N/A |

Individual final HTTP execution artifacts remain pending.

### 13.16 Database Verification

Fifteen database verification checks were marked passed by the developer.

These include schema, migrations, consistency, valid and invalid request behaviour, normalization, restart persistence, integrity and Git exclusion.

### 13.17 Fresh Clone Verification

The repository should be cloned into a new directory.

Verification covers:

- Repository accessibility.
- Dependency restoration.
- Release build.
- Automated test execution.
- Clean database creation.
- MockApis startup.
- Main API startup.
- Normal and invalid searches.
- OpenAPI and health.
- Search history persistence.
- Clean Git status after execution.

Actual fresh clone results require confirmation.

### 13.18 Testing Limitations

Current tests do not independently establish:

- Production DNS and TLS behaviour.
- Real external availability.
- Production throughput.
- High-concurrency database performance.
- Complete response-body timeout coverage.
- Strict controller deadlines.
- Complete production security.
- Backup and disaster recovery.

---

## 14. Mock External Systems

### 14.1 Application

Keyloop.DocumentViewer.MockApis

Base URL:

http://localhost:5101

### 14.2 Sales Endpoint

GET /api/sales/documents/{vin}

Normal delay: 800 ms.

### 14.3 Service Endpoint

GET /api/service/documents/{vin}

Normal delay: 1200 ms.

### 14.4 External Response

| Property | Type |
|---|---|
| id | string |
| vin | string |
| name | string |
| createdAt | datetime |

### 14.5 Synthetic Dataset

Sample VIN:

1HGCM82633A004352

| ID | Name | Source | Date |
|---|---|---|---|
| SAL-001 | Purchase Invoice | Sales | 2025-01-12 |
| SAL-002 | Sales Agreement | Sales | 2025-01-13 |
| SAL-003 | Delivery Receipt | Sales | 2025-01-15 |
| SER-001 | Service History | Service | 2025-06-20 |
| SER-002 | Repair Invoice | Service | 2025-08-10 |
| SER-003 | Maintenance Report | Service | 2025-11-15 |

Unknown VIN:

1HGCM82633A004353

### 14.6 Simulation Modes

| Mode | Behaviour |
|---|---|
| success | Matching documents |
| empty | Empty collection |
| failure | HTTP 503 |
| timeout | Ten-second delay |
| unsupported | HTTP 400 |

### 14.7 Expected Outcomes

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

### 14.8 Limitations

Both logical systems share one process.

Stopping MockApis makes both systems unavailable.

Independent failures are simulated through configuration modes.

---

## 15. Configuration

### 15.1 Default Settings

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

### 15.2 Validation

- Absolute HTTP or HTTPS URLs.
- Positive attempt timeouts.
- Total timeout not less than attempt timeout.
- Supported retry counts.
- Positive retry delay.
- Supported simulation modes.

### 15.3 Test Configuration

| Setting | Local | Typical Test |
|---|---:|---:|
| Attempt timeout | 3s | 1s |
| Total timeout | 8s | 8s |
| Retries | 1 | 1 |
| Initial delay | 200ms | 100ms |

### 15.4 Temporary Overrides

```powershell
$env:ExternalApis__Sales__Mode = "failure"
$env:ExternalApis__Service__Mode = "success"
```

Restart the main API after changing simulation modes.

### 15.5 Restore Defaults

```powershell
Remove-Item Env:ExternalApis__Sales__Mode -ErrorAction SilentlyContinue
Remove-Item Env:ExternalApis__Service__Mode -ErrorAction SilentlyContinue
```

Both committed modes must be success.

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
|   |-- Keyloop.DocumentViewer.Api/
|   |   |-- Controllers/
|   |   |-- Program.cs
|   |   |-- appsettings.json
|   |   |-- Keyloop.DocumentViewer.Api.http
|   |
|   |-- Keyloop.DocumentViewer.Application/
|   |   |-- DTOs/
|   |   |-- Interfaces/
|   |   |-- Services/
|   |   |-- Validators/
|   |   |-- Observability/
|   |
|   |-- Keyloop.DocumentViewer.Domain/
|   |   |-- Entities/
|   |   |-- Enums/
|   |
|   |-- Keyloop.DocumentViewer.Infrastructure/
|   |   |-- Clients/
|   |   |-- Configuration/
|   |   |-- Models/
|   |   |-- Persistence/
|   |   |   |-- Configurations/
|   |   |   |-- Migrations/
|   |   |-- Repositories/
|   |   |-- DependencyInjection.cs
|   |
|   |-- Keyloop.DocumentViewer.MockApis/
|       |-- Controllers/
|       |-- Data/
|       |-- Models/
|       |-- Program.cs
|       |-- Keyloop.DocumentViewer.MockApis.http
|
|-- tests/
|   |-- Keyloop.DocumentViewer.UnitTests/
|   |   |-- Services/
|   |   |-- Validators/
|   |
|   |-- Keyloop.DocumentViewer.IntegrationTests/
|       |-- Controllers/
|       |-- Factories/
|       |-- Helpers/
|       |-- Persistence/
|       |-- Resilience/
|
|-- coverlet.runsettings
|-- .gitignore
|-- Keyloop.DocumentViewer.slnx
|-- README.md
```

Generated databases, compiled binaries and coverage artifacts are excluded from this simplified structure.

---

## 17. Local Deployment

### 17.1 Prerequisites

- .NET 10 SDK.
- Git.
- EF Core CLI.
- NuGet access.
- Visual Studio Code or equivalent IDE.

Optional:

- SQLite query client.
- ReportGenerator.
- dotnet-counters.

### 17.2 Restore and Build

```powershell
dotnet restore

dotnet build --configuration Release
```

### 17.3 EF Core CLI

If required:

```powershell
dotnet tool install --global dotnet-ef --version "10.0.*"
```

### 17.4 Apply Migrations

```powershell
dotnet ef database update --project src/Keyloop.DocumentViewer.Infrastructure --startup-project src/Keyloop.DocumentViewer.Api --configuration Release
```

### 17.5 Start MockApis

Terminal 1:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet run --project src/Keyloop.DocumentViewer.MockApis --configuration Release --no-build --no-launch-profile --urls http://localhost:5101
```

### 17.6 Start Main API

Terminal 2:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet run --project src/Keyloop.DocumentViewer.Api --configuration Release --no-build --no-launch-profile --urls http://localhost:5100
```

### 17.7 Deployment Diagram

```mermaid
flowchart TD
    CLIENT["HTTP Client"]

    subgraph LOCAL["Local Environment"]
        API["Main API - 5100"]
        MOCK["MockApis - 5101"]
        DB[("documentviewer.db")]
        VIEWER["SQLite Client"]
        MONITOR["Diagnostic Tools"]
    end

    CLIENT --> API
    API --> MOCK
    API --> DB
    VIEWER --> DB
    MONITOR -.-> API
```

### 17.8 Search Examples

```powershell
curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004352/documents

curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004353/documents

curl.exe -i http://localhost:5100/api/vehicles/ABC123/documents
```

### 17.9 Health and OpenAPI

```powershell
curl.exe -i http://localhost:5100/health

curl.exe -i http://localhost:5100/openapi/v1.json
```

### 17.10 Execute Tests

```powershell
dotnet test --configuration Release
```

Corrected expected test count: 125.

### 17.11 Install Coverage Tool

```powershell
dotnet tool install --global dotnet-reportgenerator-globaltool
```

### 17.12 Fresh Coverage Collection

```powershell
$coverageRun = Join-Path (Get-Location).Path ("TestResults/FinalCoverage-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
```

```powershell
dotnet test tests/Keyloop.DocumentViewer.UnitTests --collect:"XPlat Code Coverage" --settings coverlet.runsettings --results-directory "$coverageRun/UnitTests" --logger "trx;LogFileName=UnitTests.trx"
```

```powershell
dotnet test tests/Keyloop.DocumentViewer.IntegrationTests --collect:"XPlat Code Coverage" --settings coverlet.runsettings --results-directory "$coverageRun/IntegrationTests" --logger "trx;LogFileName=IntegrationTests.trx"
```

Both executions must succeed before merging coverage.

### 17.13 Combined Coverage Report

```powershell
$unitCoverage = Get-ChildItem "$coverageRun/UnitTests" -Recurse -Filter coverage.cobertura.xml | Select-Object -First 1

$integrationCoverage = Get-ChildItem "$coverageRun/IntegrationTests" -Recurse -Filter coverage.cobertura.xml | Select-Object -First 1

if (-not $unitCoverage -or -not $integrationCoverage) {
    throw "Coverage report is missing."
}

$reports = "$($unitCoverage.FullName);$($integrationCoverage.FullName)"

$reportDirectory = Join-Path $coverageRun "CoverageReport"

reportgenerator "-reports:$reports" "-targetdir:$reportDirectory" "-reporttypes:Html;TextSummary;MarkdownSummary;Cobertura;Badges" "-assemblyfilters:+Keyloop.DocumentViewer.*;-Keyloop.DocumentViewer.UnitTests;-Keyloop.DocumentViewer.IntegrationTests"
```

### 17.14 View Coverage

```powershell
Start-Process (Join-Path $reportDirectory "index.html")

Get-Content (Join-Path $reportDirectory "Summary.txt")
```

### 17.15 Repository Artifact Review

```powershell
git ls-files -- '*.db' '*.db-shm' '*.db-wal'

git check-ignore -v src/Keyloop.DocumentViewer.Api/documentviewer.db
```

Expected: no tracked generated databases.

### 17.16 Dependency Security

```powershell
dotnet list package --vulnerable --include-transitive
```

Review findings before modifying dependencies.

### 17.17 Fresh Clone Verification

From the original repository:

```powershell
$repoUrl = git remote get-url origin

$reviewPath = Join-Path "D:\" ("KeyloopFinalReview-" + (Get-Date -Format "yyyyMMdd-HHmmss"))

git clone $repoUrl $reviewPath

cd $reviewPath
```

Restore and build:

```powershell
dotnet restore

dotnet build --configuration Release --no-restore

dotnet test --configuration Release --no-build
```

Verify that a generated database is not included:

```powershell
Test-Path src/Keyloop.DocumentViewer.Api/documentviewer.db
```

Expected before migration: False.

Initialize the database:

```powershell
dotnet ef database update --project src/Keyloop.DocumentViewer.Infrastructure --startup-project src/Keyloop.DocumentViewer.Api --configuration Release
```

Start both application processes using the documented commands.

Verify normal, unknown and invalid VIN searches.

Inspect actual search history.

Verify Git status:

```powershell
git status
```

Expected: clean working tree.

### 17.18 Source Archive

If a source-only ZIP is required:

```powershell
git archive --format=zip --output=Keyloop-FinalSubmission.zip HEAD
```

The archive contains committed files only.

Inspect tracked contents before sharing.

### 17.19 Required Repository Contents

- Production source.
- Automated test source.
- Project files.
- Solution.
- EF Core migrations.
- Coverage configuration.
- System design.
- AI collaboration journal.
- README.
- Git ignore configuration.

### 17.20 Excluded Artifacts

- bin.
- obj.
- TestResults.
- CoverageReport.
- SQLite database files.
- Compiled binaries.
- Local archives.
- Environment secrets.
- Local logs.

---

## 18. Architecture Decision Records

| ID | Decision | Rationale |
|---|---|---|
| ADR-001 | Backend implementation | Demonstrate integration |
| ADR-002 | Clean Architecture | Maintainability |
| ADR-003 | SQLite | Local persistence |
| ADR-004 | Live retrieval | Avoid stale metadata |
| ADR-005 | Concurrent retrieval | Reduce external waiting |
| ADR-006 | HTTP 200 partial success | Preserve available results |
| ADR-007 | Supporting history | Tolerate persistence failure |
| ADR-008 | Typed clients | Encapsulate integrations |
| ADR-009 | Bounded resilience | Limit retry overhead |
| ADR-010 | Built-in observability | Simplify local execution |
| ADR-011 | Controlled concurrency tests | Verify ordering |
| ADR-012 | Source-specific identity | Preserve cross-source duplicates |
| ADR-013 | Controlled transport | Verify actual policies |
| ADR-014 | File-backed SQLite tests | Verify relational behaviour |
| ADR-015 | WebApplicationFactory | Verify actual HTTP pipeline |
| ADR-016 | Coverage reporting | Identify verification gaps |
| ADR-017 | Timeout translation | Consistent failure contract |
| ADR-018 | Ordinal sorting | Culture-independent ordering |
| ADR-019 | OnStarting correlation | Preserve handled error correlation |
| ADR-020 | Environment overrides | Reproducible smoke testing |
| ADR-021 | Actual database inspection | Verify running-process persistence |
| ADR-022 | Fresh clone verification | Verify repository reproducibility |

### ADR-022 Trade-off

A clean clone provides stronger reproducibility evidence than testing only the existing workspace.

It requires additional local setup and execution but helps identify missing files, undocumented dependencies and configuration assumptions.

---

## 19. Risks and Mitigation

| Risk | Mitigation |
|---|---|
| Sales unavailable | Partial success |
| Service unavailable | Partial success |
| Both sources unavailable | HTTP 503 |
| Slow dependency | Timeout strategies |
| Transient failure | Bounded retries |
| Retry amplification | Backoff and jitter |
| Invalid VIN | Input validation |
| Incorrect external vehicle | Metadata validation |
| Invalid JSON | Independent source handling |
| Duplicate IDs | Source-specific identity |
| Database unavailable | Persistence tolerance |
| Invalid database values | Constraints |
| Inconsistent business outcomes | Logic and consistency queries |
| Database path mismatch | Actual database inspection |
| Missing persistence | Count and restart verification |
| DI defects | Startup validation and tests |
| Concurrent DbContext access | Coordinated writes |
| Client disconnect | Cancellation |
| Sensitive logging | Logging review |
| Missing tests | Discovery reconciliation |
| Timeout inconsistency | Equivalent exception mapping |
| Correlation loss | Response.OnStarting |
| Misleading coverage | Explicit assembly scope |
| Configuration drift | Temporary overrides |
| Generated DB in Git | Artifact exclusion |
| Missing committed files | Fresh clone verification |
| Undocumented prerequisites | Explicit deployment instructions |
| Dependency vulnerabilities | NuGet vulnerability review |
| AI-generated defects | Source review and verification |

---

## 20. Future Enhancements

### 20.1 Frontend

VIN search, consolidated document display, filtering, source indicators and partial failure notifications.

### 20.2 Security

OAuth 2.0, OpenID Connect, authorization and dealership access controls.

### 20.3 Deployment

Evaluate Azure App Service, Azure Container Apps, AWS ECS and containerized deployment.

### 20.4 Database

Evaluate server-based relational databases, backup, recovery and high-concurrency workloads.

### 20.5 Resilience

Evaluate circuit breakers, rate limiting, concurrency limits and complete request deadlines.

### 20.6 Observability

Introduce OpenTelemetry exporters, centralized dashboards and alerting.

### 20.7 CI/CD

Automate build, tests, coverage, vulnerability scans and deployment.

### 20.8 Data Management

Evaluate retention, encryption, anonymization, backup and mandatory audit persistence.

### 20.9 Performance

Measure throughput, latency percentiles, concurrency, retry overhead and database contention.

---

## 21. Assessment Traceability

| Requirement | Implementation | Evidence |
|---|---|---|
| Unified VIN search | REST endpoint | Runtime and REST tests |
| Parallel requests | Task.WhenAll | Concurrency tests |
| Sales API | Mock endpoint | HTTP integration |
| Service API | Mock endpoint | HTTP integration |
| Consolidation | Aggregation service | Business logic tests |
| Source identification | DocumentDto.Source | Automated assertions |
| Persistent database | SQLite | SQLite integration |
| Actual persistence | Application database | 15 checks reported passed |
| Client stub | HTTP and OpenAPI | Documented harness |
| Architecture diagram | SystemDesign.md | Documented |
| Component roles | Architecture sections | Documented |
| Data flow | Sequence diagrams | Documented |
| Technology choices | Technology selection | Documented |
| Observability | Logs, metrics, tracing | Instrumentation |
| GenAI design | AI Collaboration section | Documented |
| Core tests | xUnit and Moq | Test suite |
| Coverage | Coverlet and ReportGenerator | Uploaded baseline |
| Source review | Repository inspection | Corrective findings |
| Security review | Configuration and scans | Final evidence pending |
| Smoke testing | Running processes | Execution artifacts pending |
| Repository reproducibility | Fresh clone | Pending |
| README instructions | Build, run, test | Pending |
| AI narrative | README | Pending |
| Video | Technical walkthrough | Pending |

---

## 22. Final Quality Gates

### 22.1 Automated Verification

- [ ] Fresh Release build succeeds.
- [ ] All seven projects are present.
- [ ] Corrected unit test count is 73.
- [ ] Corrected integration test count is 52.
- [ ] All 125 tests pass.
- [ ] Updated coverage is reviewed.
- [ ] Security scan results are reviewed.

### 22.2 Database Verification

Developer-reported completion:

- [x] Application database exists.
- [x] SearchHistories table exists.
- [x] InitialCreate migration applied.
- [x] VIN index exists.
- [x] Successful records verified.
- [x] Partial records verified.
- [x] Failed records verified.
- [x] Empty successful records verified.
- [x] Business consistency verified.
- [x] Invalid VIN creates no records.
- [x] Valid VIN creates one record.
- [x] Normalized VIN persisted.
- [x] Records survive restart.
- [x] SQLite integrity check.
- [x] Database excluded from Git.

### 22.3 Repository Verification

- [ ] Latest implementation committed.
- [ ] Required source files tracked.
- [ ] Database migrations committed.
- [ ] Generated artifacts excluded.
- [ ] Credentials excluded.
- [ ] Fresh clone succeeds.
- [ ] Dependencies restore.
- [ ] Release build succeeds.
- [ ] Corrected automated tests pass.
- [ ] Database created from migrations.
- [ ] Both applications start.
- [ ] Fresh clone HTTP checks pass.
- [ ] Fresh clone history persistence verified.
- [ ] Git status remains clean.

### 22.4 Submission

- [ ] Documentation matches final evidence.
- [ ] README completed.
- [ ] README AI Collaboration Narrative included.
- [ ] Repository accessibility verified.
- [ ] Default simulation configuration restored.
- [ ] Assessment video completed.
- [ ] Submission links reviewed.

---

## 23. Development Status

### 23.1 Implemented Foundation

- Lightweight Clean Architecture.
- Domain and Application contracts.
- VIN validation.
- Document aggregation.
- Mock external systems.
- Typed HTTP clients.
- SQLite persistence.
- EF Core migrations.
- REST API.
- Dependency injection.
- HTTP resilience.
- Observability instrumentation.
- Unit and integration test infrastructure.

### 23.2 Corrective Improvements

- Restore aggregation tests.
- Correct concurrency test organization.
- Align Service timeout translation.
- Add Service timeout regression tests.
- Add explicit Application project reference.
- Apply ordinal sorting.
- Correct mock HTTP examples.
- Improve error response correlation.

### 23.3 Uploaded Verification Baseline

Passing tests: 103.

Line coverage: 96.9 percent.

Branch coverage: 64.5 percent.

Method coverage: 98.7 percent.

### 23.4 Corrected Target

- Unit tests: 73.
- Integration tests: 52.
- Total tests: 125.

Final corrected execution evidence requires confirmation.

### 23.5 Database Verification

Fifteen database verification checks were marked passed by the developer.

### 23.6 Current Stage

Final repository and fresh clone verification.

### 23.7 Remaining Activities

- Record final automated test results.
- Record corrected coverage.
- Record security scan results.
- Record final smoke test outcomes.
- Complete fresh clone verification.
- Complete README.md.
- Complete AI Collaboration Narrative.
- Review submission repository.
- Record assessment video.
- Prepare technical walkthrough.

---

## 24. Conclusion

The Keyloop Unified Document Viewer provides a backend solution for consolidated vehicle document retrieval across two mocked dealership systems.

Lightweight Clean Architecture separates HTTP, Application, Domain and Infrastructure responsibilities.

Concurrent retrieval reduces unnecessary sequential waiting.

Independent failure handling preserves successful results.

SQLite provides persistent search history without duplicating externally owned documents.

Bounded retries, timeouts, cancellation, structured logging, metrics and tracing support reliability.

Source inspection identified missing aggregation tests and inconsistent Service timeout handling.

Corrective implementations and regression tests were prepared.

The uploaded baseline contained 103 passing tests.

The corrected suite is expected to contain 125 tests.

All 15 actual database verification checks were marked passed by the developer.

Fresh clone verification provides further confidence in repository reproducibility.

Final measured results and submission readiness remain subject to actual execution confirmation.

Generative AI contributed throughout development while developer ownership, technical understanding and evidence-based verification remain central to solution quality.