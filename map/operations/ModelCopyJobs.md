<!-- Generated file — do not edit; regenerated with the SDK. -->

# ModelCopyJobs — operations

Accessor: `client.ModelCopyJobs` · Source: `src/AmazonBedrock/Api/ModelCopyJobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateModelCopyJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateModelCopyJob(CreateModelCopyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateModelCopyJobResponse`
- **Error**: `ApiException<CreateModelCopyJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetTooManyTagsException([NotNullWhen(true)] out TooManyTagsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateModelCopyJobRequest` | `src/AmazonBedrock/Requests/ModelCopyJobs/CreateModelCopyJobRequest.cs` |
| `ModelCopyJobsRequest` | `src/AmazonBedrock/Models/ModelCopyJobsRequest.cs` |
| `CreateModelCopyJobResponse` | `src/AmazonBedrock/Models/CreateModelCopyJobResponse.cs` |
| `CreateModelCopyJobError` | `src/AmazonBedrock/Errors/CreateModelCopyJobError.cs` |
| `TooManyTagsException` | `src/AmazonBedrock/Models/TooManyTagsException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetModelCopyJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetModelCopyJob(GetModelCopyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobArn`
- **Returns**: `GetModelCopyJobResponse`
- **Error**: `ApiException<GetModelCopyJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetModelCopyJobRequest` | `src/AmazonBedrock/Requests/ModelCopyJobs/GetModelCopyJobRequest.cs` |
| `GetModelCopyJobResponse` | `src/AmazonBedrock/Models/GetModelCopyJobResponse.cs` |
| `GetModelCopyJobError` | `src/AmazonBedrock/Errors/GetModelCopyJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListModelCopyJobs

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListModelCopyJobs(ListModelCopyJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `creationTimeAfter` ← `CreationTimeAfter`, `creationTimeBefore` ← `CreationTimeBefore`, `statusEquals` ← `StatusEquals`, `sourceAccountEquals` ← `SourceAccountEquals`, `sourceModelArnEquals` ← `SourceModelArnEquals`, `outputModelNameContains` ← `OutputModelNameContains`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListModelCopyJobsResponse`
- **Error**: `ApiException<ListModelCopyJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListModelCopyJobsRequest` | `src/AmazonBedrock/Requests/ModelCopyJobs/ListModelCopyJobsRequest.cs` |
| `StatusEquals` | `src/AmazonBedrock/Models/Enums/StatusEquals.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListModelCopyJobsResponse` | `src/AmazonBedrock/Models/ListModelCopyJobsResponse.cs` |
| `ListModelCopyJobsError` | `src/AmazonBedrock/Errors/ListModelCopyJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

