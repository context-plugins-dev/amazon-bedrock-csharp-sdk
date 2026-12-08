<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProvisionedThroughput — operations

Accessor: `client.ProvisionedThroughput` · Source: `src/AmazonBedrock/Api/ProvisionedThroughput.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProvisionedModelThroughput2

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateProvisionedModelThroughput2(CreateProvisionedModelThroughput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateProvisionedModelThroughputResponse`
- **Error**: `ApiException<CreateProvisionedModelThroughput2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisionedModelThroughput2Request` | `src/AmazonBedrock/Requests/ProvisionedThroughput/CreateProvisionedModelThroughput2Request.cs` |
| `ProvisionedModelThroughputRequest` | `src/AmazonBedrock/Models/ProvisionedModelThroughputRequest.cs` |
| `CreateProvisionedModelThroughputResponse` | `src/AmazonBedrock/Models/CreateProvisionedModelThroughputResponse.cs` |
| `CreateProvisionedModelThroughput2Error` | `src/AmazonBedrock/Errors/CreateProvisionedModelThroughput2Error.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListProvisionedModelThroughputs2

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProvisionedModelThroughputs2(ListProvisionedModelThroughputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `creationTimeAfter` ← `CreationTimeAfter`, `creationTimeBefore` ← `CreationTimeBefore`, `statusEquals` ← `StatusEquals`, `modelArnEquals` ← `ModelArnEquals`, `nameContains` ← `NameContains`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListProvisionedModelThroughputsResponse`
- **Error**: `ApiException<ListProvisionedModelThroughputs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProvisionedModelThroughputs2Request` | `src/AmazonBedrock/Requests/ProvisionedThroughput/ListProvisionedModelThroughputs2Request.cs` |
| `StatusEqualsAmazonBedrockProvisionedModelThroughputApi` | `src/AmazonBedrock/Models/Enums/StatusEqualsAmazonBedrockProvisionedModelThroughputApi.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListProvisionedModelThroughputsResponse` | `src/AmazonBedrock/Models/ListProvisionedModelThroughputsResponse.cs` |
| `ListProvisionedModelThroughputs2Error` | `src/AmazonBedrock/Errors/ListProvisionedModelThroughputs2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

