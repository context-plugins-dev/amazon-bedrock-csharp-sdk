<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sessions — operations

Accessor: `client.Sessions` · Source: `src/AmazonBedrock/Api/Sessions.cs` · 19 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSession(CreateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSessionResponse`
- **Error**: `ApiException<CreateSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSessionRequest` | `src/AmazonBedrock/Requests/Sessions/CreateSessionRequest.cs` |
| `SessionsRequest` | `src/AmazonBedrock/Models/SessionsRequest.cs` |
| `CreateSessionResponse` | `src/AmazonBedrock/Models/CreateSessionResponse.cs` |
| `CreateSessionError` | `src/AmazonBedrock/Errors/CreateSessionError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### DeleteCapacityProviderSession

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCapacityProviderSession(DeleteCapacityProviderSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CapacityProviderId`, `SessionId`
- **Returns**: `DeleteCapacityProviderSessionResponse`
- **Error**: `ApiException<DeleteCapacityProviderSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCapacityProviderSessionRequest` | `src/AmazonBedrock/Requests/Sessions/DeleteCapacityProviderSessionRequest.cs` |
| `DeleteCapacityProviderSessionResponse` | `src/AmazonBedrock/Models/DeleteCapacityProviderSessionResponse.cs` |
| `DeleteCapacityProviderSessionError` | `src/AmazonBedrock/Errors/DeleteCapacityProviderSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSession(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSessionRequest` | `src/AmazonBedrock/Requests/Sessions/DeleteSessionRequest.cs` |
| `DeleteSessionError` | `src/AmazonBedrock/Errors/DeleteSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### EndSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `EndSession(EndSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Returns**: `EndSessionResponse`
- **Error**: `ApiException<EndSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EndSessionRequest` | `src/AmazonBedrock/Requests/Sessions/EndSessionRequest.cs` |
| `EndSessionResponse` | `src/AmazonBedrock/Models/EndSessionResponse.cs` |
| `EndSessionError` | `src/AmazonBedrock/Errors/EndSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### GetBrowserSession

- **Auth**: `options.Sigv4`
- **Signature**: `GetBrowserSession(GetBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserIdentifier`, `SessionId`
- **Query params (wire ← C#)**: `sessionId` ← `SessionId`
- **Returns**: `GetBrowserSessionResponse`
- **Error**: `ApiException<GetBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrowserSessionRequest` | `src/AmazonBedrock/Requests/Sessions/GetBrowserSessionRequest.cs` |
| `GetBrowserSessionResponse` | `src/AmazonBedrock/Models/GetBrowserSessionResponse.cs` |
| `GetBrowserSessionError` | `src/AmazonBedrock/Errors/GetBrowserSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetCodeInterpreterSession

- **Auth**: `options.Sigv4`
- **Signature**: `GetCodeInterpreterSession(GetCodeInterpreterSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CodeInterpreterIdentifier`, `SessionId`
- **Query params (wire ← C#)**: `sessionId` ← `SessionId`
- **Returns**: `GetCodeInterpreterSessionResponse`
- **Error**: `ApiException<GetCodeInterpreterSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCodeInterpreterSessionRequest` | `src/AmazonBedrock/Requests/Sessions/GetCodeInterpreterSessionRequest.cs` |
| `GetCodeInterpreterSessionResponse` | `src/AmazonBedrock/Models/GetCodeInterpreterSessionResponse.cs` |
| `GetCodeInterpreterSessionError` | `src/AmazonBedrock/Errors/GetCodeInterpreterSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSession(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Returns**: `GetSessionResponse`
- **Error**: `ApiException<GetSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionRequest` | `src/AmazonBedrock/Requests/Sessions/GetSessionRequest.cs` |
| `GetSessionResponse` | `src/AmazonBedrock/Models/GetSessionResponse.cs` |
| `GetSessionError` | `src/AmazonBedrock/Errors/GetSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### InvokeBrowser

- **Auth**: `options.Sigv4`
- **Signature**: `InvokeBrowser(InvokeBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserIdentifier`, `XAmznBrowserSessionId`
- **Returns**: `InvokeBrowserResponse`
- **Error**: `ApiException<InvokeBrowserError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeBrowserRequest` | `src/AmazonBedrock/Requests/Sessions/InvokeBrowserRequest.cs` |
| `BrowsersSessionsInvokeRequest` | `src/AmazonBedrock/Models/BrowsersSessionsInvokeRequest.cs` |
| `InvokeBrowserResponse` | `src/AmazonBedrock/Models/InvokeBrowserResponse.cs` |
| `InvokeBrowserError` | `src/AmazonBedrock/Errors/InvokeBrowserError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListBrowserSessions

- **Auth**: `options.Sigv4`
- **Signature**: `ListBrowserSessions(ListBrowserSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserIdentifier`
- **Returns**: `ListBrowserSessionsResponse`
- **Error**: `ApiException<ListBrowserSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrowserSessionsRequest` | `src/AmazonBedrock/Requests/Sessions/ListBrowserSessionsRequest.cs` |
| `BrowsersSessionsListRequest` | `src/AmazonBedrock/Models/BrowsersSessionsListRequest.cs` |
| `ListBrowserSessionsResponse` | `src/AmazonBedrock/Models/ListBrowserSessionsResponse.cs` |
| `ListBrowserSessionsError` | `src/AmazonBedrock/Errors/ListBrowserSessionsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListCodeInterpreterSessions

- **Auth**: `options.Sigv4`
- **Signature**: `ListCodeInterpreterSessions(ListCodeInterpreterSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CodeInterpreterIdentifier`
- **Returns**: `ListCodeInterpreterSessionsResponse`
- **Error**: `ApiException<ListCodeInterpreterSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCodeInterpreterSessionsRequest` | `src/AmazonBedrock/Requests/Sessions/ListCodeInterpreterSessionsRequest.cs` |
| `CodeInterpretersSessionsListRequest` | `src/AmazonBedrock/Models/CodeInterpretersSessionsListRequest.cs` |
| `ListCodeInterpreterSessionsResponse` | `src/AmazonBedrock/Models/ListCodeInterpreterSessionsResponse.cs` |
| `ListCodeInterpreterSessionsError` | `src/AmazonBedrock/Errors/ListCodeInterpreterSessionsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListEvents

- **Auth**: `options.Sigv4`
- **Signature**: `ListEvents(ListEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`, `SessionId`, `ActorId`
- **Returns**: `ListEventsOutput`
- **Error**: `ApiException<ListEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventsRequest` | `src/AmazonBedrock/Requests/Sessions/ListEventsRequest.cs` |
| `MemoriesActorSessionsSessionIdRequest` | `src/AmazonBedrock/Models/MemoriesActorSessionsSessionIdRequest.cs` |
| `ListEventsOutput` | `src/AmazonBedrock/Models/ListEventsOutput.cs` |
| `ListEventsError` | `src/AmazonBedrock/Errors/ListEventsError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### ListSessions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSessions(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSessionsResponse`
- **Error**: `ApiException<ListSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSessionsRequest` | `src/AmazonBedrock/Requests/Sessions/ListSessionsRequest.cs` |
| `ListSessionsResponse` | `src/AmazonBedrock/Models/ListSessionsResponse.cs` |
| `ListSessionsError` | `src/AmazonBedrock/Errors/ListSessionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### ListSessionsAmazonBedrockSessionsApi

- **Auth**: `options.Sigv4`
- **Signature**: `ListSessionsAmazonBedrockSessionsApi(ListSessionsAmazonBedrockSessionsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`, `ActorId`
- **Returns**: `ListSessionsOutput`
- **Error**: `ApiException<ListSessionsAmazonBedrockSessionsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSessionsAmazonBedrockSessionsApiRequest` | `src/AmazonBedrock/Requests/Sessions/ListSessionsAmazonBedrockSessionsApiRequest.cs` |
| `MemoriesActorSessionsRequest` | `src/AmazonBedrock/Models/MemoriesActorSessionsRequest.cs` |
| `ListSessionsOutput` | `src/AmazonBedrock/Models/ListSessionsOutput.cs` |
| `ListSessionsAmazonBedrockSessionsApiError` | `src/AmazonBedrock/Errors/ListSessionsAmazonBedrockSessionsApiError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### StartBrowserSession

- **Auth**: `options.Sigv4`
- **Signature**: `StartBrowserSession(StartBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserIdentifier`
- **Returns**: `StartBrowserSessionResponse`
- **Error**: `ApiException<StartBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBrowserSessionRequest` | `src/AmazonBedrock/Requests/Sessions/StartBrowserSessionRequest.cs` |
| `BrowsersSessionsStartRequest` | `src/AmazonBedrock/Models/BrowsersSessionsStartRequest.cs` |
| `StartBrowserSessionResponse` | `src/AmazonBedrock/Models/StartBrowserSessionResponse.cs` |
| `StartBrowserSessionError` | `src/AmazonBedrock/Errors/StartBrowserSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartCodeInterpreterSession

- **Auth**: `options.Sigv4`
- **Signature**: `StartCodeInterpreterSession(StartCodeInterpreterSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CodeInterpreterIdentifier`
- **Returns**: `StartCodeInterpreterSessionResponse`
- **Error**: `ApiException<StartCodeInterpreterSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCodeInterpreterSessionRequest` | `src/AmazonBedrock/Requests/Sessions/StartCodeInterpreterSessionRequest.cs` |
| `CodeInterpretersSessionsStartRequest` | `src/AmazonBedrock/Models/CodeInterpretersSessionsStartRequest.cs` |
| `StartCodeInterpreterSessionResponse` | `src/AmazonBedrock/Models/StartCodeInterpreterSessionResponse.cs` |
| `StartCodeInterpreterSessionError` | `src/AmazonBedrock/Errors/StartCodeInterpreterSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StopBrowserSession

- **Auth**: `options.Sigv4`
- **Signature**: `StopBrowserSession(StopBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserIdentifier`, `SessionId`
- **Query params (wire ← C#)**: `sessionId` ← `SessionId`
- **Returns**: `StopBrowserSessionResponse`
- **Error**: `ApiException<StopBrowserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopBrowserSessionRequest` | `src/AmazonBedrock/Requests/Sessions/StopBrowserSessionRequest.cs` |
| `BrowsersSessionsStopRequest` | `src/AmazonBedrock/Models/BrowsersSessionsStopRequest.cs` |
| `StopBrowserSessionResponse` | `src/AmazonBedrock/Models/StopBrowserSessionResponse.cs` |
| `StopBrowserSessionError` | `src/AmazonBedrock/Errors/StopBrowserSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StopCodeInterpreterSession

- **Auth**: `options.Sigv4`
- **Signature**: `StopCodeInterpreterSession(StopCodeInterpreterSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CodeInterpreterIdentifier`, `SessionId`
- **Query params (wire ← C#)**: `sessionId` ← `SessionId`
- **Returns**: `StopCodeInterpreterSessionResponse`
- **Error**: `ApiException<StopCodeInterpreterSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopCodeInterpreterSessionRequest` | `src/AmazonBedrock/Requests/Sessions/StopCodeInterpreterSessionRequest.cs` |
| `CodeInterpretersSessionsStopRequest` | `src/AmazonBedrock/Models/CodeInterpretersSessionsStopRequest.cs` |
| `StopCodeInterpreterSessionResponse` | `src/AmazonBedrock/Models/StopCodeInterpreterSessionResponse.cs` |
| `StopCodeInterpreterSessionError` | `src/AmazonBedrock/Errors/StopCodeInterpreterSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateBrowserStream

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBrowserStream(UpdateBrowserStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserIdentifier`, `SessionId`
- **Query params (wire ← C#)**: `sessionId` ← `SessionId`
- **Returns**: `UpdateBrowserStreamResponse`
- **Error**: `ApiException<UpdateBrowserStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrowserStreamRequest` | `src/AmazonBedrock/Requests/Sessions/UpdateBrowserStreamRequest.cs` |
| `BrowsersSessionsStreamsUpdateRequest` | `src/AmazonBedrock/Models/BrowsersSessionsStreamsUpdateRequest.cs` |
| `UpdateBrowserStreamResponse` | `src/AmazonBedrock/Models/UpdateBrowserStreamResponse.cs` |
| `UpdateBrowserStreamError` | `src/AmazonBedrock/Errors/UpdateBrowserStreamError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSession(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Returns**: `UpdateSessionResponse`
- **Error**: `ApiException<UpdateSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSessionRequest` | `src/AmazonBedrock/Requests/Sessions/UpdateSessionRequest.cs` |
| `SessionsRequestUpdateSession` | `src/AmazonBedrock/Models/SessionsRequestUpdateSession.cs` |
| `UpdateSessionResponse` | `src/AmazonBedrock/Models/UpdateSessionResponse.cs` |
| `UpdateSessionError` | `src/AmazonBedrock/Errors/UpdateSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

