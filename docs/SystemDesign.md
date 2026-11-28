# Keyloop Unified Document Viewer

## 1. Project Overview

Scenario D - Unified Document Viewer

The objective is to provide a single interface for retrieving
vehicle-related documents from two independent dealership
systems: the Sales System and the Service System.

## 2. Problem Statement

Dealership employees currently need to access multiple
systems to retrieve documents associated with a vehicle.

This creates unnecessary manual effort and makes document
retrieval inefficient.

The proposed solution provides a unified REST API that
retrieves and consolidates documents using a Vehicle
Identification Number (VIN).

## 3. Functional Requirements

- Accept and validate a VIN.
- Retrieve documents from the Sales System API.
- Retrieve documents from the Service System API.
- Execute external API requests in parallel.
- Consolidate documents into a single response.
- Identify the source of each document.
- Handle external system failures gracefully.
- Persist search history.
- Provide a documented REST API.

## 4. Scope

### In Scope

- ASP.NET Core Web API using .NET 10.
- Mock Sales and Service external APIs.
- Concurrent asynchronous API requests.
- Document aggregation.
- VIN validation.
- SQLite database persistence.
- Error handling and structured logging.
- Unit and integration testing.
- OpenAPI documentation.

### Out of Scope

- Production frontend application.
- User authentication and authorization.
- Actual dealership system integration.
- Document upload and editing.
- Cloud deployment.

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

## 7. Technology Overview

- C#
- .NET 10
- ASP.NET Core Web API
- Clean Architecture
- Entity Framework Core
- SQLite
- HttpClientFactory
- Task.WhenAll
- xUnit
- Moq
- OpenAPI
- Git and GitHub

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

To be completed.

## 11. Scalability and Reliability

To be completed.

## 12. AI Collaboration in System Design

To be completed.
