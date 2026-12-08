<!-- Generated file — do not edit; regenerated with the SDK. -->

# AdvancedPromptOptimizationJobs — operations

Accessor: `client.AdvancedPromptOptimizationJobs` · Source: `src/AmazonBedrock/Api/AdvancedPromptOptimizationJobs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDeleteAdvancedPromptOptimizationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteAdvancedPromptOptimizationJob(BatchDeleteAdvancedPromptOptimizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchDeleteAdvancedPromptOptimizationJobResponse`
- **Error**: `ApiException<BatchDeleteAdvancedPromptOptimizationJobApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteAdvancedPromptOptimizationJobRequest` | `src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/BatchDeleteAdvancedPromptOptimizationJobRequest.cs` |
| `AdvancedPromptOptimizationJobBatchDeleteRequest` | `src/AmazonBedrock/Models/AdvancedPromptOptimizationJobBatchDeleteRequest.cs` |
| `BatchDeleteAdvancedPromptOptimizationJobResponse` | `src/AmazonBedrock/Models/BatchDeleteAdvancedPromptOptimizationJobResponse.cs` |
| `BatchDeleteAdvancedPromptOptimizationJobApiError` | `src/AmazonBedrock/Errors/BatchDeleteAdvancedPromptOptimizationJobApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateAdvancedPromptOptimizationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAdvancedPromptOptimizationJob(CreateAdvancedPromptOptimizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAdvancedPromptOptimizationJobResponse`
- **Error**: `ApiException<CreateAdvancedPromptOptimizationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAdvancedPromptOptimizationJobRequest` | `src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/CreateAdvancedPromptOptimizationJobRequest.cs` |
| `AdvancedPromptOptimizationJobsRequest` | `src/AmazonBedrock/Models/AdvancedPromptOptimizationJobsRequest.cs` |
| `CreateAdvancedPromptOptimizationJobResponse` | `src/AmazonBedrock/Models/CreateAdvancedPromptOptimizationJobResponse.cs` |
| `CreateAdvancedPromptOptimizationJobError` | `src/AmazonBedrock/Errors/CreateAdvancedPromptOptimizationJobError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAdvancedPromptOptimizationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAdvancedPromptOptimizationJob(GetAdvancedPromptOptimizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobIdentifier`
- **Returns**: `GetAdvancedPromptOptimizationJobResponse`
- **Error**: `ApiException<GetAdvancedPromptOptimizationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAdvancedPromptOptimizationJobRequest` | `src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/GetAdvancedPromptOptimizationJobRequest.cs` |
| `GetAdvancedPromptOptimizationJobResponse` | `src/AmazonBedrock/Models/GetAdvancedPromptOptimizationJobResponse.cs` |
| `GetAdvancedPromptOptimizationJobError` | `src/AmazonBedrock/Errors/GetAdvancedPromptOptimizationJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAdvancedPromptOptimizationJobs

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAdvancedPromptOptimizationJobs(ListAdvancedPromptOptimizationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListAdvancedPromptOptimizationJobsResponse`
- **Error**: `ApiException<ListAdvancedPromptOptimizationJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAdvancedPromptOptimizationJobsRequest` | `src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/ListAdvancedPromptOptimizationJobsRequest.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListAdvancedPromptOptimizationJobsResponse` | `src/AmazonBedrock/Models/ListAdvancedPromptOptimizationJobsResponse.cs` |
| `ListAdvancedPromptOptimizationJobsError` | `src/AmazonBedrock/Errors/ListAdvancedPromptOptimizationJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

