<!-- Generated file — do not edit; regenerated with the SDK. -->

# OnlineEvaluationConfigs — operations

Accessor: `client.OnlineEvaluationConfigs` · Source: `src/AmazonBedrock/Api/OnlineEvaluationConfigs.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOnlineEvaluationConfig

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateOnlineEvaluationConfig(CreateOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateOnlineEvaluationConfigResponse`
- **Error**: `ApiException<CreateOnlineEvaluationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOnlineEvaluationConfigRequest` | `src/AmazonBedrock/Requests/OnlineEvaluationConfigs/CreateOnlineEvaluationConfigRequest.cs` |
| `OnlineEvaluationConfigsCreateRequest` | `src/AmazonBedrock/Models/OnlineEvaluationConfigsCreateRequest.cs` |
| `CreateOnlineEvaluationConfigResponse` | `src/AmazonBedrock/Models/CreateOnlineEvaluationConfigResponse.cs` |
| `CreateOnlineEvaluationConfigError` | `src/AmazonBedrock/Errors/CreateOnlineEvaluationConfigError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteOnlineEvaluationConfig

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOnlineEvaluationConfig(DeleteOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OnlineEvaluationConfigId`
- **Returns**: `DeleteOnlineEvaluationConfigResponse`
- **Error**: `ApiException<DeleteOnlineEvaluationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOnlineEvaluationConfigRequest` | `src/AmazonBedrock/Requests/OnlineEvaluationConfigs/DeleteOnlineEvaluationConfigRequest.cs` |
| `DeleteOnlineEvaluationConfigResponse` | `src/AmazonBedrock/Models/DeleteOnlineEvaluationConfigResponse.cs` |
| `DeleteOnlineEvaluationConfigError` | `src/AmazonBedrock/Errors/DeleteOnlineEvaluationConfigError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetOnlineEvaluationConfig

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetOnlineEvaluationConfig(GetOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OnlineEvaluationConfigId`
- **Returns**: `GetOnlineEvaluationConfigResponse`
- **Error**: `ApiException<GetOnlineEvaluationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOnlineEvaluationConfigRequest` | `src/AmazonBedrock/Requests/OnlineEvaluationConfigs/GetOnlineEvaluationConfigRequest.cs` |
| `GetOnlineEvaluationConfigResponse` | `src/AmazonBedrock/Models/GetOnlineEvaluationConfigResponse.cs` |
| `GetOnlineEvaluationConfigError` | `src/AmazonBedrock/Errors/GetOnlineEvaluationConfigError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListOnlineEvaluationConfigs

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListOnlineEvaluationConfigs(ListOnlineEvaluationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListOnlineEvaluationConfigsResponse`
- **Error**: `ApiException<ListOnlineEvaluationConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOnlineEvaluationConfigsRequest` | `src/AmazonBedrock/Requests/OnlineEvaluationConfigs/ListOnlineEvaluationConfigsRequest.cs` |
| `ListOnlineEvaluationConfigsResponse` | `src/AmazonBedrock/Models/ListOnlineEvaluationConfigsResponse.cs` |
| `ListOnlineEvaluationConfigsError` | `src/AmazonBedrock/Errors/ListOnlineEvaluationConfigsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateOnlineEvaluationConfig

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOnlineEvaluationConfig(UpdateOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OnlineEvaluationConfigId`
- **Returns**: `UpdateOnlineEvaluationConfigResponse`
- **Error**: `ApiException<UpdateOnlineEvaluationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOnlineEvaluationConfigRequest` | `src/AmazonBedrock/Requests/OnlineEvaluationConfigs/UpdateOnlineEvaluationConfigRequest.cs` |
| `OnlineEvaluationConfigsRequest` | `src/AmazonBedrock/Models/OnlineEvaluationConfigsRequest.cs` |
| `UpdateOnlineEvaluationConfigResponse` | `src/AmazonBedrock/Models/UpdateOnlineEvaluationConfigResponse.cs` |
| `UpdateOnlineEvaluationConfigError` | `src/AmazonBedrock/Errors/UpdateOnlineEvaluationConfigError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

