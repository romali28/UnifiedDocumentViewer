# AI Collaboration Journal

## Keyloop Technical Assessment

| Property | Details |
|---|---|
| Project | Keyloop Unified Document Viewer |
| Scenario | Scenario D |
| Business Domain | Operate |
| Implementation | Backend Service |
| Framework | ASP.NET Core Web API |
| Runtime | .NET 10 |
| Language | C# |
| Primary AI Tool | ChatGPT |
| Development Environment | Visual Studio Code |
| Version Control | Git and GitHub |
| Current Stage | Final Database Verification |
| Uploaded Test Baseline | 103 passing tests |
| Corrected Test Suite Target | 125 tests |

---

## 1. Introduction

Generative AI was used as an engineering collaborator
throughout the development of the Keyloop Unified
Document Viewer.

AI contributed to requirement analysis, architecture,
implementation, debugging, automated testing, source
inspection, security review and technical documentation.

AI-generated recommendations were treated as proposals
requiring engineering review and verification.

The developer retains responsibility for technical
decisions, implementation correctness, verification
and final submission quality.

---

## 2. Project Objective

Build a maintainable backend service that retrieves
and consolidates vehicle-related documents from two
mocked dealership systems.

The implementation demonstrates:

- REST API development.
- Lightweight Clean Architecture.
- Dependency injection.
- Concurrent asynchronous programming.
- External HTTP integration.
- SQLite persistence.
- Partial failure handling.
- HTTP resilience.
- Cooperative cancellation.
- Structured logging.
- Metrics and tracing.
- Unit and integration testing.
- Coverage reporting.
- Running-process verification.
- Responsible AI-assisted engineering.

---

## 3. AI Collaboration Strategy

### 3.1 Incremental Development

Development was divided into manageable stages:

1. Requirement analysis.
2. Architecture.
3. Domain modelling.
4. Application contracts.
5. Business logic.
6. Mock external systems.
7. Infrastructure.
8. Database persistence.
9. REST integration.
10. HTTP resilience.
11. Observability.
12. Automated testing.
13. Code coverage.
14. Source code review.
15. Security review.
16. End-to-end smoke testing.
17. Database verification.
18. Submission preparation.

Incremental development reduced the complexity of
reviewing large AI-generated implementations.

### 3.2 Prompting Strategy

Prompts provided technical context, business
requirements, constraints and expected outcomes.

Typical instructions included:

- Target .NET 10.
- Use ASP.NET Core and C#.
- Follow lightweight Clean Architecture.
- Preserve existing functionality.
- Use asynchronous external integration.
- Propagate CancellationToken.
- Explain engineering decisions.
- Identify edge cases.
- Provide meaningful automated tests.
- Inspect actual source code.
- Avoid unnecessary infrastructure.
- Distinguish expected results from observed evidence.

### 3.3 Verification Strategy

AI-generated proposals were evaluated through:

- Requirement traceability.
- Architecture review.
- Compilation.
- Runtime execution.
- Debugging.
- Automated testing.
- Test discovery inspection.
- Coverage analysis.
- Source inspection.
- Security review.
- Running-process testing.
- Database inspection.

Expected AI-generated outputs were not considered
actual execution evidence.

### 3.4 Developer Ownership

The developer remains responsible for:

- Understanding requirements.
- Selecting the assessment scenario.
- Reviewing generated implementations.
- Applying justified changes.
- Executing the application.
- Investigating errors.
- Reviewing test results.
- Recording actual evidence.
- Maintaining documentation.
- Explaining technical decisions independently.

---

## 4. AI Tools

### 4.1 ChatGPT

ChatGPT assisted with:

- Requirement analysis.
- Architecture exploration.
- Technology comparison.
- Code generation.
- Debugging.
- Refactoring.
- Test design.
- Automated test implementation.
- Source code review.
- Security review.
- Coverage interpretation.
- Database verification.
- Technical documentation.

### 4.2 GitHub Copilot

GitHub Copilot was identified as an optional
development assistant.

No specific implementation contribution is attributed
to GitHub Copilot without recorded evidence.

---

## 5. Development Collaboration Sessions

## Session 01 - Requirement Analysis and Project Setup

### Objective

Understand the assessment requirements and establish
the initial development environment.

### AI Assistance

ChatGPT assisted with scenario comparison, backend
selection, solution creation, project organization
and Git configuration.

### Decisions

- Select Scenario D.
- Implement the backend service.
- Use ASP.NET Core Web API.
- Target .NET 10.
- Use controller-based REST endpoints.
- Follow lightweight Clean Architecture.

### Verification

SDK availability, Git availability and initial
project creation were confirmed during development.

### Outcome

The project foundation was established.

---

## Session 02 - System Design and Architecture

### Objective

Define component responsibilities, architecture,
data flow and reliability strategy.

### AI Assistance

ChatGPT assisted with requirements, architecture
diagrams, sequence diagrams, API contracts,
database design and observability planning.

### Decisions

- Separate API, Application, Domain and Infrastructure.
- Host mock systems separately from the main API.
- Retrieve external documents concurrently.
- Persist search history in SQLite.
- Retrieve documents on demand.
- Preserve successful results during partial failures.

### Alternatives

| Selected | Alternative |
|---|---|
| Clean Architecture | Single project |
| REST | GraphQL |
| SQLite | Server-based database |
| Concurrent retrieval | Sequential retrieval |
| Live retrieval | Local document duplication |
| Local deployment | Cloud deployment |

### Outcome

The system architecture was established.

---

## Session 03 - Domain and Application Contracts

### Objective

Define business entities and dependency contracts.

### Components

Domain:

- VehicleDocument.
- SearchHistory.
- DocumentSource.
- SearchStatus.

Application:

- ISalesApiClient.
- IServiceApiClient.
- ISearchHistoryRepository.
- IDocumentAggregationService.
- DocumentSearchRequest.
- DocumentSearchResponse.
- DocumentDto.
- SourceResult.

### Decisions

- Keep Domain independent.
- Define dependency contracts in Application.
- Use strongly typed outcomes.
- Propagate cancellation tokens.
- Separate Domain entities from public DTOs.

### Outcome

Core business contracts were implemented.

---

## Session 04 - VIN Validation and Document Aggregation

### Objective

Implement validation, normalization, concurrent
retrieval and document aggregation.

### AI Assistance

ChatGPT assisted with regular expressions,
Task.WhenAll, independent failure handling,
LINQ aggregation and search history construction.

### Decisions

- Require exactly 17 permitted VIN characters.
- Exclude I, O and Q.
- Normalize VIN to uppercase.
- Trim surrounding whitespace.
- Start both requests before awaiting.
- Preserve successful source results.
- Identify failed sources.
- Sort by date, source and document ID.

### Business Outcomes

| Failed Sources | Status |
|---:|---|
| 0 | Success |
| 1 | PartialSuccess |
| 2 | Failed |

### Engineering Review

Empty successful responses are not failures.

Caller cancellation must propagate.

Unexpected application errors must not be silently
converted into normal external source failures.

### Outcome

Core document aggregation was implemented.

---

## Session 05 - Mock External Systems

### Objective

Implement Sales and Service dealership simulations.

### Decisions

- Use an independent MockApis project.
- Host two logical systems in one process.
- Use synthetic document metadata.
- Support configurable failure simulation.

### Modes

| Mode | Behaviour |
|---|---|
| success | Matching documents |
| empty | Empty collection |
| failure | HTTP 503 |
| timeout | Ten-second delay |
| unsupported | HTTP 400 |

### Limitations

The two logical systems share one process.

Independent process-level isolation is not simulated.

### Outcome

Mock external systems were implemented.

---

## Session 06 - Infrastructure HTTP Clients

### Objective

Implement external communication and response mapping.

### Components

- SalesApiClient.
- ServiceApiClient.
- ExternalApiSettings.
- ExternalApiOptions.
- ExternalDocumentResponse.
- DependencyInjection.

### Decisions

- Use typed HTTP clients.
- Use IHttpClientFactory.
- Externalize endpoint settings.
- Validate HTTP response status.
- Reject malformed JSON.
- Reject invalid document identifiers and names.
- Validate external VIN metadata.
- Propagate CancellationToken.

### Outcome

External HTTP integration was implemented.

---

## Session 07 - SQLite and Entity Framework Core

### Objective

Implement persistent search history.

### Components

- AppDbContext.
- SearchHistoryConfiguration.
- SearchHistoryRepository.
- InitialCreate migration.
- Database model snapshot.

### Decisions

- Persist search history instead of documents.
- Use GUID identifiers.
- Store normalized VIN values.
- Store UTC timestamps.
- Record search status and source outcomes.
- Index VIN.
- Apply integrity constraints.
- Use scoped DbContext instances.

### Engineering Review

Search history is supporting operational data.

A history persistence failure does not invalidate
otherwise successful document retrieval.

### Outcome

SQLite persistence was implemented.

---

## Session 08 - REST Integration and Debugging

### Objective

Expose the unified document search endpoint.

### Endpoint

GET /api/vehicles/{vin}/documents

### HTTP Mapping

| Outcome | HTTP |
|---|---:|
| Success | 200 |
| PartialSuccess | 200 |
| Empty success | 200 |
| Invalid VIN | 400 |
| Total source failure | 503 |
| Unexpected error | 500 |

### Observed Issue

Initial controller activation failed because
IDocumentAggregationService could not be resolved.

### Correction

Application service registration was reviewed.

ValidateScopes and ValidateOnBuild were introduced.

### Verification

A subsequent runtime execution returned six
documents with a successful search outcome.

### Outcome

The REST API became operational.

---

## Session 09 - HTTP Resilience

### Objective

Introduce bounded retries and timeout policies.

### Configuration

| Setting | Value |
|---|---|
| Attempt timeout | 3 seconds |
| Total pipeline timeout | 8 seconds |
| Maximum retries | 1 |
| Initial delay | 200 ms |
| Backoff | Exponential |
| Jitter | Enabled |
| Retry-After | Enabled |

### Retryable Outcomes

- HttpRequestException.
- Eligible attempt timeouts.
- HTTP 408.
- HTTP 429.
- HTTP 500.
- HTTP 502.
- HTTP 503.
- HTTP 504.

### Non-Retryable Outcomes

- Permanent client errors.
- Caller cancellation.
- Malformed JSON.
- Invalid external document metadata.

### Engineering Review

The total pipeline timeout does not guarantee
a strict end-to-end controller deadline.

### Outcome

HTTP resilience strategies were implemented.

---

## Session 10 - Observability

### Objective

Provide diagnostic visibility.

### Components

- DocumentViewerMetrics.
- DocumentViewerTracing.
- Structured JSON logging.
- X-Trace-Id.
- Basic health endpoint.

### Metrics

- documentviewer.search.requests.
- documentviewer.search.results.
- documentviewer.documents.retrieved.
- documentviewer.external.failures.
- documentviewer.persistence.failures.
- documentviewer.search.duration.
- documentviewer.external.duration.

### Custom Activities

- DocumentSearch.
- FetchExternalDocuments.
- PersistSearchHistory.

### Observed Runtime Example

| Measurement | Value |
|---|---:|
| Sales duration | 1133 ms |
| Service duration | 1295 ms |
| Overall duration | 2732 ms |
| Documents | 6 |

These values describe one execution, not formal
performance benchmark results.

### Development Issues

Mock application port conflicts and diagnostic
process attachment problems were investigated.

### Limitations

- No centralized telemetry export.
- Custom activities require an interested listener.
- Basic health does not verify dependency readiness.
- Framework logging requires further privacy review.

### Outcome

Observability instrumentation was implemented.

---

## Session 11 - VIN Validation Testing

### Objective

Verify VIN validation and normalization.

### Tools

- xUnit.
- Moq.
- Coverlet.

### File

VinValidatorTests.cs

### Test Cases

| Category | Cases |
|---|---:|
| Valid formats | 7 |
| Invalid lengths | 4 |
| Prohibited characters | 6 |
| Invalid characters | 10 |
| Null and whitespace | 6 |
| Normalization | 5 |
| Empty normalization | 4 |
| Malformed input preservation | 1 |
| Total | 43 |

### Verification

The uploaded coverage test artifacts contained
43 passing VIN validation tests.

### Outcome

VIN validation was verified.

---

## Session 12 - Document Aggregation Unit Testing

### Objective

Verify business logic independently of Infrastructure.

### File

DocumentAggregationServiceTests.cs

### Intended Scenarios

1. Both sources succeed.
2. Sales fails.
3. Service fails.
4. Both sources fail.
5. Both return empty collections.
6. One returns an empty collection.
7. Newest-first sorting.
8. Secondary sorting.
9. Duplicate IDs across sources.
10. Correct source assignment.
11. Invalid VIN.
12. Null request.
13. VIN normalization.
14. Successful history.
15. Partial history.
16. Failed history.
17. Persistence failure tolerance.
18. External timeout.
19. Invalid JSON.
20. Unexpected exception propagation.

### Verification History

Twenty passing tests were reported during development.

A later uploaded source snapshot did not contain
these tests.

Restoration was proposed during Session 18.

### Outcome

The aggregation test design was established.

Final restored execution remains subject to confirmation.

---

## Session 13 - Concurrency and Cancellation Testing

### Objective

Verify independent operation initiation and cancellation.

### File

DocumentAggregationConcurrencyTests.cs

### Scenarios

1. Both operations start concurrently.
2. Sales completes first.
3. Service completes first.
4. Pre-cancelled request.
5. Cancellation during retrieval.
6. API token propagation.
7. Repository token propagation.
8. Independent external cancellation.
9. Cancellation during persistence.
10. Persistence ordering.

### Decisions

- Use TaskCompletionSource.
- Use RunContinuationsAsynchronously.
- Avoid fixed performance assumptions.
- Use bounded safety timeouts.
- Release controlled operations during cleanup.

### Verification

The uploaded artifacts contained ten passing
concurrency tests.

The class was found in the incorrect source file.

### Outcome

Concurrency and cancellation were verified for
the uploaded baseline.

---

## Session 14 - REST API Integration Testing

### Objective

Verify the actual ASP.NET Core request pipeline.

### Components

- CustomWebApplicationFactory.
- VehicleDocumentsControllerTests.

### Decisions

- Retain the actual controller.
- Retain Application business logic.
- Replace external clients and repository.
- Verify actual HTTP status codes.
- Verify serialized public response contracts.

### Scenarios

1. Successful search.
2. Source identification.
3. Document sorting.
4. VIN normalization.
5. Invalid length.
6. Prohibited character.
7. Unknown vehicle.
8. Sales failure.
9. Service failure.
10. Total failure.
11. Simulated timeout.
12. Persistence failure.
13. Unexpected exception.
14. Health.
15. OpenAPI.
16. Correlation.
17. Unknown route.
18. Repository interaction.

### Verification

The uploaded artifacts contained 18 passing
REST integration tests.

### Outcome

REST contracts were verified for the uploaded baseline.

---

## Session 15 - SQLite Integration Testing

### Objective

Verify real relational persistence.

### Components

- SqliteTestDatabase.
- SearchHistoryRepositoryTests.

### Decisions

- Use actual file-backed SQLite.
- Apply committed migrations.
- Use isolated temporary database files.
- Disable test connection pooling.
- Use independent read and write contexts.
- Verify database constraints.
- Remove temporary databases after testing.

### Scenarios

1. Database migrations.
2. Successful history.
3. Partial history.
4. Failed history.
5. Repeated searches.
6. Persistence across connections.
7. VIN length constraint.
8. Negative document count.
9. Negative duration.
10. Unsupported SearchStatus.
11. Duplicate primary key.
12. Pre-cancelled persistence.

### Verification

The uploaded artifacts contained 12 passing
SQLite integration tests.

### Outcome

Actual relational persistence and constraints
were verified for the uploaded baseline.

---

## Session 16 - HTTP Resilience Integration Testing

### Objective

Verify actual typed clients and resilience strategies.

### Components

- ControlledHttpMessageHandler.
- ResilienceTestHost.
- ExternalApiResilienceTests.

### Decisions

- Retain production Infrastructure registration.
- Retain actual typed clients.
- Retain IHttpClientFactory.
- Retain actual Polly handlers.
- Replace only primary HTTP transport.
- Count transport attempts.
- Use synthetic responses and cancellable delays.

### Initial Scenarios

1. Sales success.
2. Service success.
3. HTTP 503 recovery.
4. Service transient recovery.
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

### Verification

The uploaded artifacts contained 20 passing
HTTP resilience tests.

### Limitations

Controlled transport does not independently verify
actual DNS, TCP, TLS or external server availability.

### Outcome

Resilience policies were verified for the
uploaded baseline.

---

## Session 17 - Combined Code Coverage

### Objective

Measure production code execution and identify
meaningful verification gaps.

### Tools

- Coverlet.
- ReportGenerator.
- Cobertura.
- HTML coverage reports.

### Configuration

coverlet.runsettings

### Internal Targets

| Metric | Target |
|---|---:|
| Overall line coverage | 85% |
| Branch coverage | 80% |
| Application line coverage | 90% |
| Aggregation line coverage | 95% |

These are internal engineering targets rather
than official Keyloop requirements.

### Uploaded Coverage Baseline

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

### Assembly Coverage

| Assembly | Line Coverage |
|---|---:|
| API | 95.5% |
| Application | 98.6% |
| Domain | 100% |
| Infrastructure | 95.9% |

MockApis was absent from the report.

The report contained duplicated coverage attachments.

A fresh report using one coverage file per test
project was proposed.

### Outcome

The uploaded coverage baseline was established.

Final corrected coverage remains pending confirmation.

---

## Session 18 - Final Source Code Review

### Objective

Inspect repository source code, tests, configuration
and generated verification artifacts.

### Finding 01 - Missing Aggregation Tests

The uploaded repository contained:

- Unit tests: 53.
- Integration tests: 50.
- Total passing tests: 103.

Earlier development milestones reported 123 tests.

DocumentAggregationServiceTests.cs contained the
concurrency test class.

DocumentAggregationConcurrencyTests.cs was empty.

Twenty intended aggregation tests were absent.

### Corrective Actions

- Move concurrency tests into their correct file.
- Restore the missing aggregation tests.
- Verify test discovery.
- Execute the complete test suite again.

### Finding 02 - Service Timeout Handling

SalesApiClient translated Polly-specific timeout
exceptions into standard TimeoutException.

ServiceApiClient did not perform equivalent translation.

This could cause HTTP 500 instead of partial success.

### Corrective Actions

- Align ServiceApiClient exception translation.
- Preserve caller cancellation.
- Add Service timeout exhaustion regression test.
- Add Service timeout recovery regression test.

### Additional Improvements

- Add explicit API reference to Application.
- Apply ordinal document identifier sorting.
- Replace obsolete MockApis HTTP examples.
- Regenerate coverage using fresh results.

### Engineering Lessons

Passing tests does not prove that all intended
tests are present.

Similar implementations can diverge in important
exception handling behaviour.

Actual source inspection complements automated tests.

### Verification

| Metric | Uploaded Baseline | Corrected Target |
|---|---:|---:|
| Unit tests | 53 | 73 |
| Integration tests | 50 | 52 |
| Total tests | 103 | 125 |

Corrected execution remains subject to confirmation.

### Outcome

Concrete source and verification gaps were
identified and corrective implementations prepared.

---

## Session 19 - Security and Configuration Review

### Objective

Review configuration, error handling, sensitive
data and repository security.

### AI Assistance

ChatGPT assisted with:

- Configuration review.
- Correlation middleware improvement.
- Error response regression assertions.
- Credential scanning.
- Database artifact exclusion.
- Dependency vulnerability inspection.

### Decisions

- Retain strict VIN validation.
- Validate external document metadata.
- Preserve bounded resilience policies.
- Avoid exposing internal exceptions.
- Use Response.OnStarting for correlation.
- Restrict OpenAPI to Development.
- Use synthetic data.
- Exclude generated database and test artifacts.

### Correlation Improvement

The original middleware assigned X-Trace-Id before
downstream request processing.

Exception handling could clear response headers.

The proposed correction registers the header
through Response.OnStarting.

The existing unexpected-error integration test
is extended to assert the correlation header.

### Limitations

Production deployment requires authentication,
authorization, HTTPS, rate limiting, secret
management and further logging privacy review.

### Verification

Credential scan results, vulnerability scan results
and final regression execution require confirmation.

### Outcome

Security and configuration improvements were prepared.

---

## Session 20 - End-to-End Smoke Testing

### Objective

Verify combined running-process behaviour.

### Execution Strategy

Three terminals are used:

1. MockApis on localhost port 5101.
2. Main API on localhost port 5100.
3. HTTP client requests.

Temporary environment overrides control simulation
modes without changing committed configuration.

### Smoke Test Matrix

| Scenario | Expected HTTP | Expected Outcome |
|---|---:|---|
| Normal search | 200 | 6 documents |
| Lowercase VIN | 200 | Normalized VIN |
| Unknown VIN | 200 | 0 documents |
| Invalid length | 400 | ProblemDetails |
| Prohibited character | 400 | ProblemDetails |
| Health | 200 | Healthy |
| OpenAPI | 200 | API specification |
| Unknown route | 404 | Not found |
| Sales failure | 200 | PartialSuccess |
| Service failure | 200 | PartialSuccess |
| Both fail | 503 | Failed |
| Sales timeout | 200 | PartialSuccess |
| Service timeout | 200 | PartialSuccess |
| Both time out | 503 | Failed |
| Sales empty | 200 | 3 documents |
| Service empty | 200 | 3 documents |
| Both empty | 200 | 0 documents |
| Mock process stopped | 503 | Failed |
| Recovery after restart | 200 | 6 documents |
| Restore configuration | N/A | Both modes success |

### Important Regression

Service timeout must produce partial success when
Sales remains available.

An unexpected HTTP 500 requires further investigation.

### Verification

Twenty smoke test checks were defined.

Actual execution results have not been recorded
in this journal.

### Outcome

A reproducible running-process verification
procedure was established.

---

## Session 21 - Final Database Persistence Verification

### Objective

Verify the actual SQLite application database rather
than isolated integration test databases.

### AI Assistance

ChatGPT assisted with:

- Database schema inspection.
- Migration verification.
- Index inspection.
- Search history queries.
- Business consistency queries.
- Invalid request persistence verification.
- Valid request persistence verification.
- VIN normalization verification.
- Persistence across application restarts.
- SQLite integrity verification.
- Git artifact exclusion.

### Database

src/Keyloop.DocumentViewer.Api/documentviewer.db

### Expected Tables

- SearchHistories.
- __EFMigrationsHistory.

### Expected Index

IX_SearchHistories_Vin

### Search Status Values

| Value | Status |
|---:|---|
| 1 | Success |
| 2 | PartialSuccess |
| 3 | Failed |

### Source Outcome Rules

Success:

- SalesSucceeded = 1.
- ServiceSucceeded = 1.
- Document count is non-negative.

PartialSuccess:

- Exactly one source succeeded.
- Document count is non-negative.

Failed:

- SalesSucceeded = 0.
- ServiceSucceeded = 0.
- Document count equals zero.

### Database Inspection

The verification procedure includes:

- PRAGMA table_info.
- PRAGMA index_list.
- Migration history inspection.
- Latest search history inspection.
- Search outcome aggregation.
- Business consistency checks.
- PRAGMA integrity_check.

### Invalid Request Verification

Record the current search history count.

Execute invalid VIN requests.

Verify HTTP 400 responses.

Query the database again.

The expected count remains unchanged.

No other searches should execute during this check.

### Valid Request Verification

Record the current history count.

Execute a successful search using a lowercase VIN.

Verify the expected six-document response.

Confirm exactly one additional history record.

Verify the persisted VIN is normalized.

### Restart Verification

Record the existing history count.

Stop and restart the main API.

Verify existing records remain available.

Execute another successful search.

Confirm one additional history record.

### Database Integrity

PRAGMA integrity_check should return ok.

The business consistency query should return
zero invalid or inconsistent records.

### Repository Security

The generated SQLite database should remain
excluded from Git.

Committed EF Core migrations provide reproducible
database initialization.

### Verification Status

| Check | Status |
|---|---|
| Database exists | Pending recorded evidence |
| SearchHistories schema | Pending recorded evidence |
| Migration applied | Pending recorded evidence |
| VIN index | Pending recorded evidence |
| Successful records | Pending recorded evidence |
| Partial records | Pending recorded evidence |
| Failed records | Pending recorded evidence |
| Empty successful records | Pending recorded evidence |
| Business consistency | Pending recorded evidence |
| Invalid VIN creates no records | Pending recorded evidence |
| Valid VIN creates one record | Pending recorded evidence |
| Normalized VIN persisted | Pending recorded evidence |
| Restart persistence | Pending recorded evidence |
| SQLite integrity | Pending recorded evidence |
| Database excluded from Git | Pending recorded evidence |

### Engineering Lessons

Mock repository assertions do not establish
actual persistence.

Isolated SQLite tests establish database behaviour
but do not independently verify the running application
uses the intended database.

Direct database inspection complements automated
integration tests.

Database constraints and business consistency checks
address different verification responsibilities.

### Outcome

The final database verification procedure was
prepared.

Actual execution results must be recorded before
final submission.

---

## 6. Consolidated Engineering Decisions

| Area | Decision |
|---|---|
| Architecture | Lightweight Clean Architecture |
| Backend | ASP.NET Core |
| Runtime | .NET 10 |
| Database | SQLite |
| ORM | EF Core |
| HTTP integration | Typed clients |
| Concurrency | Task.WhenAll |
| Partial failure | Preserve available results |
| Total failure | HTTP 503 |
| History | Supporting persistence |
| Retry | Maximum one retry |
| Timeout | Attempt and pipeline budgets |
| Logging | Structured JSON |
| Metrics | System.Diagnostics.Metrics |
| Tracing | ActivitySource |
| Correlation | Response.OnStarting |
| Sorting | StringComparer.Ordinal |
| Unit testing | xUnit and Moq |
| REST integration | WebApplicationFactory |
| SQLite integration | Isolated file-backed database |
| HTTP integration | Controlled transport |
| Coverage | Coverlet and ReportGenerator |
| Smoke testing | Running local processes |
| Database verification | Read-only inspection |

---

## 7. Engineering Lessons

### 7.1 Test Discovery

The missing aggregation tests demonstrated the
importance of checking discovered test counts.

### 7.2 Consistent Dependency Contracts

External clients should expose consistent failure
semantics to Application.

### 7.3 Timeout Boundaries

HTTP resilience timeouts do not guarantee a strict
end-to-end application deadline.

### 7.4 Actual Infrastructure Verification

Mocked dependencies cannot independently prove
actual database persistence or retry execution.

### 7.5 Deterministic Concurrency

Controlled asynchronous operations provide stronger
ordering evidence than timing assumptions.

### 7.6 Sensitive Data

Application telemetry should avoid unnecessary
vehicle identifier exposure.

### 7.7 Documentation Accuracy

Reported progress must be reconciled with actual
source code and verification artifacts.

### 7.8 Database Verification

Actual application storage must be inspected
independently of temporary test databases.

---

## 8. Automated Test Summary

| Suite | Uploaded Passed | Corrected Target |
|---|---:|---:|
| VIN validation | 43 | 43 |
| Aggregation | 0 | 20 |
| Concurrency | 10 | 10 |
| REST integration | 18 | 18 |
| SQLite integration | 12 | 12 |
| HTTP resilience | 20 | 22 |
| Total | 103 | 125 |

Corrected target:

- Unit tests: 73.
- Integration tests: 52.
- Total: 125.

Final corrected results remain pending recorded
execution evidence.

---

## 9. Coverage Summary

| Metric | Uploaded Baseline | Corrected Run |
|---|---:|---|
| Line coverage | 96.9% | Pending |
| Branch coverage | 64.5% | Pending |
| Method coverage | 98.7% | Pending |
| Full method coverage | 92.5% | Pending |

MockApis was not represented in the baseline report.

Final coverage must be generated from fresh
unit and integration coverage files.

---

## 10. Responsible AI Usage

The assessment uses synthetic vehicle information.

Production credentials and confidential customer
information are not required.

AI-generated implementations are evaluated for:

- Incorrect assumptions.
- Security vulnerabilities.
- Exception handling defects.
- Incorrect concurrency.
- Unnecessary dependencies.
- Invalid contracts.
- Incomplete test assertions.
- Unsupported verification claims.

Developer ownership remains essential.

---

## 11. Remaining Submission Activities

- Record corrected automated test results.
- Record regenerated coverage measurements.
- Confirm security scan results.
- Record end-to-end smoke test results.
- Complete actual database verification.
- Restore normal simulation configuration.
- Review final repository contents.
- Complete README.md.
- Include the required AI Collaboration Narrative.
- Record the assessment video.
- Prepare for the technical walkthrough.

---

## 12. Conclusion

Generative AI contributed throughout requirement
analysis, architecture, implementation, debugging,
testing, source inspection and technical documentation.

Actual source review identified missing aggregation
tests and inconsistent Service timeout handling.

Corrective implementations and regression tests
were prepared.

The uploaded verification baseline contained
103 passing tests and 96.9 percent line coverage
across four measured assemblies.

The corrected suite is expected to contain 125 tests.

Running-process and actual database verification
procedures complement automated testing.

Final measured results remain subject to local
execution confirmation.

The collaboration demonstrates the importance of
developer ownership, technical understanding,
source inspection and evidence-based verification.
