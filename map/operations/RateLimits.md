<!-- Generated file — do not edit; regenerated with the SDK. -->

# RateLimits — operations

Accessor: `client.RateLimits` · Source: `src/AmazonBedrock/Api/RateLimits.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchPutGatewayRateLimits

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutGatewayRateLimits(BatchPutGatewayRateLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayIdentifier`
- **Returns**: `BatchPutGatewayRateLimitsResponse`
- **Error**: `ApiException<BatchPutGatewayRateLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutGatewayRateLimitsRequest` | `src/AmazonBedrock/Requests/RateLimits/BatchPutGatewayRateLimitsRequest.cs` |
| `GatewaysRateLimitsBatchRequest` | `src/AmazonBedrock/Models/GatewaysRateLimitsBatchRequest.cs` |
| `BatchPutGatewayRateLimitsResponse` | `src/AmazonBedrock/Models/BatchPutGatewayRateLimitsResponse.cs` |
| `BatchPutGatewayRateLimitsError` | `src/AmazonBedrock/Errors/BatchPutGatewayRateLimitsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateGatewayRateLimit

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGatewayRateLimit(CreateGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayIdentifier`
- **Returns**: `CreateGatewayRateLimitResponse`
- **Error**: `ApiException<CreateGatewayRateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGatewayRateLimitRequest` | `src/AmazonBedrock/Requests/RateLimits/CreateGatewayRateLimitRequest.cs` |
| `GatewaysRateLimitsRequest` | `src/AmazonBedrock/Models/GatewaysRateLimitsRequest.cs` |
| `CreateGatewayRateLimitResponse` | `src/AmazonBedrock/Models/CreateGatewayRateLimitResponse.cs` |
| `CreateGatewayRateLimitError` | `src/AmazonBedrock/Errors/CreateGatewayRateLimitError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteGatewayRateLimit

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGatewayRateLimit(DeleteGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayIdentifier`, `RateLimitId`
- **Returns**: `DeleteGatewayRateLimitResponse`
- **Error**: `ApiException<DeleteGatewayRateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGatewayRateLimitRequest` | `src/AmazonBedrock/Requests/RateLimits/DeleteGatewayRateLimitRequest.cs` |
| `DeleteGatewayRateLimitResponse` | `src/AmazonBedrock/Models/DeleteGatewayRateLimitResponse.cs` |
| `DeleteGatewayRateLimitError` | `src/AmazonBedrock/Errors/DeleteGatewayRateLimitError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetGatewayRateLimit

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetGatewayRateLimit(GetGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayIdentifier`, `RateLimitId`
- **Returns**: `GetGatewayRateLimitResponse`
- **Error**: `ApiException<GetGatewayRateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGatewayRateLimitRequest` | `src/AmazonBedrock/Requests/RateLimits/GetGatewayRateLimitRequest.cs` |
| `GetGatewayRateLimitResponse` | `src/AmazonBedrock/Models/GetGatewayRateLimitResponse.cs` |
| `GetGatewayRateLimitError` | `src/AmazonBedrock/Errors/GetGatewayRateLimitError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListGatewayRateLimits

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGatewayRateLimits(ListGatewayRateLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayIdentifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListGatewayRateLimitsResponse`
- **Error**: `ApiException<ListGatewayRateLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGatewayRateLimitsRequest` | `src/AmazonBedrock/Requests/RateLimits/ListGatewayRateLimitsRequest.cs` |
| `ListGatewayRateLimitsResponse` | `src/AmazonBedrock/Models/ListGatewayRateLimitsResponse.cs` |
| `ListGatewayRateLimitsError` | `src/AmazonBedrock/Errors/ListGatewayRateLimitsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateGatewayRateLimit

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGatewayRateLimit(UpdateGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayIdentifier`, `RateLimitId`
- **Returns**: `UpdateGatewayRateLimitResponse`
- **Error**: `ApiException<UpdateGatewayRateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGatewayRateLimitRequest` | `src/AmazonBedrock/Requests/RateLimits/UpdateGatewayRateLimitRequest.cs` |
| `GatewaysRateLimitsRequestUpdateGatewayRateLimit` | `src/AmazonBedrock/Models/GatewaysRateLimitsRequestUpdateGatewayRateLimit.cs` |
| `UpdateGatewayRateLimitResponse` | `src/AmazonBedrock/Models/UpdateGatewayRateLimitResponse.cs` |
| `UpdateGatewayRateLimitError` | `src/AmazonBedrock/Errors/UpdateGatewayRateLimitError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

