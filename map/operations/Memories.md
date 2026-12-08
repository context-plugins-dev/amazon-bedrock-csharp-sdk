<!-- Generated file — do not edit; regenerated with the SDK. -->

# Memories — operations

Accessor: `client.Memories` · Source: `src/AmazonBedrock/Api/Memories.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMemory

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateMemory(CreateMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateMemoryOutput`
- **Error**: `ApiException<CreateMemoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetBedrockAgentcoreControlThrottledException([NotNullWhen(true)] out BedrockAgentcoreControlThrottledException? value)` [429] · `TryGetBedrockAgentcoreControlServiceException([NotNullWhen(true)] out BedrockAgentcoreControlServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMemoryRequest` | `src/AmazonBedrock/Requests/Memories/CreateMemoryRequest.cs` |
| `MemoriesCreateRequest` | `src/AmazonBedrock/Models/MemoriesCreateRequest.cs` |
| `CreateMemoryOutput` | `src/AmazonBedrock/Models/CreateMemoryOutput.cs` |
| `CreateMemoryError` | `src/AmazonBedrock/Errors/CreateMemoryError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `BedrockAgentcoreControlThrottledException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlThrottledException.cs` |
| `BedrockAgentcoreControlServiceException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlServiceException.cs` |

### DeleteAgentMemory

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAgentMemory(DeleteAgentMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentAliasId`
- **Query params (wire ← C#)**: `memoryId` ← `MemoryId`, `sessionId` ← `SessionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAgentMemoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAgentMemoryRequest` | `src/AmazonBedrock/Requests/Memories/DeleteAgentMemoryRequest.cs` |
| `DeleteAgentMemoryError` | `src/AmazonBedrock/Errors/DeleteAgentMemoryError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### GetAgentMemory

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAgentMemory(GetAgentMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentAliasId`, `MemoryType`, `MemoryId`
- **Query params (wire ← C#)**: `memoryType` ← `MemoryType`, `memoryId` ← `MemoryId`, `nextToken` ← `NextToken`, `maxItems` ← `MaxItems`
- **Returns**: `GetAgentMemoryResponse`
- **Error**: `ApiException<GetAgentMemoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentMemoryRequest` | `src/AmazonBedrock/Requests/Memories/GetAgentMemoryRequest.cs` |
| `MemoryType` | `src/AmazonBedrock/Models/Enums/MemoryType.cs` |
| `GetAgentMemoryResponse` | `src/AmazonBedrock/Models/GetAgentMemoryResponse.cs` |
| `GetAgentMemoryError` | `src/AmazonBedrock/Errors/GetAgentMemoryError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### ListMemories

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListMemories(ListMemoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListMemoriesOutput`
- **Error**: `ApiException<ListMemoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetBedrockAgentcoreControlThrottledException([NotNullWhen(true)] out BedrockAgentcoreControlThrottledException? value)` [429] · `TryGetBedrockAgentcoreControlServiceException([NotNullWhen(true)] out BedrockAgentcoreControlServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMemoriesRequest` | `src/AmazonBedrock/Requests/Memories/ListMemoriesRequest.cs` |
| `MemoriesRequest` | `src/AmazonBedrock/Models/MemoriesRequest.cs` |
| `ListMemoriesOutput` | `src/AmazonBedrock/Models/ListMemoriesOutput.cs` |
| `ListMemoriesError` | `src/AmazonBedrock/Errors/ListMemoriesError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `BedrockAgentcoreControlThrottledException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlThrottledException.cs` |
| `BedrockAgentcoreControlServiceException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlServiceException.cs` |

