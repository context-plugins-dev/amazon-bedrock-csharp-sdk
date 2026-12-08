<!-- Generated file — do not edit; regenerated with the SDK. -->

# EvaluationJobs — operations

Accessor: `client.EvaluationJobs` · Source: `src/AmazonBedrock/Api/EvaluationJobs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDeleteEvaluationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteEvaluationJob(BatchDeleteEvaluationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchDeleteEvaluationJobResponse`
- **Error**: `ApiException<BatchDeleteEvaluationJobApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteEvaluationJobRequest` | `src/AmazonBedrock/Requests/EvaluationJobs/BatchDeleteEvaluationJobRequest.cs` |
| `EvaluationJobsBatchDeleteRequest` | `src/AmazonBedrock/Models/EvaluationJobsBatchDeleteRequest.cs` |
| `BatchDeleteEvaluationJobResponse` | `src/AmazonBedrock/Models/BatchDeleteEvaluationJobResponse.cs` |
| `BatchDeleteEvaluationJobApiError` | `src/AmazonBedrock/Errors/BatchDeleteEvaluationJobApiError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateEvaluationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateEvaluationJob(CreateEvaluationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateEvaluationJobResponse`
- **Error**: `ApiException<CreateEvaluationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEvaluationJobRequest` | `src/AmazonBedrock/Requests/EvaluationJobs/CreateEvaluationJobRequest.cs` |
| `EvaluationJobsRequest` | `src/AmazonBedrock/Models/EvaluationJobsRequest.cs` |
| `CreateEvaluationJobResponse` | `src/AmazonBedrock/Models/CreateEvaluationJobResponse.cs` |
| `CreateEvaluationJobError` | `src/AmazonBedrock/Errors/CreateEvaluationJobError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetEvaluationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEvaluationJob(GetEvaluationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobIdentifier`
- **Returns**: `GetEvaluationJobResponse`
- **Error**: `ApiException<GetEvaluationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvaluationJobRequest` | `src/AmazonBedrock/Requests/EvaluationJobs/GetEvaluationJobRequest.cs` |
| `GetEvaluationJobResponse` | `src/AmazonBedrock/Models/GetEvaluationJobResponse.cs` |
| `GetEvaluationJobError` | `src/AmazonBedrock/Errors/GetEvaluationJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListEvaluationJobs

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEvaluationJobs(ListEvaluationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `creationTimeAfter` ← `CreationTimeAfter`, `creationTimeBefore` ← `CreationTimeBefore`, `statusEquals` ← `StatusEquals`, `applicationTypeEquals` ← `ApplicationTypeEquals`, `nameContains` ← `NameContains`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListEvaluationJobsResponse`
- **Error**: `ApiException<ListEvaluationJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEvaluationJobsRequest` | `src/AmazonBedrock/Requests/EvaluationJobs/ListEvaluationJobsRequest.cs` |
| `StatusEqualsAmazonBedrockEvaluationJobsApi` | `src/AmazonBedrock/Models/Enums/StatusEqualsAmazonBedrockEvaluationJobsApi.cs` |
| `ApplicationTypeEquals` | `src/AmazonBedrock/Models/Enums/ApplicationTypeEquals.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListEvaluationJobsResponse` | `src/AmazonBedrock/Models/ListEvaluationJobsResponse.cs` |
| `ListEvaluationJobsError` | `src/AmazonBedrock/Errors/ListEvaluationJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

