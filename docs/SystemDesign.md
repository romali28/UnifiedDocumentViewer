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
| Testing | xUnit and Moq |
| Code Coverage | Coverlet and ReportGenerator |
| Current Stage | End-to-End Verification |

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
11. Scalability, Reliability and Security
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

Automotive dealerships use multiple applications to manage vehicle sales, service operations and related documents.

Vehicle documents may be distributed across independent dealership systems.

Employees may need to access multiple systems to obtain information about a single vehicle.

A unified retrieval service reduces this fragmented workflow.

### 1.2 Problem Statement

Dealership employees require a single mechanism to retrieve vehicle-related documents from the Sales System and Service System using a Vehicle Identification Number.

The application must consolidate documents and identify their originating systems.

### 1.3 Project Objective

Build a backend service that:

- Accepts a VIN.
- Validates and normalizes input.
- Retrieves documents from two external systems.
- Initiates external operations concurrently.
- Consolidates successful responses.
- Identifies document sources.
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

The backend service is selected as the primary implementation layer.

### 2.2 In Scope

- VIN-based REST API.
- VIN validation and normalization.
- Mock Sales and Service APIs.
- Concurrent external retrieval.
- Document aggregation.
- Source identification.
- Deterministic document sorting.
- Partial and total failure handling.
- Persistent search history.
- SQLite and EF Core migrations.
- Typed HTTP clients.
- Configurable HTTP resilience.
- Cancellation propagation.
- Structured logging.
- Metrics and tracing instrumentation.
- Request correlation.
- Basic health monitoring.
- OpenAPI.
- HTTP request test harness.
- Unit and integration testing.
- Code coverage reporting.
- Running-process smoke testing.
- Technical documentation.

### 2.3 Out of Scope

- Complete graphical frontend.
- Real dealership integrations.
- Real customer document content.
- Document binary storage.
- Document rendering.
- Document upload and deletion.
- Production authentication and authorization.
- Production cloud deployment.
- Distributed caching.
- Message brokers.
- Distributed databases.
- VIN checksum verification.
- Actual vehicle existence verification.
- Formal production workload testing.
- Production disaster recovery.

---

## 3. Functional Requirements

| ID | Requirement | Description |
|---|---|---|
| FR-01 | Unified search | One VIN-based endpoint |
| FR-02 | VIN validation | Reject invalid formats |
| FR-03 | Normalization | Trim and uppercase VIN |
| FR-04 | Sales integration | Retrieve Sales documents |
| FR-05 | Service integration | Retrieve Service documents |
| FR-06 | Concurrent retrieval | Start both external operations independently |
| FR-07 | Aggregation | Consolidate successful documents |
| FR-08 | Source identification | Identify originating system |
| FR-09 | Sorting | Return deterministic newest-first results |
| FR-10 | Partial failure | Preserve healthy source documents |
| FR-11 | Total failure | Return HTTP 503 |
| FR-12 | Empty results | Return successful empty collections |
| FR-13 | Persistence | Attempt to persist completed valid searches |
| FR-14 | Persistence tolerance | Preserve documents when history writes fail |
| FR-15 | API documentation | Provide OpenAPI and HTTP examples |
| FR-16 | Health | Expose basic availability information |
| FR-17 | Cancellation | Propagate caller cancellation |
| FR-18 | Resilience | Retry eligible transient failures |
| FR-19 | Correlation | Return request trace identifiers |

### 3.1 Sorting

Documents are ordered by:

1. CreatedAt descending.
2. DocumentSource ascending.
3. Document ID using ordinal comparison.

Ordinal comparison avoids culture-dependent technical identifier ordering.

### 3.2 Partial Failure

A failed source must not invalidate documents retrieved from the other source.

The response identifies failed sources.

### 3.3 Total Failure

If both external systems fail, the API returns HTTP 503 with a Failed search outcome.

### 3.4 Search History

Completed valid searches attempt to persist:

- VIN.
- Search timestamp.
- Document count.
- Search status.
- Sales outcome.
- Service outcome.
- Duration before persistence.

---

## 4. Non-Functional Requirements

### 4.1 Performance

- Execute independent external operations concurrently.
- Use asynchronous HTTP communication.
- Avoid unnecessary thread blocking.
- Avoid duplicating external documents.
- Record operation durations.
- Bound retry attempts and HTTP pipeline timeouts.

### 4.2 Reliability

- Handle source failures independently.
- Preserve available results.
- Retry eligible transient failures.
- Propagate caller cancellation.
- Handle persistence failures separately.

### 4.3 Maintainability

- Separate responsibilities.
- Apply dependency inversion.
- Externalize configuration.
- Use explicit project dependencies.
- Keep implementation readable.
- Avoid unnecessary abstractions.

### 4.4 Scalability

- Use stateless API request processing.
- Manage HTTP handler lifetimes.
- Support future horizontal scaling.
- Evaluate database limitations for production.

### 4.5 Testability

- Use dependency interfaces.
- Support controlled failure simulation.
- Verify actual HTTP contracts.
- Verify relational database behaviour.
- Verify actual resilience policies.
- Inspect test discovery and coverage.

### 4.6 Observability

- Structured logging.
- Request correlation.
- Source-specific metrics.
- Search outcome metrics.
- Duration histograms.
- Custom tracing instrumentation.

### 4.7 Security

- Validate incoming VIN values.
- Validate external response metadata.
- Use synthetic data.
- Avoid unnecessary sensitive logging.
- Keep secrets outside source control.
- Use standardized error responses.

### 4.8 Portability

Local execution requires .NET 10, SQLite and NuGet dependencies.

A separate database server or cloud subscription is not required.

---

## 5. Assumptions and Business Rules

### 5.1 VIN Format

A normalized VIN contains exactly 17 permitted alphanumeric characters.

The letters I, O and Q are prohibited.

Lowercase input is normalized to uppercase.

Surrounding whitespace is removed.

Malformed internal characters are not silently repaired.

VIN format validation does not prove actual vehicle existence or checksum validity.

### 5.2 External Contract

External systems expose REST APIs returning document metadata.

Document binary content is outside the selected implementation.

### 5.3 Document Identity

Document identifiers are assumed unique within their originating systems.

Logical identity consists of source and external document ID.

Duplicate IDs across different systems are retained.

### 5.4 Source of Truth

External systems remain authoritative for document metadata.

Documents are retrieved on demand.

### 5.5 Partial Success

Partial business success returns HTTP 200 with PartialSuccess and failed source information.

HTTP 206 is not used because it represents HTTP partial-content semantics.

### 5.6 Empty Results

An empty successful response is a valid business outcome.

An unknown VIN may return HTTP 200 with zero documents.

### 5.7 Supporting Persistence

Search history is supporting operational information rather than mandatory compliance audit storage.

A failed history write does not invalidate successfully retrieved documents.

### 5.8 Mock Deployment

The main API and MockApis execute in separate local processes.

Sales and Service are two logical systems within the MockApis process.

### 5.9 Client Stub

The backend implementation uses:

- HTTP request examples.
- OpenAPI.
- Browser requests.
- cURL.

A full graphical frontend is not required for the selected backend scope.

---

## 6. REST API Contract

### 6.1 Unified Document Search

Method:

GET

Endpoint:

/api/vehicles/{vin}/documents

Base URL:

http://localhost:5100

### 6.2 Request Parameter

| Parameter | Type | Required |
|---|---|---|
| vin | string | Yes |

### 6.3 Response Model

| Property | Type | Description |
|---|---|---|
| vin | string | Normalized VIN |
| status | string | Overall outcome |
| totalDocuments | integer | Retrieved document count |
| isPartialResult | boolean | Partial success indicator |
| failedSources | array | Failed source systems |
| documents | array | Consolidated document collection |

### 6.4 Document Model

| Property | Type |
|---|---|
| id | string |
| name | string |
| source | string |
| createdAt | datetime |

### 6.5 Successful Response

HTTP 200 OK.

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

The normal configured sample dataset contains six documents.

### 6.6 Partial Success

HTTP 200 OK.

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

### 6.8 Empty Result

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

### 6.9 Invalid VIN

HTTP 400 Bad Request.

Illustrative ProblemDetails response:

```json
{
  "title": "Invalid VIN",
  "status": 400,
  "detail": "VIN must contain exactly 17 permitted alphanumeric characters and must not contain I, O or Q."
}
```

ASP.NET Core may include additional ProblemDetails properties.

### 6.10 HTTP Status Mapping

| Outcome | HTTP Status |
|---|---|
| Success | 200 |
| PartialSuccess | 200 |
| Successful empty result | 200 |
| Invalid VIN | 400 |
| Unknown route | 404 |
| Both sources fail | 503 |
| Unexpected exception | 500 |

### 6.11 Health Endpoint

GET /health

Provides basic application availability information.

External dependency and database readiness checks are not configured.

### 6.12 OpenAPI

GET /openapi/v1.json

Available in Development.

### 6.13 Correlation

Response header:

X-Trace-Id

The proposed final middleware uses Response.OnStarting to preserve correlation for normal and handled error responses.

---

## 7. Technology Selection and Justification

| Technology | Justification |
|---|---|
| ASP.NET Core | REST endpoints, middleware and dependency injection |
| C# | Strong typing and asynchronous programming |
| .NET 10 | Modern .NET platform with long-term support |
| Clean Architecture | Separation and independent testability |
| SQLite | Persistent local storage |
| EF Core | Entity mapping, constraints and migrations |
| IHttpClientFactory | Managed HTTP handler lifetimes |
| Task.WhenAll | Coordination of concurrent I/O |
| Polly | Configurable resilience strategies |
| ILogger | Structured diagnostic logging |
| System.Diagnostics.Metrics | Built-in application metrics |
| ActivitySource | Custom tracing instrumentation |
| xUnit | Automated test execution |
| Moq | Dependency isolation |
| WebApplicationFactory | Actual REST pipeline testing |
| Controlled HTTP transport | Real resilience policy verification |
| Coverlet | Coverage collection |
| ReportGenerator | Combined coverage reporting |
| Git and GitHub | Source control and change traceability |
| ChatGPT | AI-assisted engineering collaboration |

### 7.1 Alternatives

| Selected | Alternative | Reason |
|---|---|---|
| Controllers | Minimal APIs | Explicit endpoint responsibilities |
| Layered architecture | Single project | Independent testability |
| SQLite | SQL Server | Simplified local execution |
| REST | GraphQL | Sufficient for VIN retrieval |
| Concurrent retrieval | Sequential retrieval | Reduced external waiting |
| Polly | Manual retries | Composable resilience strategies |
| ILogger | Serilog | Built-in functionality is sufficient |
| Live retrieval | Local caching | Avoid stale metadata |
| Local deployment | Cloud deployment | Assessment simplicity |

---

## 8. System Architecture

### 8.1 Architectural Approach

The application follows lightweight Clean Architecture.

Business logic depends on Application interfaces.

Infrastructure provides concrete implementations.

Dependency injection connects contracts to implementations at the API composition root.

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

### 8.3 API Layer

Responsibilities:

- HTTP endpoint exposure.
- Request validation.
- HTTP status mapping.
- JSON serialization.
- Middleware configuration.
- Dependency injection composition.
- Error handling.
- OpenAPI.
- Health endpoint.
- Request correlation.

Primary components:

- VehicleDocumentsController.
- Program.cs.
- appsettings.json.
- HTTP request harness.

### 8.4 Application Layer

Responsibilities:

- VIN normalization and validation.
- Business logic.
- External dependency contracts.
- Concurrent retrieval.
- Independent failure handling.
- Aggregation and sorting.
- Search history coordination.
- Metrics and tracing.

Primary components:

- DocumentAggregationService.
- VinValidator.
- Application interfaces.
- DTOs.
- DocumentViewerMetrics.
- DocumentViewerTracing.

### 8.5 Domain Layer

Responsibilities:

- Core business entities.
- Business enumerations.
- Framework-independent domain representation.

Components:

- VehicleDocument.
- SearchHistory.
- DocumentSource.
- SearchStatus.

### 8.6 Infrastructure Layer

Responsibilities:

- External HTTP communication.
- Typed client implementation.
- Resilience configuration.
- JSON deserialization.
- External metadata validation.
- Domain mapping.
- SQLite persistence.
- EF Core migrations.
- Infrastructure registration.

### 8.7 MockApis

Responsibilities:

- Simulate Sales and Service systems.
- Provide synthetic document data.
- Simulate delays.
- Simulate empty results.
- Simulate HTTP failures.
- Simulate timeouts.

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

### 8.9 Dependency Rules

- Domain has no project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- API depends on Application and Infrastructure.
- MockApis remains independent.

An explicit Application reference in the API project improves dependency clarity.

### 8.10 Successful Request Sequence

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
    D->>D: Normalize VIN

    par Sales retrieval
        D->>S: Retrieve documents
        S-->>D: Sales documents
    and Service retrieval
        D->>V: Retrieve documents
        V-->>D: Service documents
    end

    D->>D: Determine search status
    D->>D: Aggregate and sort
    D->>R: Persist search history
    R->>DB: SaveChangesAsync
    DB-->>R: Persistence outcome
    R-->>D: Complete
    D-->>A: Search response
    A-->>C: HTTP 200
```

### 8.11 Partial Failure Sequence

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Main API
    participant D as Aggregation Service
    participant S as Sales API
    participant V as Service API
    participant R as Repository

    C->>A: Search by VIN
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
    D->>R: Persist partial history
    R-->>D: Complete
    D-->>A: Available documents
    A-->>C: HTTP 200
```

### 8.12 Request Processing

1. Receive VIN.
2. Validate input.
3. Normalize VIN.
4. Check cancellation.
5. Start search instrumentation.
6. Initiate both external operations.
7. Execute resilience strategies.
8. Handle expected failures independently.
9. Await Task.WhenAll.
10. Determine overall search status.
11. Aggregate successful documents.
12. Sort documents deterministically.
13. Construct history record.
14. Attempt persistence.
15. Record completion telemetry.
16. Return HTTP response.

### 8.13 Application Contracts

ISalesApiClient:

Asynchronous Sales document retrieval.

IServiceApiClient:

Asynchronous Service document retrieval.

ISearchHistoryRepository:

Asynchronous search history persistence.

IDocumentAggregationService:

Unified document search behaviour.

All asynchronous contracts support CancellationToken.

### 8.14 Dependency Injection

| Component | Lifetime |
|---|---|
| DocumentAggregationService | Scoped |
| SearchHistoryRepository | Scoped |
| AppDbContext | Scoped |
| SalesApiClient | Transient typed client |
| ServiceApiClient | Transient typed client |

IHttpClientFactory manages underlying handler lifetimes.

### 8.15 Startup Validation

The API enables:

- ValidateScopes.
- ValidateOnBuild.

These settings help detect invalid registrations and service lifetimes.

### 8.16 Architecture Trade-offs

Layer separation introduces additional projects and interfaces.

The trade-off is justified by maintainability, testability and replaceable integrations.

Unnecessary distributed infrastructure is intentionally avoided.

---

## 9. Database Design

### 9.1 Persistence Strategy

SQLite stores search history.

External systems remain authoritative for document metadata.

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

| Value | Numeric Representation |
|---|---:|
| Sales | 1 |
| Service | 2 |

### 9.4 SearchHistory

| Property | Type |
|---|---|
| Id | Guid |
| Vin | string |
| SearchedAt | DateTimeOffset |
| TotalDocuments | int |
| Status | SearchStatus |
| SalesSucceeded | bool |
| ServiceSucceeded | bool |
| DurationMs | long |

### 9.5 SearchStatus

| Value | Numeric Representation |
|---|---:|
| Success | 1 |
| PartialSuccess | 2 |
| Failed | 3 |

The database stores numeric values.

The public API serializes readable enum strings.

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

### 9.8 Constraints

- Unique primary key.
- Required VIN.
- VIN length equals 17.
- Non-negative document count.
- Non-negative duration.
- Supported SearchStatus.
- Required timestamp.
- Required source outcome flags.

VIN index:

IX_SearchHistories_Vin

### 9.9 Repository

Application defines ISearchHistoryRepository.

Infrastructure implements SearchHistoryRepository using AppDbContext.

Application remains independent of EF Core.

### 9.10 Migrations

InitialCreate defines the database schema.

Migration files and model snapshot are committed.

Generated database files are excluded from source control.

### 9.11 Database Location

Connection string:

Data Source=documentviewer.db

Relative paths are resolved against the API content root.

Expected location:

src/Keyloop.DocumentViewer.Api/documentviewer.db

### 9.12 Persistence Ordering

Both external operations complete before database persistence.

AppDbContext is scoped and is not thread-safe.

External operations do not independently access the same DbContext.

### 9.13 Persistence Failure Handling

History persistence failures are logged and measured.

Successful document retrieval remains available.

Caller cancellation propagates.

Broad persistence exception handling is an intentional assessment trade-off that can conceal unexpected repository defects.

### 9.14 Database Scalability

SQLite is suitable for local assessment execution.

Production considerations include concurrent writes, backup, recovery and multi-instance deployment.

Potential alternatives:

- PostgreSQL.
- SQL Server.
- Azure SQL Database.

---

## 10. Observability

### 10.1 Strategy

Use structured logging, metrics and custom tracing instrumentation.

### 10.2 Structured Logging

The main API uses JSON console logging with UTC timestamps.

Recorded events include:

- Search initiation.
- Source operation initiation.
- Source completion.
- Source failure.
- Search outcome.
- Retrieved document count.
- Overall duration.
- Persistence failure.

Custom application logs avoid intentionally recording complete VIN values.

Framework diagnostics require further production privacy review.

### 10.3 Correlation

Use the current Activity trace identifier where available.

Logging scopes contain TraceId.

Response header:

X-Trace-Id

### 10.4 Metrics

Meter name:

Keyloop.DocumentViewer

| Metric | Instrument |
|---|---|
| documentviewer.search.requests | Counter |
| documentviewer.search.results | Counter |
| documentviewer.documents.retrieved | Counter |
| documentviewer.external.failures | Counter |
| documentviewer.persistence.failures | Counter |
| documentviewer.search.duration | Histogram |
| documentviewer.external.duration | Histogram |

Durations are measured in milliseconds.

Metric dimensions use bounded source and status values.

VINs are not metric labels.

### 10.5 Custom Tracing

ActivitySource:

Keyloop.DocumentViewer

Activities:

- DocumentSearch.
- FetchExternalDocuments.
- PersistSearchHistory.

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

Custom activities require an interested listener.

Centralized trace export is not configured.

### 10.6 Health Monitoring

GET /health

The endpoint checks basic application availability.

It does not independently verify SQLite or external dependency readiness.

### 10.7 Runtime Observation

| Measurement | Observed Example |
|---|---:|
| Sales duration | 1133 ms |
| Service duration | 1295 ms |
| Overall search duration | 2732 ms |
| Documents | 6 |

These values describe one observed execution, not formal benchmarks.

SearchHistory.DurationMs is measured before persistence.

Overall logged search duration includes attempted persistence.

### 10.8 Diagnostic Commands

```powershell
dotnet-counters ps
```

```powershell
$apiPid = (Get-NetTCPConnection -LocalPort 5100 -State Listen | Select-Object -First 1).OwningProcess

dotnet-counters monitor --process-id $apiPid --counters Keyloop.DocumentViewer
```

### 10.9 Future Monitoring

- OpenTelemetry exporters.
- Centralized logging.
- Application Insights.
- Latency percentiles.
- Dependency readiness checks.
- Failure-rate alerting.
- Persistence failure alerts.

---

## 11. Scalability, Reliability and Security

### 11.1 Concurrent Processing

Sales and Service operations start independently.

Task.WhenAll coordinates completion.

Task.Run is unnecessary for asynchronous HTTP I/O.

### 11.2 Theoretical Latency

Normal mock delays:

- Sales: 800 ms.
- Service: 1200 ms.

Sequential waiting:

800 + 1200 = 2000 ms.

Concurrent waiting:

max(800, 1200) = 1200 ms.

Theoretical reduction:

40 percent.

This excludes network, initialization, application and persistence overhead.

It is not a measured production performance improvement.

### 11.3 Expected External Failures

- HttpRequestException.
- TimeoutException.
- Independent OperationCanceledException.
- JsonException.

Expected source failures are handled independently.

Unexpected programming errors propagate.

### 11.4 Cancellation

CancellationToken propagates through the controller, Application, HTTP clients and repository.

Caller cancellation is not converted into ordinary external failure.

### 11.5 HTTP Client Management

Typed clients use IHttpClientFactory.

HTTP handler lifetimes are managed by the factory.

### 11.6 Timeout Strategy

| Setting | Default |
|---|---:|
| Attempt timeout | 3 seconds |
| Total pipeline timeout | 8 seconds |

The total timeout wraps the retry strategy.

HttpClient.Timeout is disabled to avoid competing timeout policies.

Polly-specific timeout exceptions are translated into standard TimeoutException within Infrastructure.

The resilience timeout does not cover every stage of response buffering, deserialization, aggregation and database persistence.

### 11.7 Retry Strategy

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

Permanent client errors and malformed JSON are not retried.

Caller cancellation is not retried.

Initial retry delay:

200 milliseconds.

Exponential backoff, jitter and Retry-After support are enabled.

### 11.8 Resilience Pipeline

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

### 11.9 Retry Trade-offs

Retries may increase latency and dependency traffic.

Bounded retries, backoff and jitter reduce retry amplification.

### 11.10 Timeout Consistency Correction

The final source review identified inconsistent timeout translation between SalesApiClient and ServiceApiClient.

The corrective design ensures both clients translate Polly TimeoutRejectedException into TimeoutException.

This preserves the Application failure contract.

Two Service timeout regression tests were proposed.

Final execution confirmation remains required.

### 11.11 Deterministic Sorting

Document identifiers use StringComparer.Ordinal.

Technical identifier ordering remains independent of server culture.

### 11.12 Error Handling

ASP.NET Core exception middleware provides standardized error responses.

Unexpected exception details are not intended to be exposed to clients.

### 11.13 Correlation Middleware

The final proposed implementation registers X-Trace-Id through Response.OnStarting.

This avoids losing correlation during handled error response generation.

```mermaid
flowchart TD
    REQUEST["Incoming request"]
    CORR["Register OnStarting callback"]
    ERROR["Exception handling middleware"]
    API["Controller"]
    RESULT["Normal or handled error response"]
    HEADER["Apply X-Trace-Id"]

    REQUEST --> CORR
    CORR --> ERROR
    ERROR --> API
    API --> RESULT
    RESULT --> HEADER
```

An existing HTTP 500 integration test is extended to assert the correlation header.

### 11.14 Security Controls

- Strict VIN validation.
- External document validation.
- EF Core parameterized persistence.
- Database constraints.
- Bounded retries.
- Standardized error responses.
- Synthetic development data.
- Restricted Development OpenAPI.
- Externalized configuration.
- Limited custom sensitive logging.

### 11.15 Security Review

Final repository checks include:

- Hardcoded credential inspection.
- Dependency vulnerability inspection.
- Database artifact exclusions.
- Build artifact exclusions.
- Test artifact exclusions.
- External endpoint configuration review.
- Error response regression verification.

Final scan results remain subject to local confirmation.

### 11.16 Production Security Requirements

Production deployment requires additional controls:

- HTTPS.
- Authentication.
- Authorization.
- Restricted host configuration.
- Trusted external endpoints.
- Secret management.
- Rate limiting.
- Data retention policies.
- Stored identifier access controls.
- Security monitoring.
- Full request deadline enforcement.

The assessment is not a fully hardened production deployment.

---

## 12. AI Collaboration

### 12.1 Objective

Use AI to assist engineering work while retaining developer responsibility.

### 12.2 Contributions

AI assisted with:

- Scenario selection.
- Requirement analysis.
- Architecture.
- API contracts.
- Domain modelling.
- Database design.
- External clients.
- Concurrent retrieval.
- Resilience.
- Observability.
- Automated testing.
- Coverage reporting.
- Source inspection.
- Security review.
- Smoke testing.

### 12.3 Verification

AI-generated proposals are evaluated through compilation, runtime execution, automated tests, source inspection and generated verification artifacts.

### 12.4 Observed Corrections

The development process identified:

- Initial unresolved dependency injection.
- Missing aggregation tests in the uploaded snapshot.
- Inconsistent Service timeout exception translation.
- Obsolete MockApis HTTP examples.
- Culture-dependent document ID ordering.
- Potential correlation header loss during exception handling.

These findings informed corrective implementations.

### 12.5 Developer Ownership

The developer remains responsible for:

- Understanding requirements.
- Reviewing generated code.
- Applying justified changes.
- Executing the application.
- Reviewing actual verification results.
- Maintaining documentation.
- Explaining technical decisions.

### 12.6 Documentation

AI-Collaboration.md records detailed development sessions.

README.md will contain the required dedicated AI Collaboration Narrative.

---

## 13. Testing Strategy

### 13.1 Objectives

Verify business logic, concurrency, cancellation, REST contracts, actual persistence, resilience and running-process integration.

### 13.2 Testing Pyramid

```mermaid
flowchart TD
    E2E["Running-process Smoke Tests"]
    INT["Integration Tests"]
    UNIT["Unit Tests"]

    E2E --> INT
    INT --> UNIT
```

### 13.3 Testing Principles

- Arrange, Act, Assert.
- Independent test setup.
- Controlled synthetic inputs.
- Descriptive test names.
- Explicit expected outcomes.
- Meaningful assertions.
- Bounded asynchronous waits.
- Isolated test resources.

### 13.4 Unit Test Project

Keyloop.DocumentViewer.UnitTests

References:

- Application.
- Domain.

### 13.5 Integration Test Project

Keyloop.DocumentViewer.IntegrationTests

References the required production projects.

Uses WebApplicationFactory, SQLite and controlled HTTP transport.

### 13.6 VIN Validation Tests

VinValidatorTests.cs

| Category | Cases |
|---|---:|
| Valid formats | 7 |
| Invalid lengths | 4 |
| Prohibited characters | 6 |
| Invalid characters | 10 |
| Null and whitespace | 6 |
| Normalization | 5 |
| Empty normalization | 4 |
| Malformed preservation | 1 |
| Total | 43 |

### 13.7 Document Aggregation Tests

DocumentAggregationServiceTests.cs

Intended coverage:

- Complete success.
- Partial success in both directions.
- Total failure.
- Successful empty responses.
- Deterministic sorting.
- Cross-source duplicate identifiers.
- Source mapping.
- Invalid VIN.
- Null request.
- Normalization.
- Successful history.
- Partial history.
- Failed history.
- Persistence failure tolerance.
- Timeout handling.
- JSON failure.
- Unexpected exception propagation.

Expected test count:

20.

These tests were missing from the uploaded snapshot and were proposed for restoration.

### 13.8 Unit Test Isolation

```mermaid
flowchart TD
    TEST["xUnit"]
    SUT["DocumentAggregationService"]
    SALES["Mock Sales Client"]
    SERVICE["Mock Service Client"]
    REPO["Mock Repository"]

    TEST --> SUT
    SUT --> SALES
    SUT --> SERVICE
    SUT --> REPO
```

### 13.9 Concurrency Tests

DocumentAggregationConcurrencyTests.cs

| No. | Scenario |
|---:|---|
| 1 | Both operations start concurrently |
| 2 | Sales completes first |
| 3 | Service completes first |
| 4 | Pre-cancelled request |
| 5 | Cancellation during retrieval |
| 6 | API token propagation |
| 7 | Repository token propagation |
| 8 | Independent source cancellation |
| 9 | Cancellation during persistence |
| 10 | Persistence ordering |

### 13.10 Deterministic Concurrency

TaskCompletionSource controls asynchronous operation completion.

Both operations must start before either is released.

A bounded safety timeout prevents indefinite test execution.

### 13.11 REST API Integration Tests

VehicleDocumentsControllerTests.cs

CustomWebApplicationFactory hosts the actual API.

External HTTP clients and repository dependencies are replaced.

Expected test count:

18.

Scenarios include successful retrieval, validation, failure mapping, empty responses, persistence tolerance, unexpected exceptions, health, OpenAPI and correlation.

### 13.12 SQLite Integration Tests

SearchHistoryRepositoryTests.cs

SqliteTestDatabase creates isolated temporary databases.

Actual migrations and repository implementations are retained.

Expected test count:

12.

Coverage includes:

- Migrations.
- Successful, partial and failed records.
- Multiple searches.
- Persistence across reopened connections.
- VIN constraints.
- Numeric constraints.
- SearchStatus constraints.
- Primary key constraints.
- Pre-cancelled persistence.

### 13.13 HTTP Resilience Integration Tests

ExternalApiResilienceTests.cs

Actual Infrastructure registration, typed clients and resilience policies remain active.

Only primary HTTP transport is replaced.

```mermaid
flowchart TD
    TEST["xUnit"]
    HOST["ResilienceTestHost"]
    DI["Production AddInfrastructure"]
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

Initial test scenarios:

1. Sales success.
2. Service success.
3. HTTP 503 recovery.
4. Service transient failure recovery.
5. Retry exhaustion.
6. HTTP 400.
7. HTTP 401.
8. HTTP 404.
9. HTTP 429.
10. Network exception recovery.
11. Retry disabled.
12. Attempt timeout recovery.
13. Both attempts time out.
14. Total timeout during retry delay.
15. Pre-cancellation.
16. Active request cancellation.
17. Invalid JSON.
18. VIN mismatch.
19. Empty response.
20. Endpoint and source mapping.

Additional regression scenarios:

21. Service timeout exhaustion.
22. Service timeout recovery.

Corrected expected count:

22.

### 13.14 Coverage Collection

Coverlet collects coverage.

ReportGenerator merges unit and integration Cobertura files.

Configuration:

coverlet.runsettings

Reports include HTML, text, Markdown, Cobertura and badges.

Test assemblies and code marked with GeneratedCodeAttribute are excluded according to configuration.

### 13.15 Internal Coverage Targets

| Metric | Target |
|---|---:|
| Overall line coverage | 85% |
| Branch coverage | 80% |
| Application line coverage | 90% |
| Aggregation service line coverage | 95% |

These are internal engineering goals, not official assessment requirements.

### 13.16 Uploaded Coverage Baseline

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

Assembly line coverage:

| Assembly | Coverage |
|---|---:|
| API | 95.5% |
| Application | 98.6% |
| Domain | 100% |
| Infrastructure | 95.9% |

MockApis was not represented.

The uploaded report contained duplicated coverage attachments.

A fresh combined report using one file per test project is required for final verification.

### 13.17 Test Result Reconciliation

| Suite | Uploaded Passing Count | Corrected Target |
|---|---:|---:|
| VIN validation | 43 | 43 |
| Aggregation | 0 | 20 |
| Concurrency | 10 | 10 |
| REST integration | 18 | 18 |
| SQLite | 12 | 12 |
| HTTP resilience | 20 | 22 |
| Total | 103 | 125 |

Earlier development milestones reported 123 tests.

The uploaded snapshot contained 103 passing tests.

The discrepancy was traced to missing aggregation test implementations.

Final corrected execution results remain pending confirmation.

### 13.18 Coverage Limitations

Coverage does not independently establish correctness.

An assembly absent from the report is not considered fully covered.

Potential gaps include:

- Additional external metadata validation branches.
- Configuration validation branches.
- Actual metric measurements.
- Custom tracing attributes.
- Mock endpoint simulation modes.

### 13.19 Running-Process Smoke Testing

Smoke testing uses actual local HTTP communication.

MockApis and Main API execute in separate processes.

The main API uses the actual application database.

Temporary environment variables control simulation modes.

### 13.20 Smoke Test Matrix

| No. | Scenario | Expected HTTP | Expected Documents |
|---:|---|---:|---:|
| 1 | Normal search | 200 | 6 |
| 2 | Lowercase VIN | 200 | 6 |
| 3 | Unknown VIN | 200 | 0 |
| 4 | Invalid VIN length | 400 | N/A |
| 5 | Prohibited character | 400 | N/A |
| 6 | Health | 200 | N/A |
| 7 | OpenAPI | 200 | N/A |
| 8 | Unknown route | 404 | N/A |
| 9 | Sales failure | 200 | 3 |
| 10 | Service failure | 200 | 3 |
| 11 | Both sources fail | 503 | 0 |
| 12 | Sales timeout | 200 | 3 |
| 13 | Service timeout | 200 | 3 |
| 14 | Both sources time out | 503 | 0 |
| 15 | Sales empty | 200 | 3 |
| 16 | Service empty | 200 | 3 |
| 17 | Both sources empty | 200 | 0 |
| 18 | Mock process unavailable | 503 | 0 |
| 19 | Recovery after restart | 200 | 6 |
| 20 | Restore configuration | N/A | N/A |

Actual execution results remain pending confirmation.

### 13.21 Service Timeout Regression

The Service timeout smoke test is especially important.

Expected behaviour:

- Sales succeeds.
- Service exceeds its timeout.
- Service failure is handled independently.
- Sales documents remain available.
- API returns HTTP 200.
- SearchStatus is PartialSuccess.

An unexpected HTTP 500 would require further investigation.

### 13.22 Testing Limitations

Current tests do not independently establish:

- Production DNS and TLS behaviour.
- Real external service availability.
- Production-scale database concurrency.
- Production throughput and latency percentiles.
- Full response-body timeout coverage.
- Strict end-to-end deadlines.
- Backup and recovery.
- Complete production security.

---

## 14. Mock External Systems

### 14.1 Mock Application

Project:

Keyloop.DocumentViewer.MockApis

Base URL:

http://localhost:5101

### 14.2 Sales Endpoint

GET /api/sales/documents/{vin}

Normal delay:

800 milliseconds.

### 14.3 Service Endpoint

GET /api/service/documents/{vin}

Normal delay:

1200 milliseconds.

### 14.4 External Response Model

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
| success | Return matching documents |
| empty | Return empty collection |
| failure | HTTP 503 |
| timeout | Delay 10 seconds |
| unsupported | HTTP 400 |

### 14.7 Failure Matrix

| Sales | Service | Status | HTTP | Documents |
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

### 14.8 Mock Limitations

Both logical systems share one process.

Stopping MockApis makes both systems unavailable.

Independent source failures are simulated through configured modes.

---

## 15. Configuration

### 15.1 Configuration Strategy

External settings are strongly typed and validated.

### 15.2 Default Configuration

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

### 15.3 Configuration Validation

- Absolute HTTP or HTTPS URLs.
- Positive attempt timeouts.
- Total timeout not less than attempt timeout.
- Supported retry counts.
- Positive retry delay.
- Supported simulation modes.

### 15.4 Test Configuration

| Setting | Local Default | Typical Test |
|---|---:|---:|
| Attempt timeout | 3s | 1s |
| Total timeout | 8s | 8s |
| Retries | 1 | 1 |
| Initial delay | 200ms | 100ms |

Individual tests override settings where required.

### 15.5 Smoke Test Overrides

PowerShell environment variables:

```powershell
$env:ExternalApis__Sales__Mode = "failure"
$env:ExternalApis__Service__Mode = "success"
```

Restart the main API after changing simulation settings.

### 15.6 Restore Configuration

```powershell
Remove-Item Env:ExternalApis__Sales__Mode -ErrorAction SilentlyContinue

Remove-Item Env:ExternalApis__Service__Mode -ErrorAction SilentlyContinue
```

Both committed source modes must be success.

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
|   |   |   |-- DocumentAggregationServiceTests.cs
|   |   |   |-- DocumentAggregationConcurrencyTests.cs
|   |   |-- Validators/
|   |       |-- VinValidatorTests.cs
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

Generated build, database and coverage artifacts are excluded from this simplified structure.

---

## 17. Local Deployment

### 17.1 Prerequisites

- .NET 10 SDK.
- Git.
- Visual Studio Code or equivalent IDE.
- EF Core CLI.
- NuGet access.

Optional tools:

- dotnet-counters.
- dotnet-trace.
- ReportGenerator.

### 17.2 Restore

```powershell
dotnet restore
```

### 17.3 Release Build

```powershell
dotnet build --configuration Release
```

### 17.4 Database Initialization

```powershell
dotnet ef database update --project src/Keyloop.DocumentViewer.Infrastructure --startup-project src/Keyloop.DocumentViewer.Api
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
        MONITOR["Diagnostic Tools"]
    end

    CLIENT --> API
    API --> MOCK
    API --> DB
    MONITOR -.-> API
```

### 17.8 Normal Search

```powershell
curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004352/documents
```

Expected:

HTTP 200, six documents.

### 17.9 Unknown VIN

```powershell
curl.exe -i http://localhost:5100/api/vehicles/1HGCM82633A004353/documents
```

Expected:

HTTP 200, zero documents.

### 17.10 Invalid VIN

```powershell
curl.exe -i http://localhost:5100/api/vehicles/ABC123/documents
```

Expected:

HTTP 400.

### 17.11 Health and OpenAPI

```powershell
curl.exe -i http://localhost:5100/health

curl.exe -i http://localhost:5100/openapi/v1.json
```

### 17.12 Execute Automated Tests

```powershell
dotnet test --configuration Release
```

Corrected expected test count:

125.

### 17.13 Install ReportGenerator

```powershell
dotnet tool install --global dotnet-reportgenerator-globaltool
```

### 17.14 Collect Fresh Coverage

```powershell
$coverageRun = Join-Path (Get-Location).Path ("TestResults/FinalCoverage-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
```

```powershell
dotnet test tests/Keyloop.DocumentViewer.UnitTests --collect:"XPlat Code Coverage" --settings coverlet.runsettings --results-directory "$coverageRun/UnitTests" --logger "trx;LogFileName=UnitTests.trx"
```

```powershell
dotnet test tests/Keyloop.DocumentViewer.IntegrationTests --collect:"XPlat Code Coverage" --settings coverlet.runsettings --results-directory "$coverageRun/IntegrationTests" --logger "trx;LogFileName=IntegrationTests.trx"
```

Both test executions must succeed before generating the report.

### 17.15 Generate Combined Coverage

```powershell
$unitCoverage = Get-ChildItem "$coverageRun/UnitTests" -Recurse -Filter coverage.cobertura.xml | Select-Object -First 1

$integrationCoverage = Get-ChildItem "$coverageRun/IntegrationTests" -Recurse -Filter coverage.cobertura.xml | Select-Object -First 1

if (-not $unitCoverage -or -not $integrationCoverage) {
    throw "Coverage report is missing."
}

$reports = "$($unitCoverage.FullName);$($integrationCoverage.FullName)"

$reportDirectory = Join-Path $coverageRun "CoverageReport"

reportgenerator "-reports:$reports" "-targetdir:$reportDirectory" "-reporttypes:Html;TextSummary;MarkdownSummary;Cobertura;Badges" "-assemblyfilters:+Keyloop.DocumentViewer.*;-Keyloop.DocumentViewer.UnitTests;-Keyloop.DocumentViewer.IntegrationTests" "-title:Keyloop Unified Document Viewer - Final Coverage"
```

### 17.16 View Coverage

```powershell
Start-Process (Join-Path $reportDirectory "index.html")

Get-Content (Join-Path $reportDirectory "Summary.txt")
```

### 17.17 Generated Artifacts

Exclude:

- bin.
- obj.
- TestResults.
- CoverageReport.
- TRX files.
- Generated coverage files.
- SQLite database files.
- Local source review archives.
- Local environment secrets.

### 17.18 Dependency Security Review

```powershell
dotnet list package --vulnerable --include-transitive
```

Review reported findings before updating dependencies.

### 17.19 Source Archive

```powershell
git archive --format=zip --output=Keyloop-SourceReview.zip HEAD
```

Inspect tracked contents before sharing.

---

## 18. Architecture Decision Records

| ID | Decision | Rationale | Trade-off |
|---|---|---|---|
| ADR-001 | Backend implementation | Demonstrate integration and reliability | No full frontend |
| ADR-002 | Clean Architecture | Maintainability and testability | Additional projects |
| ADR-003 | SQLite | Local persistent storage | Limited distributed workloads |
| ADR-004 | Live retrieval | Avoid stale document duplication | External availability dependency |
| ADR-005 | Concurrent retrieval | Reduce external waiting | Cancellation coordination |
| ADR-006 | PartialSuccess with HTTP 200 | Preserve available documents | Clients inspect status |
| ADR-007 | Supporting history | Preserve retrieval during DB failure | History may be missing |
| ADR-008 | Typed HTTP clients | Encapsulate integration | Some code duplication |
| ADR-009 | Bounded resilience | Recover transient failures | Retry overhead |
| ADR-010 | Built-in observability | Simplified local execution | No centralized export |
| ADR-011 | Controlled concurrency tests | Deterministic ordering verification | Asynchronous cleanup |
| ADR-012 | Source-specific identity | Preserve cross-source duplicates | Composite logical identity |
| ADR-013 | Controlled HTTP transport | Verify real resilience handlers | No actual network verification |
| ADR-014 | File-backed SQLite tests | Real relational verification | Test setup overhead |
| ADR-015 | WebApplicationFactory | Actual API pipeline testing | Controlled dependencies |
| ADR-016 | Coverage reporting | Identify verification gaps | Coverage is not correctness |
| ADR-017 | Timeout exception translation | Consistent Application failure contract | Infrastructure mapping |
| ADR-018 | Ordinal sorting | Culture-independent identifiers | Technical rather than linguistic ordering |
| ADR-019 | Response.OnStarting correlation | Preserve handled error correlation | Requires regression verification |
| ADR-020 | Environment overrides | Reproducible smoke testing | API restart required |

---

## 19. Risks and Mitigation

| Risk | Mitigation |
|---|---|
| Sales unavailable | Partial success |
| Service unavailable | Partial success |
| Both sources unavailable | HTTP 503 |
| Slow dependency | Bounded HTTP timeout |
| Transient failure | Limited retry |
| Retry amplification | Backoff and jitter |
| Invalid VIN | Input validation |
| Incorrect external vehicle | VIN response validation |
| Malformed JSON | Independent source failure |
| Duplicate IDs | Source-specific identity |
| Database unavailable | Persistence tolerance |
| Invalid database data | Constraints |
| DI registration defects | Startup validation and tests |
| Concurrent DbContext access | Coordinated persistence |
| Client disconnect | Cancellation propagation |
| Sensitive logging | Restrict custom logging and review framework output |
| Missing intended tests | Test discovery reconciliation |
| Timeout inconsistency | Equivalent client exception translation |
| Error correlation loss | Response.OnStarting |
| Misleading coverage | Explicit assembly scope |
| Configuration drift | Temporary environment overrides |
| AI-generated defects | Review and verification |

---

## 20. Future Enhancements

### 20.1 Frontend

Introduce VIN search, document display, source indicators, filtering and partial failure notifications.

### 20.2 Security

Introduce OAuth 2.0, OpenID Connect, authorization and dealership access controls.

### 20.3 Cloud Deployment

Evaluate Azure App Service, Azure Container Apps, AWS ECS and containerized deployment.

### 20.4 Production Database

Evaluate PostgreSQL, SQL Server and managed relational databases.

### 20.5 Advanced Resilience

Evaluate circuit breakers, rate limiting, concurrency limits and full request deadlines.

### 20.6 Observability

Introduce OpenTelemetry exporters, centralized dashboards and alerting.

### 20.7 CI/CD

Automate builds, tests, coverage, dependency scanning and deployment.

### 20.8 Data Management

Evaluate retention, encryption, backup, recovery and mandatory audit requirements.

### 20.9 Performance Testing

Measure throughput, concurrency, latency percentiles, dependency failures, retry overhead and database contention.

---

## 21. Assessment Requirement Traceability

| Requirement | Implementation | Evidence |
|---|---|---|
| Unified VIN search | REST endpoint | Runtime and REST integration |
| Parallel requests | Task.WhenAll | Concurrency tests |
| Sales API | Mock endpoint | Runtime and HTTP tests |
| Service API | Mock endpoint | Runtime and HTTP tests |
| Consolidated documents | Aggregation service | REST and aggregation tests |
| Source identification | DocumentDto.Source | Automated assertions |
| Persistent database | SQLite | Actual SQLite tests |
| Client stub | HTTP requests and OpenAPI | Documented harness |
| Architecture diagram | SystemDesign.md | Documented |
| Component roles | Architecture sections | Documented |
| Data flow | Sequence diagrams | Documented |
| Technology justification | Technology selection | Documented |
| Observability | Logs, metrics and tracing | Instrumentation |
| GenAI design collaboration | Dedicated AI section | Documented |
| Core tests | xUnit and Moq | Test suite |
| Coverage reporting | Coverlet and ReportGenerator | Uploaded baseline |
| Source review | Repository inspection | Corrective findings |
| Security review | Configuration and repository checks | Final confirmation pending |
| Running-process testing | Smoke test matrix | Execution pending |
| Build/run/test instructions | System design and README | Final README pending |
| AI Collaboration Narrative | README | Pending |
| Video submission | Technical presentation | Pending |

---

## 22. Final Quality Gates

- [ ] Fresh Release build succeeds.
- [ ] All seven projects are registered.
- [ ] Corrected unit test count equals 73.
- [ ] Corrected integration test count equals 52.
- [ ] All 125 tests pass.
- [ ] Updated coverage report is reviewed.
- [ ] Security scan results are reviewed.
- [ ] Normal search returns six documents.
- [ ] Lowercase VIN is normalized.
- [ ] Invalid VIN returns HTTP 400.
- [ ] Unknown VIN returns successful empty results.
- [ ] Sales failure preserves Service documents.
- [ ] Service failure preserves Sales documents.
- [ ] Both source failures return HTTP 503.
- [ ] Sales timeout produces partial success.
- [ ] Service timeout produces partial success.
- [ ] Both source timeouts return HTTP 503.
- [ ] Empty source responses remain successful.
- [ ] Mock process unavailability is handled.
- [ ] Recovery after restart succeeds.
- [ ] X-Trace-Id is returned on expected responses.
- [ ] Actual application database records are reviewed.
- [ ] Simulation modes are restored to success.
- [ ] Generated artifacts are excluded.
- [ ] No credentials are committed.
- [ ] Documentation matches final evidence.
- [ ] README.md is completed.
- [ ] AI Collaboration Narrative is included.
- [ ] Final repository status is reviewed.
- [ ] Assessment video is completed.

---

## 23. Development Status

### 23.1 Implemented Foundation

- Lightweight Clean Architecture.
- Domain entities.
- Application contracts.
- VIN validation.
- Document aggregation.
- Mock external systems.
- Typed HTTP clients.
- SQLite persistence.
- EF Core migrations.
- REST API.
- Dependency injection.
- HTTP resilience.
- Structured logging.
- Metrics and tracing instrumentation.
- Unit and integration test infrastructure.

### 23.2 Corrective Improvements

The final engineering review proposed:

- Restoration of missing aggregation tests.
- Correct concurrency test organization.
- Consistent Service timeout translation.
- Two additional HTTP resilience regression tests.
- Explicit Application project reference.
- Ordinal document identifier sorting.
- Correct MockApis HTTP examples.
- Improved error response correlation.

### 23.3 Verification Baseline

Uploaded test artifacts:

103 passing tests.

Uploaded coverage baseline:

- Line coverage: 96.9%.
- Branch coverage: 64.5%.
- Method coverage: 98.7%.

### 23.4 Corrected Verification Target

- Unit tests: 73.
- Integration tests: 52.
- Total: 125.

Actual final execution and regenerated coverage remain pending confirmation.

### 23.5 Current Stage

End-to-end smoke testing.

### 23.6 Remaining Activities

- Confirm final automated results.
- Confirm updated coverage.
- Confirm security review results.
- Execute smoke test matrix.
- Verify actual application database.
- Restore default configuration.
- Complete submission readiness review.
- Complete README.
- Record assessment video.
- Prepare technical walkthrough.

---

## 24. Conclusion

The Keyloop Unified Document Viewer provides a backend service for consolidated vehicle document retrieval from two mocked dealership systems.

Lightweight Clean Architecture separates HTTP presentation, Application logic, Domain models and Infrastructure.

Concurrent asynchronous retrieval reduces unnecessary sequential waiting.

Independent failure handling preserves successful results during partial external failures.

SQLite provides persistent search history without duplicating externally owned document metadata.

Bounded retries, timeout policies, cancellation propagation, structured logging, metrics and tracing instrumentation support reliability and maintainability.

The final source review identified missing aggregation tests and inconsistent Service timeout exception handling.

Corrective implementations and regression tests were prepared.

The uploaded verification baseline contained 103 passing tests.

The corrected test suite is expected to contain 125 tests.

Final execution, coverage review, security verification, smoke testing and database inspection are required before submission.

Generative AI contributed throughout development while developer ownership and evidence-based verification remain central to solution quality.
