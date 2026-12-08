<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ingestionjobs — operations

Accessor: `client.Ingestionjobs` · Source: `src/AmazonBedrock/Api/Ingestionjobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetIngestionJob

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIngestionJob(GetIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`, `IngestionJobId`
- **Returns**: `GetIngestionJobResponse`
- **Error**: `ApiException<GetIngestionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIngestionJobRequest` | `src/AmazonBedrock/Requests/Ingestionjobs/GetIngestionJobRequest.cs` |
| `GetIngestionJobResponse` | `src/AmazonBedrock/Models/GetIngestionJobResponse.cs` |
| `GetIngestionJobError` | `src/AmazonBedrock/Errors/GetIngestionJobError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListIngestionJobs

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIngestionJobs(ListIngestionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `ListIngestionJobsResponse`
- **Error**: `ApiException<ListIngestionJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIngestionJobsRequest` | `src/AmazonBedrock/Requests/Ingestionjobs/ListIngestionJobsRequest.cs` |
| `KnowledgebasesDatasourcesIngestionjobsRequest` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesIngestionjobsRequest.cs` |
| `ListIngestionJobsResponse` | `src/AmazonBedrock/Models/ListIngestionJobsResponse.cs` |
| `ListIngestionJobsError` | `src/AmazonBedrock/Errors/ListIngestionJobsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartIngestionJob

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartIngestionJob(StartIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `StartIngestionJobResponse`
- **Error**: `ApiException<StartIngestionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartIngestionJobRequest` | `src/AmazonBedrock/Requests/Ingestionjobs/StartIngestionJobRequest.cs` |
| `KnowledgebasesDatasourcesIngestionjobsRequestStartIngestionJob` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesIngestionjobsRequestStartIngestionJob.cs` |
| `StartIngestionJobResponse` | `src/AmazonBedrock/Models/StartIngestionJobResponse.cs` |
| `StartIngestionJobError` | `src/AmazonBedrock/Errors/StartIngestionJobError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

