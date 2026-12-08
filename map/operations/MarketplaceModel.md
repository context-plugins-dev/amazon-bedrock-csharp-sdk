<!-- Generated file — do not edit; regenerated with the SDK. -->

# MarketplaceModel — operations

Accessor: `client.MarketplaceModel` · Source: `src/AmazonBedrock/Api/MarketplaceModel.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMarketplaceModelEndpoint

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateMarketplaceModelEndpoint(CreateMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateMarketplaceModelEndpointResponse`
- **Error**: `ApiException<CreateMarketplaceModelEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMarketplaceModelEndpointRequest` | `src/AmazonBedrock/Requests/MarketplaceModel/CreateMarketplaceModelEndpointRequest.cs` |
| `MarketplaceModelEndpointsRequest` | `src/AmazonBedrock/Models/MarketplaceModelEndpointsRequest.cs` |
| `CreateMarketplaceModelEndpointResponse` | `src/AmazonBedrock/Models/CreateMarketplaceModelEndpointResponse.cs` |
| `CreateMarketplaceModelEndpointError` | `src/AmazonBedrock/Errors/CreateMarketplaceModelEndpointError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteMarketplaceModelEndpoint

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMarketplaceModelEndpoint(DeleteMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteMarketplaceModelEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMarketplaceModelEndpointRequest` | `src/AmazonBedrock/Requests/MarketplaceModel/DeleteMarketplaceModelEndpointRequest.cs` |
| `DeleteMarketplaceModelEndpointError` | `src/AmazonBedrock/Errors/DeleteMarketplaceModelEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetMarketplaceModelEndpoint

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMarketplaceModelEndpoint(GetMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointArn`
- **Returns**: `GetMarketplaceModelEndpointResponse`
- **Error**: `ApiException<GetMarketplaceModelEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketplaceModelEndpointRequest` | `src/AmazonBedrock/Requests/MarketplaceModel/GetMarketplaceModelEndpointRequest.cs` |
| `GetMarketplaceModelEndpointResponse` | `src/AmazonBedrock/Models/GetMarketplaceModelEndpointResponse.cs` |
| `GetMarketplaceModelEndpointError` | `src/AmazonBedrock/Errors/GetMarketplaceModelEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListMarketplaceModelEndpoints

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListMarketplaceModelEndpoints(ListMarketplaceModelEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `modelSourceIdentifier` ← `ModelSourceIdentifier`
- **Returns**: `ListMarketplaceModelEndpointsResponse`
- **Error**: `ApiException<ListMarketplaceModelEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMarketplaceModelEndpointsRequest` | `src/AmazonBedrock/Requests/MarketplaceModel/ListMarketplaceModelEndpointsRequest.cs` |
| `ListMarketplaceModelEndpointsResponse` | `src/AmazonBedrock/Models/ListMarketplaceModelEndpointsResponse.cs` |
| `ListMarketplaceModelEndpointsError` | `src/AmazonBedrock/Errors/ListMarketplaceModelEndpointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateMarketplaceModelEndpoint

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMarketplaceModelEndpoint(UpdateMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointArn`
- **Returns**: `UpdateMarketplaceModelEndpointResponse`
- **Error**: `ApiException<UpdateMarketplaceModelEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMarketplaceModelEndpointRequest` | `src/AmazonBedrock/Requests/MarketplaceModel/UpdateMarketplaceModelEndpointRequest.cs` |
| `MarketplaceModelEndpointsRequestUpdateMarketplaceModelEndpoint` | `src/AmazonBedrock/Models/MarketplaceModelEndpointsRequestUpdateMarketplaceModelEndpoint.cs` |
| `UpdateMarketplaceModelEndpointResponse` | `src/AmazonBedrock/Models/UpdateMarketplaceModelEndpointResponse.cs` |
| `UpdateMarketplaceModelEndpointError` | `src/AmazonBedrock/Errors/UpdateMarketplaceModelEndpointError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

