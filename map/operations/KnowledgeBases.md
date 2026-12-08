<!-- Generated file — do not edit; regenerated with the SDK. -->

# KnowledgeBases — operations

Accessor: `client.KnowledgeBases` · Source: `src/AmazonBedrock/Api/KnowledgeBases.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAgentKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAgentKnowledgeBase(AssociateAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`
- **Returns**: `AssociateAgentKnowledgeBaseResponse`
- **Error**: `ApiException<AssociateAgentKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAgentKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/AssociateAgentKnowledgeBaseRequest.cs` |
| `AgentsAgentversionsKnowledgebasesRequest` | `src/AmazonBedrock/Models/AgentsAgentversionsKnowledgebasesRequest.cs` |
| `AssociateAgentKnowledgeBaseResponse` | `src/AmazonBedrock/Models/AssociateAgentKnowledgeBaseResponse.cs` |
| `AssociateAgentKnowledgeBaseError` | `src/AmazonBedrock/Errors/AssociateAgentKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateKnowledgeBase(CreateKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateKnowledgeBaseResponse`
- **Error**: `ApiException<CreateKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/CreateKnowledgeBaseRequest.cs` |
| `KnowledgebasesRequest` | `src/AmazonBedrock/Models/KnowledgebasesRequest.cs` |
| `CreateKnowledgeBaseResponse` | `src/AmazonBedrock/Models/CreateKnowledgeBaseResponse.cs` |
| `CreateKnowledgeBaseError` | `src/AmazonBedrock/Errors/CreateKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteKnowledgeBase(DeleteKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`
- **Returns**: `DeleteKnowledgeBaseResponse`
- **Error**: `ApiException<DeleteKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/DeleteKnowledgeBaseRequest.cs` |
| `DeleteKnowledgeBaseResponse` | `src/AmazonBedrock/Models/DeleteKnowledgeBaseResponse.cs` |
| `DeleteKnowledgeBaseError` | `src/AmazonBedrock/Errors/DeleteKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DisassociateAgentKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAgentKnowledgeBase(DisassociateAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`, `KnowledgeBaseId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisassociateAgentKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAgentKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/DisassociateAgentKnowledgeBaseRequest.cs` |
| `DisassociateAgentKnowledgeBaseError` | `src/AmazonBedrock/Errors/DisassociateAgentKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAgentKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAgentKnowledgeBase(GetAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`, `KnowledgeBaseId`
- **Returns**: `GetAgentKnowledgeBaseResponse`
- **Error**: `ApiException<GetAgentKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/GetAgentKnowledgeBaseRequest.cs` |
| `GetAgentKnowledgeBaseResponse` | `src/AmazonBedrock/Models/GetAgentKnowledgeBaseResponse.cs` |
| `GetAgentKnowledgeBaseError` | `src/AmazonBedrock/Errors/GetAgentKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetKnowledgeBase(GetKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`
- **Returns**: `GetKnowledgeBaseResponse`
- **Error**: `ApiException<GetKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/GetKnowledgeBaseRequest.cs` |
| `GetKnowledgeBaseResponse` | `src/AmazonBedrock/Models/GetKnowledgeBaseResponse.cs` |
| `GetKnowledgeBaseError` | `src/AmazonBedrock/Errors/GetKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAgentKnowledgeBases

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAgentKnowledgeBases(ListAgentKnowledgeBasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`
- **Returns**: `ListAgentKnowledgeBasesResponse`
- **Error**: `ApiException<ListAgentKnowledgeBasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentKnowledgeBasesRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/ListAgentKnowledgeBasesRequest.cs` |
| `AgentsAgentversionsKnowledgebasesRequestListAgentKnowledgeBases` | `src/AmazonBedrock/Models/AgentsAgentversionsKnowledgebasesRequestListAgentKnowledgeBases.cs` |
| `ListAgentKnowledgeBasesResponse` | `src/AmazonBedrock/Models/ListAgentKnowledgeBasesResponse.cs` |
| `ListAgentKnowledgeBasesError` | `src/AmazonBedrock/Errors/ListAgentKnowledgeBasesError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListKnowledgeBases

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListKnowledgeBases(ListKnowledgeBasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListKnowledgeBasesResponse`
- **Error**: `ApiException<ListKnowledgeBasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListKnowledgeBasesRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/ListKnowledgeBasesRequest.cs` |
| `KnowledgebasesRequestListKnowledgeBases` | `src/AmazonBedrock/Models/KnowledgebasesRequestListKnowledgeBases.cs` |
| `ListKnowledgeBasesResponse` | `src/AmazonBedrock/Models/ListKnowledgeBasesResponse.cs` |
| `ListKnowledgeBasesError` | `src/AmazonBedrock/Errors/ListKnowledgeBasesError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateAgentKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAgentKnowledgeBase(UpdateAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`, `KnowledgeBaseId`
- **Returns**: `UpdateAgentKnowledgeBaseResponse`
- **Error**: `ApiException<UpdateAgentKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAgentKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/UpdateAgentKnowledgeBaseRequest.cs` |
| `AgentsAgentversionsKnowledgebasesKnowledgeBaseIdRequest` | `src/AmazonBedrock/Models/AgentsAgentversionsKnowledgebasesKnowledgeBaseIdRequest.cs` |
| `UpdateAgentKnowledgeBaseResponse` | `src/AmazonBedrock/Models/UpdateAgentKnowledgeBaseResponse.cs` |
| `UpdateAgentKnowledgeBaseError` | `src/AmazonBedrock/Errors/UpdateAgentKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateKnowledgeBase

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateKnowledgeBase(UpdateKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`
- **Returns**: `UpdateKnowledgeBaseResponse`
- **Error**: `ApiException<UpdateKnowledgeBaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateKnowledgeBaseRequest` | `src/AmazonBedrock/Requests/KnowledgeBases/UpdateKnowledgeBaseRequest.cs` |
| `KnowledgebasesRequestUpdateKnowledgeBase` | `src/AmazonBedrock/Models/KnowledgebasesRequestUpdateKnowledgeBase.cs` |
| `UpdateKnowledgeBaseResponse` | `src/AmazonBedrock/Models/UpdateKnowledgeBaseResponse.cs` |
| `UpdateKnowledgeBaseError` | `src/AmazonBedrock/Errors/UpdateKnowledgeBaseError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

