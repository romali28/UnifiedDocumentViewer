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

To be completed.

## 9. Database Design

To be completed.

## 10. Observability

To be completed.

## 11. Scalability and Reliability

To be completed.

## 12. AI Collaboration in System Design

To be completed.
