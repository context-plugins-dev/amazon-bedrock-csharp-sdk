<!-- Generated file — do not edit; regenerated with the SDK. -->

# RuntimeEndpoints — operations

Accessor: `client.RuntimeEndpoints` · Source: `src/AmazonBedrock/Api/RuntimeEndpoints.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAgentRuntimeEndpoint

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAgentRuntimeEndpoint(CreateAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeId`
- **Returns**: `CreateAgentRuntimeEndpointResponse`
- **Error**: `ApiException<CreateAgentRuntimeEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAgentRuntimeEndpointRequest` | `src/AmazonBedrock/Requests/RuntimeEndpoints/CreateAgentRuntimeEndpointRequest.cs` |
| `RuntimesRuntimeEndpointsRequest` | `src/AmazonBedrock/Models/RuntimesRuntimeEndpointsRequest.cs` |
| `CreateAgentRuntimeEndpointResponse` | `src/AmazonBedrock/Models/CreateAgentRuntimeEndpointResponse.cs` |
| `CreateAgentRuntimeEndpointError` | `src/AmazonBedrock/Errors/CreateAgentRuntimeEndpointError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteAgentRuntimeEndpoint

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAgentRuntimeEndpoint(DeleteAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeId`, `EndpointName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteAgentRuntimeEndpointResponse`
- **Error**: `ApiException<DeleteAgentRuntimeEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAgentRuntimeEndpointRequest` | `src/AmazonBedrock/Requests/RuntimeEndpoints/DeleteAgentRuntimeEndpointRequest.cs` |
| `DeleteAgentRuntimeEndpointResponse` | `src/AmazonBedrock/Models/DeleteAgentRuntimeEndpointResponse.cs` |
| `DeleteAgentRuntimeEndpointError` | `src/AmazonBedrock/Errors/DeleteAgentRuntimeEndpointError.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAgentRuntimeEndpoint

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAgentRuntimeEndpoint(GetAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeId`, `EndpointName`
- **Returns**: `GetAgentRuntimeEndpointResponse`
- **Error**: `ApiException<GetAgentRuntimeEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentRuntimeEndpointRequest` | `src/AmazonBedrock/Requests/RuntimeEndpoints/GetAgentRuntimeEndpointRequest.cs` |
| `GetAgentRuntimeEndpointResponse` | `src/AmazonBedrock/Models/GetAgentRuntimeEndpointResponse.cs` |
| `GetAgentRuntimeEndpointError` | `src/AmazonBedrock/Errors/GetAgentRuntimeEndpointError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAgentRuntimeEndpoints

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAgentRuntimeEndpoints(ListAgentRuntimeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAgentRuntimeEndpointsResponse`
- **Error**: `ApiException<ListAgentRuntimeEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentRuntimeEndpointsRequest` | `src/AmazonBedrock/Requests/RuntimeEndpoints/ListAgentRuntimeEndpointsRequest.cs` |
| `ListAgentRuntimeEndpointsResponse` | `src/AmazonBedrock/Models/ListAgentRuntimeEndpointsResponse.cs` |
| `ListAgentRuntimeEndpointsError` | `src/AmazonBedrock/Errors/ListAgentRuntimeEndpointsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateAgentRuntimeEndpoint

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAgentRuntimeEndpoint(UpdateAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeId`, `EndpointName`
- **Returns**: `UpdateAgentRuntimeEndpointResponse`
- **Error**: `ApiException<UpdateAgentRuntimeEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAgentRuntimeEndpointRequest` | `src/AmazonBedrock/Requests/RuntimeEndpoints/UpdateAgentRuntimeEndpointRequest.cs` |
| `RuntimesRuntimeEndpointsRequestUpdateAgentRuntimeEndpoint` | `src/AmazonBedrock/Models/RuntimesRuntimeEndpointsRequestUpdateAgentRuntimeEndpoint.cs` |
| `UpdateAgentRuntimeEndpointResponse` | `src/AmazonBedrock/Models/UpdateAgentRuntimeEndpointResponse.cs` |
| `UpdateAgentRuntimeEndpointError` | `src/AmazonBedrock/Errors/UpdateAgentRuntimeEndpointError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

