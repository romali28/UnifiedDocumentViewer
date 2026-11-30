# Keyloop Unified Document Viewer

**Technical Assessment - Scenario D**

**Domain:** Operate

**Implementation:** Backend Service

**Framework:** ASP.NET Core Web API (.NET 10)

---

## 1. Project Overview

The Unified Document Viewer provides a single interface
for retrieving vehicle-related documents from two
independent dealership systems:

- Sales System
- Service System

The application accepts a Vehicle Identification Number
(VIN), retrieves documents from both systems concurrently,
and returns a consolidated response with clear source
identification.

The solution focuses on maintainability, performance,
reliability, testability and observability.

The backend is implemented as a REST API. A lightweight
HTTP test harness will be provided instead of a full
production frontend.

This document describes the target architecture and
implementation decisions. Features that are not yet
implemented or verified are identified in the
implementation status section.

---

## 2. Problem Statement

Dealership employees may need to access multiple
independent systems to retrieve documents associated
with a vehicle.

The Sales System maintains documents such as:

- Purchase invoices.
- Sales agreements.
- Vehicle delivery receipts.

The Service System maintains documents such as:

- Service history.
- Repair invoices.
- Maintenance reports.

Searching these systems independently introduces
unnecessary manual effort and makes document
retrieval inefficient.

The proposed solution provides a unified search
experience through a single REST API.

Users provide a VIN, and the application coordinates
document retrieval from both dealership systems.

The consolidated response identifies the originating
system for each document.

---

## 3. Functional Requirements

### 3.1 Core Requirements

| ID | Requirement |
|---|---|
| FR-01 | Accept a VIN from the client |
| FR-02 | Normalize and validate the VIN |
| FR-03 | Retrieve documents from the Sales System |
| FR-04 | Retrieve documents from the Service System |
| FR-05 | Execute external requests concurrently |
| FR-06 | Consolidate documents into a single response |
| FR-07 | Identify the originating system for each document |
| FR-08 | Handle individual external system failures |
| FR-09 | Persist completed search history |
| FR-10 | Expose a documented REST API |

Unified VIN search, concurrent external API requests
and consolidated document results are the core
Scenario D requirements.

Additional validation, persistence and reliability
features support the backend implementation.

### 3.2 Non-Functional Requirements

| ID | Requirement |
|---|---|
| NFR-01 | Maintainability through separation of concerns |
| NFR-02 | Efficient asynchronous HTTP communication |
| NFR-03 | Graceful handling of external system failures |
| NFR-04 | Structured application logging |
| NFR-05 | Automated business logic testing |
| NFR-06 | Configurable external service integrations |
| NFR-07 | Support for request cancellation |
| NFR-08 | Persistent search history |
| NFR-09 | Clear setup and execution documentation |
| NFR-10 | Protection of sensitive information |

### 3.3 Acceptance Criteria

The final implementation should demonstrate:

- A valid VIN can be submitted through the REST API.
- Both dealership APIs are called concurrently.
- Documents from both systems are consolidated.
- Each document identifies its originating system.
- Invalid VIN values are rejected.
- Successful empty responses are handled correctly.
- Partial results are returned when one source fails.
- HTTP 503 is returned when both sources fail.
- Completed search history is persisted.
- Core business logic is covered by automated tests.

---

## 4. Project Scope

### 4.1 In Scope

- ASP.NET Core Web API using .NET 10.
- Controller-based REST endpoints.
- Lightweight Clean Architecture.
- Domain entities and strongly typed enumerations.
- Application interfaces and DTOs.
- VIN normalization and format validation.
- Concurrent asynchronous HTTP requests.
- Mock Sales and Service dealership APIs.
- Document aggregation and source identification.
- Document sorting.
- Partial failure handling.
- SQLite database persistence.
- Entity Framework Core integration.
- Structured logging.
- Configurable timeout and retry policies.
- Request cancellation.
- Basic health monitoring.
- Unit and integration testing.
- OpenAPI documentation.
- HTTP request examples.
- AI collaboration documentation.

### 4.2 Out of Scope

- Full production frontend application.
- Authentication and authorization implementation.
- Actual dealership system integration.
- Document upload and editing.
- Document binary storage and retrieval.
- VIN checksum and manufacturer verification.
- Production cloud deployment.
- Distributed caching.
- Message brokers.
- Independent deployment of each mock system.
- Production monitoring infrastructure.

These exclusions keep the implementation focused
on the assessment requirements.

---

## 5. Assumptions

The following assumptions address requirements
that are not explicitly defined in the assessment:

- VINs contain exactly 17 permitted characters.
- VINs exclude the letters I, O and Q.
- VIN normalization removes surrounding whitespace
  and converts input to uppercase.
- VIN validation is limited to format validation.
- Both dealership systems expose REST APIs.
- External APIs return document metadata.
- External systems remain the source of truth.
- Document identifiers are unique within each source.
- Identical document identifiers may exist across sources.
- Documents are not deduplicated across sources solely
  based on their identifiers.
- Documents are sorted by creation timestamp,
  with the newest documents appearing first.
- Source and document identifier provide secondary
  sorting criteria.
- Partial results are returned when one source fails.
- HTTP 503 is returned when both sources fail.
- A successful empty response is not a system failure.
- Search history is persisted instead of duplicating
  external document metadata.
- Persistence failures are logged without invalidating
  otherwise successful document retrieval.
- Client cancellation stops unnecessary processing.
- Only synthetic vehicle and document data are used.
- Both mock APIs are hosted in one local application
  to simplify development and assessment execution.

---

## 6. API Contract

### 6.1 Unified Document Search Endpoint

HTTP Method: GET

Endpoint:

`/api/vehicles/{vin}/documents`

Example:

```http
GET /api/vehicles/1HGCM82633A004352/documents
```

### 6.2 Request

| Parameter | Type | Required | Description |
|---|---|---|---|
| vin | string | Yes | Vehicle Identification Number |

The VIN is normalized and validated before
external system communication begins.

### 6.3 Application Request Model

DocumentSearchRequest:

| Property | Type |
|---|---|
| Vin | string |

### 6.4 Application Response Model

DocumentSearchResponse:

| Property | Type | Description |
|---|---|---|
| Vin | string | Normalized VIN |
| Status | SearchStatus | Overall search outcome |
| TotalDocuments | int | Calculated document count |
| IsPartialResult | bool | Indicates partial success |
| FailedSources | IReadOnlyList | Failed external systems |
| Documents | IReadOnlyList | Consolidated documents |

The TotalDocuments property is calculated directly
from the Documents collection.

The IsPartialResult property is calculated from
the overall SearchStatus.

This avoids maintaining duplicate derived values.

### 6.5 Document Response Model

DocumentDto:

| Property | Type |
|---|---|
| Id | string |
| Name | string |
| Source | DocumentSource |
| CreatedAt | DateTimeOffset |

VIN is included once at the response level instead
of being repeated for every document.

### 6.6 Successful Response Example

HTTP 200 OK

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
      "createdAt": "2025-06-20T00:00:00Z"
    },
    {
      "id": "SAL-001",
      "name": "Purchase Invoice",
      "source": "Sales",
      "createdAt": "2025-01-12T00:00:00Z"
    }
  ]
}
```

The response above is illustrative.

The mock dataset contains six documents for the
sample VIN when both sources succeed.

### 6.7 Partial Success Response Example

HTTP 200 OK

```json
{
  "vin": "1HGCM82633A004352",
  "status": "PartialSuccess",
  "totalDocuments": 1,
  "isPartialResult": true,
  "failedSources": [
    "Service"
  ],
  "documents": [
    {
      "id": "SAL-001",
      "name": "Purchase Invoice",
      "source": "Sales",
      "createdAt": "2025-01-12T00:00:00Z"
    }
  ]
}
```

Returning partial results allows users to access
available documents even when one source is unavailable.

The failed source is explicitly identified so the
consumer does not mistake a partial result for a
complete document list.

### 6.8 Total External Failure Response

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

### 6.9 Successful Empty Response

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

An empty document collection does not indicate
an external system failure.

### 6.10 HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 | Successful or partial document retrieval |
| 400 | Invalid VIN format |
| 503 | Both external systems unavailable |
| 500 | Unexpected internal application failure |

Unexpected application errors should not expose
stack traces or sensitive infrastructure details
to API consumers.

ASP.NET Core Problem Details may be used for
validation and unexpected error responses.

### 6.11 Serialization

JSON is used for external communication.

SearchStatus and DocumentSource enumerations will
be serialized as readable string values.

The controller and JSON serialization configuration
will be verified during API integration.

---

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

Modern C# features used in the application include:

- Required properties.
- Init-only properties.
- Nullable reference types.
- Pattern matching.
- Switch expressions.
- LINQ.
- Delegates.
- Lambda expressions.
- Collection expressions.
- Exception filters.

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

Entity Framework Core is selected for entity mapping,
schema migrations and asynchronous database operations.

PostgreSQL or SQL Server could be considered for
production workloads with higher concurrency.

### 7.5 External API Communication

IHttpClientFactory will manage HTTP client creation
and underlying handler lifetimes.

Task.WhenAll coordinates concurrent asynchronous
requests to the Sales and Service systems.

HTTP-based mock APIs simulate external dealership
integrations realistically.

### 7.6 Observability

ILogger provides structured application logging.

System.Diagnostics provides infrastructure for
execution duration measurement, metrics and tracing.

External monitoring platforms can be integrated
when required.

### 7.7 Testing

xUnit is selected for automated unit and integration
testing.

Moq will be used where appropriate to isolate
dependencies and validate application behaviour
independently of external systems.

### 7.8 API Documentation

OpenAPI documents the REST API contract and supports
independent API testing.

HTTP request examples will provide a lightweight
client-side test harness.

### 7.9 Version Control

Git and GitHub provide source control, development
history and a repository for assessment submission.

Conventional commit messages are used to communicate
the purpose of individual changes.

### 7.10 AI-Assisted Development

ChatGPT is used as an AI development collaborator
for requirement analysis, architectural planning,
implementation guidance and technical documentation.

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
| HTTP mock APIs | Hardcoded service responses | Realistic integration behaviour |
| Local deployment | Cloud deployment | Simplified assessment execution |

Technology choices prioritize correctness,
maintainability, testability and ease of execution
without introducing unnecessary complexity.

---

## 8. Architecture

### 8.1 Architectural Approach

The application follows a lightweight Clean Architecture
approach to separate business logic from infrastructure
and presentation concerns.

External integrations and persistence implementations
can evolve independently without requiring substantial
changes to the core business logic.

### 8.2 High-Level Architecture Diagram

```mermaid
flowchart TD

    Client["Client / HTTP Test Harness"]

    subgraph MainAPI["Unified Document Viewer"]

        API["ASP.NET Core Web API"]

        Controller["VehicleDocumentsController"]

        App["DocumentAggregationService"]

        Validator["VinValidator"]

        SalesClient["SalesApiClient"]

        ServiceClient["ServiceApiClient"]

        Repo["SearchHistoryRepository"]

        Context["AppDbContext"]

    end

    subgraph MockApis["MockApis Application - Port 5101"]

        Sales["Mock Sales API"]

        Service["Mock Service API"]

        Store["MockDocumentStore"]

        Sales --> Store
        Service --> Store

    end

    DB[("SQLite Database")]

    Client --> API

    API --> Controller

    Controller --> App

    App --> Validator

    App --> SalesClient

    App --> ServiceClient

    App --> Repo

    SalesClient --> Sales

    ServiceClient --> Service

    Repo --> Context

    Context --> DB
```

This diagram represents the target runtime architecture.

The infrastructure clients, persistence components
and main controller are implemented in subsequent stages.

### 8.3 Project Structure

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
│   │
│   ├── Keyloop.DocumentViewer.Application/
│   │   ├── DTOs/
│   │   │   ├── DocumentSearchRequest.cs
│   │   │   ├── DocumentDto.cs
│   │   │   ├── SourceResult.cs
│   │   │   └── DocumentSearchResponse.cs
│   │   │
│   │   ├── Interfaces/
│   │   │   ├── ISalesApiClient.cs
│   │   │   ├── IServiceApiClient.cs
│   │   │   ├── ISearchHistoryRepository.cs
│   │   │   └── IDocumentAggregationService.cs
│   │   │
│   │   ├── Services/
│   │   │   └── DocumentAggregationService.cs
│   │   │
│   │   └── Validators/
│   │       └── VinValidator.cs
│   │
│   ├── Keyloop.DocumentViewer.Domain/
│   │   ├── Entities/
│   │   │   ├── VehicleDocument.cs
│   │   │   └── SearchHistory.cs
│   │   │
│   │   └── Enums/
│   │       ├── DocumentSource.cs
│   │       └── SearchStatus.cs
│   │
│   ├── Keyloop.DocumentViewer.Infrastructure/
│   │
│   └── Keyloop.DocumentViewer.MockApis/
│       ├── Controllers/
│       │   ├── SalesController.cs
│       │   └── ServiceController.cs
│       │
│       ├── Models/
│       │   └── ExternalDocument.cs
│       │
│       ├── Data/
│       │   └── MockDocumentStore.cs
│       │
│       └── Program.cs
│
├── tests/                         (Planned)
│   ├── Keyloop.DocumentViewer.UnitTests/
│   └── Keyloop.DocumentViewer.IntegrationTests/
│
├── .gitignore
├── Keyloop.DocumentViewer.slnx
└── README.md
```

The structure reflects the development plan through
the mock API stage. Generated framework files are
omitted for readability.

### 8.4 Component Responsibilities

#### API Layer

- Exposes REST endpoints.
- Accepts incoming VIN requests.
- Constructs application request models.
- Delegates business operations to Application.
- Maps application outcomes to HTTP responses.
- Configures dependency injection.
- Configures JSON serialization.
- Exposes API documentation.
- Handles unexpected application exceptions.

#### Application Layer

- Contains document aggregation logic.
- Defines external API interfaces.
- Defines persistence interfaces.
- Normalizes and validates VIN values.
- Coordinates concurrent asynchronous requests.
- Handles complete and partial search results.
- Maps domain entities into response DTOs.
- Sorts consolidated documents.
- Coordinates search history persistence.
- Measures operation duration.

#### Domain Layer

- Contains core business entities.
- Represents vehicle document metadata.
- Represents search history.
- Defines strongly typed source and search status enums.
- Remains independent of external frameworks
  and infrastructure implementations.

#### Infrastructure Layer

- Implements external API client interfaces.
- Uses IHttpClientFactory for HTTP communication.
- Deserializes external API responses.
- Maps external document contracts into domain entities.
- Implements SQLite persistence using EF Core.
- Supports configurable external service URLs,
  timeout policies and retry behaviour.

#### Mock External APIs

- Simulate Sales and Service dealership systems.
- Return synthetic document metadata.
- Maintain independent external data contracts.
- Support success, empty, failure and timeout scenarios.
- Simulate different response durations.
- Support request cancellation.

### 8.5 Project Dependency Diagram

```mermaid
flowchart TD

    API["API"]

    APP["Application"]

    INFRA["Infrastructure"]

    DOMAIN["Domain"]

    MOCK["MockApis"]

    API --> APP

    API --> INFRA

    APP --> DOMAIN

    INFRA --> APP

    INFRA --> DOMAIN
```

The MockApis project is independent of the main
application's internal project references.

It communicates with the main application
through HTTP.

### 8.6 Dependency Management

Project dependencies follow these rules:

- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- API depends on Application and Infrastructure.
- Domain has no project dependencies.
- MockApis has no dependencies on the internal projects.

Dependency injection registers concrete implementations
at the API composition root.

The Application layer depends on interfaces rather
than concrete infrastructure implementations.

This supports the Dependency Inversion Principle
and simplifies automated testing.

### 8.7 Application Interfaces

#### ISalesApiClient

Defines asynchronous document retrieval
from the Sales System.

#### IServiceApiClient

Defines asynchronous document retrieval
from the Service System.

#### ISearchHistoryRepository

Defines asynchronous search history persistence.

#### IDocumentAggregationService

Defines the document aggregation operation
used by the API controller.

Separate external client interfaces allow
independent configuration and source-specific
testing.

### 8.8 Request Flow

```mermaid
sequenceDiagram

    participant C as Client
    participant A as API Controller
    participant D as Aggregation Service
    participant V as VIN Validator
    participant S as Sales API
    participant R as Service API
    participant DB as SQLite

    C->>A: Search by VIN

    A->>D: DocumentSearchRequest

    D->>V: Normalize and validate VIN

    V-->>D: Validation result

    alt Invalid VIN

        D-->>A: Validation failure

        A-->>C: HTTP 400

    else Valid VIN

        par Sales request

            D->>S: Retrieve Sales documents

            S-->>D: Sales response

        and Service request

            D->>R: Retrieve Service documents

            R-->>D: Service response

        end

        D->>D: Determine source outcomes

        D->>D: Merge and sort documents

        D->>D: Map entities to DTOs

        D->>DB: Persist search history

        DB-->>D: Persistence outcome

        D-->>A: Consolidated response

        alt Both external sources failed

            A-->>C: HTTP 503

        else Complete or partial success

            A-->>C: HTTP 200

        end

    end
```

### 8.9 Concurrent API Execution

Both external API requests are initiated before
awaiting their completion.

Conceptual implementation:

```csharp
var salesTask = FetchSalesDocumentsAsync();

var serviceTask = FetchServiceDocumentsAsync();

await Task.WhenAll(salesTask, serviceTask);
```

The actual aggregation service uses a reusable
FetchDocumentsAsync method that receives a
delegate representing the relevant API operation.

Each source operation produces an independent
SourceResult.

This allows the application to distinguish
successful responses, partial failures and
total external failures.

Task.Run is not required because HTTP
communication is asynchronous I/O.

### 8.10 Document Aggregation

The aggregation service performs the following:

1. Normalize the VIN.
2. Validate the VIN.
3. Initiate both external API requests.
4. Await both operations using Task.WhenAll.
5. Identify failed sources.
6. Determine the overall SearchStatus.
7. Extract documents from successful sources.
8. Map domain entities into response DTOs.
9. Assign the source using the associated source outcome.
10. Sort documents by creation timestamp.
11. Apply source and document ID as secondary sorting.
12. Calculate the document count.
13. Create a search history record.
14. Attempt to persist search history.
15. Return the consolidated response.

### 8.11 Source Outcome Model

SourceResult represents the independent result
of an external API operation.

| Property | Type |
|---|---|
| Source | DocumentSource |
| IsSuccess | bool |
| Documents | IReadOnlyList of VehicleDocument |
| ErrorMessage | string or null |

A successful response may contain zero documents.

A failed response is distinguished using IsSuccess.

Internal error messages are not exposed directly
through the public response.

### 8.12 Architecture Trade-offs

Clean Architecture introduces additional projects
and interfaces compared with a single-project solution.

However, separation improves testability and makes
external integrations easier to replace.

The solution intentionally avoids unnecessary
distributed infrastructure, message brokers and
microservices.

Both mock external systems run in one application,
which simplifies local execution but does not
provide independent process-level isolation.

---

## 9. Database and Entity Design

### 9.1 Persistence Strategy

SQLite is selected as the persistent database
for the application.

External dealership systems remain the source
of truth for vehicle documents.

Document metadata is retrieved during each search
and returned to the client without permanently
duplicating external documents.

The application persists search history to support:

- Auditing.
- Troubleshooting.
- Integration reliability analysis.
- Performance analysis.

Entity Framework Core will provide database access,
entity mapping and schema migrations.

### 9.2 Domain Entities

#### VehicleDocument

Represents document metadata retrieved from
an external dealership system.

| Property | Data Type | Description |
|---|---|---|
| Id | string | External document identifier |
| Vin | string | Vehicle identification number |
| Name | string | Document name |
| Source | DocumentSource | Originating system |
| CreatedAt | DateTimeOffset | Creation timestamp |

VehicleDocument is not persisted in the local database.

Document identifiers are unique within their
respective source systems.

#### DocumentSource

Enumeration representing document origin:

- Sales = 1
- Service = 2

#### SearchHistory

Represents a completed valid document search attempt.

| Property | Data Type | Description |
|---|---|---|
| Id | Guid | Unique search identifier |
| Vin | string | Normalized VIN |
| SearchedAt | DateTimeOffset | Search initiation timestamp |
| TotalDocuments | int | Retrieved document count |
| Status | SearchStatus | Overall search outcome |
| SalesSucceeded | bool | Sales API outcome |
| ServiceSucceeded | bool | Service API outcome |
| DurationMs | long | Search duration before persistence |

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

| Column | Proposed Type | Constraint |
|---|---|---|
| Id | TEXT | Primary key |
| Vin | TEXT | Required, 17 characters |
| SearchedAt | TEXT | Required UTC timestamp |
| TotalDocuments | INTEGER | Non-negative |
| Status | INTEGER | Required |
| SalesSucceeded | INTEGER | Required boolean |
| ServiceSucceeded | INTEGER | Required boolean |
| DurationMs | INTEGER | Non-negative |

The SQLite storage types are proposed and will
be verified against the generated EF Core migration.

An index will be created on Vin to support
efficient search history queries.

VIN length and non-negative value constraints
will be enforced through application validation
and database constraints where configured.

SQLite does not automatically enforce string
length through maximum-length metadata alone.

There are no foreign key relationships because
vehicle documents are maintained by external systems.

### 9.5 Repository Design

The Application layer defines ISearchHistoryRepository.

The Infrastructure layer will implement this interface
using Entity Framework Core and AppDbContext.

This keeps core application logic independent
of the database implementation.

### 9.6 Data Consistency

- VIN values are normalized before processing.
- Search timestamps are recorded in UTC.
- Completed successful searches are recorded.
- Completed partial searches are recorded.
- Completed total external failures are recorded.
- Invalid VIN requests are rejected before persistence.
- Cancelled requests are not intentionally recorded
  as completed searches.
- External documents are not permanently duplicated.
- One persistence operation is attempted for each
  completed valid search.

### 9.7 Database Failure Handling

Search history persistence failures are logged.

Search history is supporting audit information
rather than the primary document retrieval operation.

A persistence failure will not invalidate otherwise
successful document retrieval.

If mandatory audit persistence becomes a business
or compliance requirement, this behaviour must
be reconsidered.

### 9.8 Duration Measurement

The application uses Stopwatch to measure
elapsed execution time.

SearchHistory.DurationMs records the elapsed
duration before the database write.

The final application completion log includes
the time taken by the persistence operation.

This distinction allows stored retrieval performance
to be compared independently of database write time.

### 9.9 Scalability Considerations

SQLite is appropriate for the assessment and
lightweight local execution.

For production environments with higher concurrency
and multiple application instances, a server-based
database such as PostgreSQL or Azure SQL Database
could be considered.

The repository abstraction allows persistence
implementations to evolve with limited changes
to the Application layer.

Production deployment would also require appropriate
access controls, retention policies and protection
of stored vehicle identifiers.

---

## 10. Observability

### 10.1 Observability Strategy

The target application uses logging, metrics and
distributed tracing to provide visibility into
request processing, external system behaviour
and application reliability.

Observability is introduced incrementally.

### 10.2 Structured Logging

ASP.NET Core ILogger is used for structured logging.

The application records or will record:

- Search initiation.
- Search completion.
- External API request initiation.
- External API operation outcomes.
- Individual external API duration.
- Overall search duration.
- Partial and failed search outcomes.
- Database persistence failures.
- Unexpected application exceptions.

Appropriate logging levels distinguish normal
operations, warnings and errors.

Example:

```csharp
_logger.LogInformation(
    "External operation completed for {Source} " +
    "in {DurationMs}ms",
    source,
    durationMs);
```

Sensitive document content and full vehicle
identifiers should not be intentionally included
in application logs.

Framework and HTTP client logging must also be
reviewed because request URLs contain VIN values.

Production logging configuration should redact or
exclude sensitive identifiers where necessary.

### 10.3 Logging Levels

| Level | Purpose |
|---|---|
| Debug | Development diagnostics |
| Information | Normal operation lifecycle |
| Warning | Recoverable integration failures |
| Error | Persistence or application failures |
| Critical | Severe application failures |

### 10.4 Distributed Tracing

The planned tracing strategy uses .NET Activity
infrastructure and W3C trace context propagation.

A shared trace identifier allows related operations
to be correlated across application components.

Individual operations may have separate span
identifiers.

Trace identifiers will be included in structured
logs where appropriate.

OpenTelemetry exporters may be introduced for
future integration with monitoring platforms
such as Azure Application Insights.

Dedicated tracing instrumentation and export
verification remain pending.

### 10.5 Metrics

The planned metrics include:

| Metric | Purpose |
|---|---|
| Search request count | Application usage |
| Successful search count | Successful operations |
| Partial search count | Integration reliability |
| Failed search count | Availability monitoring |
| External API duration | Source performance |
| Overall search duration | User-facing performance |
| Persistence failure count | Database reliability |

Metrics will use bounded labels such as source
and search outcome.

VIN values will not be used as metric labels.

Dedicated metric instrumentation remains pending.

### 10.6 Health Monitoring

A lightweight application health endpoint is planned
to support basic availability monitoring.

Production deployments may introduce separate
liveness and readiness health checks.

Application availability should be distinguished
from the availability of external dealership systems.

Health endpoint implementation remains pending.

---

## 11. Scalability and Reliability

### 11.1 Asynchronous Processing

External requests are initiated concurrently
and coordinated using Task.WhenAll.

Asynchronous I/O avoids unnecessarily blocking
request-processing threads while waiting for
external HTTP responses.

Task.Run is not required for asynchronous
HTTP operations.

### 11.2 Mock External System Design

The mock systems are hosted in a separate
ASP.NET Core application.

Project:

Keyloop.DocumentViewer.MockApis

Local base URL:

`http://localhost:5101`

Sales and Service are represented by separate
controller endpoints.

The mock application does not reference the
main application's Domain or Application projects.

This preserves independent external API contracts.

### 11.3 Mock External Document Contract

ExternalDocument:

| Property | Type |
|---|---|
| Id | string |
| Vin | string |
| Name | string |
| CreatedAt | DateTimeOffset |

External document responses do not contain
the internal DocumentSource enumeration.

The Infrastructure layer will assign the source
when mapping external responses into domain entities.

The aggregation service also associates documents
with their corresponding source result.

### 11.4 Sales System API

Endpoint:

```http
GET /api/sales/documents/{vin}
```

Example:

```http
GET /api/sales/documents/1HGCM82633A004352
```

Synthetic documents:

| ID | Document | Creation Date |
|---|---|---|
| SAL-001 | Purchase Invoice | 2025-01-12 |
| SAL-002 | Sales Agreement | 2025-01-13 |
| SAL-003 | Delivery Receipt | 2025-01-15 |

The normal simulated response delay is
800 milliseconds.

### 11.5 Service System API

Endpoint:

```http
GET /api/service/documents/{vin}
```

Example:

```http
GET /api/service/documents/1HGCM82633A004352
```

Synthetic documents:

| ID | Document | Creation Date |
|---|---|---|
| SER-001 | Service History | 2025-06-20 |
| SER-002 | Repair Invoice | 2025-08-10 |
| SER-003 | Maintenance Report | 2025-11-15 |

The normal simulated response delay is
1200 milliseconds.

### 11.6 Failure Simulation

Both mock APIs support a mode query parameter.

| Mode | Behaviour |
|---|---|
| success | Return matching documents |
| empty | Return an empty JSON collection |
| failure | Return HTTP 503 |
| timeout | Delay response by 10 seconds |

Unsupported simulation modes return HTTP 400.

Example Sales failure:

```http
GET /api/sales/documents/1HGCM82633A004352?mode=failure
```

Example Service timeout:

```http
GET /api/service/documents/1HGCM82633A004352?mode=timeout
```

Unknown VIN values return an empty document
collection during successful retrieval.

Task.Delay is used to simulate network latency
without blocking request-processing threads.

CancellationToken is passed to simulated
delay operations.

Timeout mode introduces a delayed response.
The actual timeout must be enforced by the
calling HTTP client.

### 11.7 Expected Performance

Normal simulated external response durations:

- Sales API: 800 milliseconds.
- Service API: 1200 milliseconds.

Sequential waiting time:

800 ms + 1200 ms = 2000 ms

Concurrent waiting time:

max(800 ms, 1200 ms) = 1200 ms

Theoretical external waiting-time reduction:

(2000 - 1200) / 2000 = 40%

```mermaid
gantt

    title Illustrative External API Execution

    dateFormat X

    axisFormat %L

    section Sequential

    Sales API   :seq1, 0, 800

    Service API :seq2, 800, 2000

    section Concurrent

    Sales API   :par1, 0, 800

    Service API :par2, 0, 1200
```

The values above are theoretical estimates based
on simulated delays.

They exclude HTTP communication, application
processing, retry and database overhead.

Actual performance results will be documented
after integration testing.

### 11.8 Timeout Strategy

The initial proposed timeout is three seconds
per external API attempt.

The overall search operation has a target
execution budget of eight seconds.

Timeout configuration will be externalized
where appropriate.

These values are initial design assumptions and
may be adjusted following performance testing.

Timeout policy implementation and verification
remain pending.

### 11.9 Retry Strategy

A maximum of one retry is proposed for eligible
transient external API failures.

Examples include:

- Temporary network failures.
- Transient server errors.
- Eligible timeout failures.

Retries should use a short delay with jitter
and respect the overall operation budget.

Client cancellation and permanent client errors
must not be retried.

Retries are appropriate because external document
retrieval uses read-only HTTP GET operations.

Retry implementation remains pending.

### 11.10 Partial Failure Handling

Each external operation produces an independent
source outcome.

| Sales Outcome | Service Outcome | SearchStatus |
|---|---|---|
| Success | Success | Success |
| Success | Failed | PartialSuccess |
| Failed | Success | PartialSuccess |
| Failed | Failed | Failed |

If one source fails, documents from the available
source are preserved.

The response explicitly identifies failed sources.

If both sources fail, the main API will return
HTTP 503 Service Unavailable.

Successful empty responses are treated as
successful external operations.

### 11.11 Exception Handling

The aggregation service handles expected
external integration failures independently.

Expected failures include:

- HttpRequestException.
- TimeoutException.
- JsonException.
- External operation cancellation caused by timeout.

Client-request cancellation is propagated.

Unexpected programming errors are allowed to
propagate to the application's exception handling
mechanism rather than being silently converted
into partial responses.

The main API exception handling configuration
remains pending.

### 11.12 Cancellation

CancellationToken is propagated from the incoming
HTTP request through:

- Application services.
- External HTTP operations.
- Database operations.
- Mock response delays.

Client cancellation stops unnecessary processing
and is not treated as an ordinary external
system failure.

The complete end-to-end cancellation behaviour
will be verified after infrastructure integration.

### 11.13 Database Reliability

Search history persistence failures are logged
and will be monitored separately.

A persistence failure does not invalidate otherwise
successful document retrieval.

This is a deliberate availability decision.

Mandatory audit requirements would require
a different persistence failure strategy.

### 11.14 Scalability

The application is designed around stateless
request processing and asynchronous integrations.

IHttpClientFactory will manage HTTP client creation
and underlying connection lifetimes.

Dependency injection will manage application
component lifetimes.

SQLite provides lightweight local persistence.

A server-based database such as PostgreSQL or
Azure SQL Database would be evaluated before
deploying multiple application instances.

### 11.15 Security Considerations

- Validate and normalize incoming VIN values.
- Use synthetic data during development.
- Avoid logging sensitive document content.
- Review framework logging for VIN exposure.
- Externalize environment-specific configuration.
- Do not commit credentials or secrets to Git.
- Avoid exposing internal exception details.
- Use HTTPS in production.
- Introduce appropriate authentication and
  authorization before production deployment.
- Restrict access to search history.

The current assessment implementation is designed
for local execution with synthetic data.

### 11.16 Architecture Limitations

The two mock external APIs run within the same
ASP.NET Core process.

This simplifies setup but does not provide:

- Independent deployment.
- Independent scaling.
- Independent process-level failure isolation.

The mock systems are intended to simulate logical
external API boundaries for assessment purposes.

### 11.17 Future Enhancements

Potential production enhancements include:

- Independent external service hosting.
- Circuit breaker policies.
- Rate limiting.
- Distributed caching where appropriate.
- OpenTelemetry exporters.
- Centralized monitoring and alerting.
- Authentication and role-based authorization.
- Database retention policies.
- Containerized deployment.
- Automated CI/CD pipelines.

These enhancements are not required for the
initial assessment implementation.

---

## 12. AI Collaboration in System Design

### 12.1 Objective

Generative AI was used as a collaborator during
the system design phase to explore architectural
options, understand requirements and identify
engineering considerations.

### 12.2 Requirement Analysis

ChatGPT assisted in analysing the four assessment
scenarios and comparing their technical requirements.

Scenario D was selected because it provides an
opportunity to demonstrate:

- Backend development.
- External API integration.
- Asynchronous programming.
- Concurrent execution.
- Reliability engineering.
- Automated testing.

### 12.3 Architecture Exploration

AI assisted in proposing a layered architecture
with separate projects for:

- API.
- Application.
- Domain.
- Infrastructure.
- Mock external APIs.

The proposed architecture was considered alongside
simpler single-project alternatives.

### 12.4 AI-Assisted Design Decisions

AI-assisted design discussions covered:

- REST API contract design.
- Concurrent external API execution.
- Domain entity modelling.
- Data transfer objects.
- VIN validation.
- Persistent database requirements.
- Partial failure handling.
- Timeout and retry strategies.
- Logging, metrics and tracing.
- HTTP-based mock systems.
- Testing and maintainability.

The selected approach aims to balance engineering
quality with the scope of the assessment.

### 12.5 Assumptions and Ambiguities

The assessment does not prescribe detailed behaviour
for external system failures or local persistence.

The proposed solution documents assumptions for:

- Returning partial results when one source fails.
- Returning HTTP 503 when both sources fail.
- Persisting search history instead of duplicating
  external document metadata.
- Validating VINs before external communication.
- Returning successful empty responses.
- Using synthetic data.
- Hosting both mock systems in one local application.

### 12.6 Verification Strategy

AI-generated recommendations will be validated
through:

- Requirement traceability.
- Code review.
- Compilation and dependency verification.
- Unit testing.
- Integration testing.
- External failure simulation.
- Concurrent execution verification.
- Cancellation verification.
- Database persistence verification.
- API response contract verification.

### 12.7 Planned Test Coverage

| Test Scenario | Expected Result |
|---|---|
| Valid VIN | Accepted |
| Lowercase VIN | Normalized |
| Invalid VIN length | Rejected |
| Invalid VIN character | Rejected |
| Empty VIN | Rejected |
| Null VIN | Rejected |
| Both sources succeed | Complete response |
| Sales source fails | Service documents preserved |
| Service source fails | Sales documents preserved |
| Both sources fail | Failed response |
| Both sources return empty | Successful empty response |
| Duplicate IDs across sources | Both source records preserved |
| Document sorting | Newest documents first |
| Concurrent source execution | Both operations started independently |
| Client cancellation | Cancellation propagated |
| Database persistence succeeds | Search history saved |
| Database persistence fails | Retrieved documents preserved |
| External timeout | Source failure handled |
| HTTP response serialization | Expected JSON contract |
| Unexpected programming error | Propagated to exception handling |

The tests above describe planned coverage.

Passing results will only be recorded after
actual execution.

### 12.8 Ownership and Accountability

AI is used to support engineering work rather
than replace technical judgement.

Generated code and recommendations will be
reviewed, refined and validated before acceptance.

The final implementation must be understandable,
maintainable and explainable without relying
on AI during the technical assessment discussion.

### 12.9 Collaboration Evidence

A separate AI-Collaboration.md journal records:

- Development objectives.
- AI assistance.
- Technical decisions.
- Alternatives considered.
- Implementation risks.
- Corrections and improvements.
- Verification outcomes.

The README will contain a summary of the
completed AI collaboration process.

### 12.10 Implementation Status

Development stage: Step 4.6.

| Component | Status |
|---|---|
| Development environment | Verified |
| Initial solution structure | Verified |
| Domain models | Implementation provided |
| Application interfaces | Implementation provided |
| Request and response DTOs | Implementation provided |
| VIN validator | Implementation provided |
| Document aggregation service | Implementation provided |
| Structured aggregation logging | Implementation provided |
| Mock Sales API | Implementation provided |
| Mock Service API | Implementation provided |
| Infrastructure HTTP clients | Pending |
| External API configuration | Pending |
| SQLite integration | Pending |
| EF Core migrations | Pending |
| Main REST controller | Pending |
| Dependency injection configuration | Pending |
| Timeout enforcement | Pending |
| Retry policies | Pending |
| Dedicated metrics | Pending |
| Tracing verification | Pending |
| Health endpoint | Pending |
| Unit tests | Pending |
| Integration tests | Pending |
| Final README | Pending |
| Video presentation | Pending |

Local compilation and runtime results for the
provided implementations must be confirmed
before marking them as verified.

### 12.11 Final Quality Criteria

The assessment will be considered ready for
submission when:

- The complete solution builds successfully.
- The application starts without errors.
- Both mocked systems respond correctly.
- The unified API retrieves documents concurrently.
- Partial and total failure behaviour is verified.
- Search history is persisted correctly.
- Automated tests pass.
- Documentation matches actual implementation.
- AI collaboration evidence is accurate.
- Build, run and test instructions are reproducible.

---

## Conclusion

The Unified Document Viewer is designed to
simplify vehicle document retrieval across
independent dealership systems.

The proposed architecture demonstrates:

- Separation of concerns.
- Clean Architecture principles.
- Asynchronous external API integration.
- Concurrent document retrieval.
- Strongly typed domain models.
- Controlled API response contracts.
- Graceful degradation.
- Persistent search history.
- Structured observability.
- Testable application services.
- Responsible AI-assisted development.

The solution prioritizes the assessment requirements
while maintaining a foundation that can evolve
towards a production-ready application.

Implementation and verification continue
incrementally, with documentation updated to
reflect the actual behaviour of the final solution.