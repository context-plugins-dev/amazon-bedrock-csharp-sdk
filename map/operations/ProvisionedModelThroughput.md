<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProvisionedModelThroughput — operations

Accessor: `client.ProvisionedModelThroughput` · Source: `src/AmazonBedrock/Api/ProvisionedModelThroughput.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProvisionedModelThroughput

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateProvisionedModelThroughput(CreateProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateProvisionedModelThroughputResponse`
- **Error**: `ApiException<CreateProvisionedModelThroughputError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisionedModelThroughputRequest` | `src/AmazonBedrock/Requests/ProvisionedModelThroughput/CreateProvisionedModelThroughputRequest.cs` |
| `ProvisionedModelThroughputRequest` | `src/AmazonBedrock/Models/ProvisionedModelThroughputRequest.cs` |
| `CreateProvisionedModelThroughputResponse` | `src/AmazonBedrock/Models/CreateProvisionedModelThroughputResponse.cs` |
| `CreateProvisionedModelThroughputError` | `src/AmazonBedrock/Errors/CreateProvisionedModelThroughputError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteProvisionedModelThroughput

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProvisionedModelThroughput(DeleteProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProvisionedModelId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteProvisionedModelThroughputError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProvisionedModelThroughputRequest` | `src/AmazonBedrock/Requests/ProvisionedModelThroughput/DeleteProvisionedModelThroughputRequest.cs` |
| `DeleteProvisionedModelThroughputError` | `src/AmazonBedrock/Errors/DeleteProvisionedModelThroughputError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetProvisionedModelThroughput

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetProvisionedModelThroughput(GetProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProvisionedModelId`
- **Returns**: `GetProvisionedModelThroughputResponse`
- **Error**: `ApiException<GetProvisionedModelThroughputError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProvisionedModelThroughputRequest` | `src/AmazonBedrock/Requests/ProvisionedModelThroughput/GetProvisionedModelThroughputRequest.cs` |
| `GetProvisionedModelThroughputResponse` | `src/AmazonBedrock/Models/GetProvisionedModelThroughputResponse.cs` |
| `GetProvisionedModelThroughputError` | `src/AmazonBedrock/Errors/GetProvisionedModelThroughputError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListProvisionedModelThroughputs

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProvisionedModelThroughputs(ListProvisionedModelThroughputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `creationTimeAfter` ← `CreationTimeAfter`, `creationTimeBefore` ← `CreationTimeBefore`, `statusEquals` ← `StatusEquals`, `modelArnEquals` ← `ModelArnEquals`, `nameContains` ← `NameContains`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListProvisionedModelThroughputsResponse`
- **Error**: `ApiException<ListProvisionedModelThroughputsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProvisionedModelThroughputsRequest` | `src/AmazonBedrock/Requests/ProvisionedModelThroughput/ListProvisionedModelThroughputsRequest.cs` |
| `StatusEqualsAmazonBedrockProvisionedModelThroughputApi` | `src/AmazonBedrock/Models/Enums/StatusEqualsAmazonBedrockProvisionedModelThroughputApi.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListProvisionedModelThroughputsResponse` | `src/AmazonBedrock/Models/ListProvisionedModelThroughputsResponse.cs` |
| `ListProvisionedModelThroughputsError` | `src/AmazonBedrock/Errors/ListProvisionedModelThroughputsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateProvisionedModelThroughput

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProvisionedModelThroughput(UpdateProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProvisionedModelId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateProvisionedModelThroughputError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProvisionedModelThroughputRequest` | `src/AmazonBedrock/Requests/ProvisionedModelThroughput/UpdateProvisionedModelThroughputRequest.cs` |
| `ProvisionedModelThroughputRequestUpdateProvisionedModelThroughput` | `src/AmazonBedrock/Models/ProvisionedModelThroughputRequestUpdateProvisionedModelThroughput.cs` |
| `UpdateProvisionedModelThroughputError` | `src/AmazonBedrock/Errors/UpdateProvisionedModelThroughputError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

