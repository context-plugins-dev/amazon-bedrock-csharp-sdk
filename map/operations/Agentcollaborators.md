<!-- Generated file — do not edit; regenerated with the SDK. -->

# Agentcollaborators — operations

Accessor: `client.Agentcollaborators` · Source: `src/AmazonBedrock/Api/Agentcollaborators.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAgentCollaborator

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAgentCollaborator(AssociateAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`
- **Returns**: `AssociateAgentCollaboratorResponse`
- **Error**: `ApiException<AssociateAgentCollaboratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAgentCollaboratorRequest` | `src/AmazonBedrock/Requests/Agentcollaborators/AssociateAgentCollaboratorRequest.cs` |
| `AgentsAgentversionsAgentcollaboratorsRequest` | `src/AmazonBedrock/Models/AgentsAgentversionsAgentcollaboratorsRequest.cs` |
| `AssociateAgentCollaboratorResponse` | `src/AmazonBedrock/Models/AssociateAgentCollaboratorResponse.cs` |
| `AssociateAgentCollaboratorError` | `src/AmazonBedrock/Errors/AssociateAgentCollaboratorError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DisassociateAgentCollaborator

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAgentCollaborator(DisassociateAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`, `CollaboratorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisassociateAgentCollaboratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAgentCollaboratorRequest` | `src/AmazonBedrock/Requests/Agentcollaborators/DisassociateAgentCollaboratorRequest.cs` |
| `DisassociateAgentCollaboratorError` | `src/AmazonBedrock/Errors/DisassociateAgentCollaboratorError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAgentCollaborator

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAgentCollaborator(GetAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`, `CollaboratorId`
- **Returns**: `GetAgentCollaboratorResponse`
- **Error**: `ApiException<GetAgentCollaboratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentCollaboratorRequest` | `src/AmazonBedrock/Requests/Agentcollaborators/GetAgentCollaboratorRequest.cs` |
| `GetAgentCollaboratorResponse` | `src/AmazonBedrock/Models/GetAgentCollaboratorResponse.cs` |
| `GetAgentCollaboratorError` | `src/AmazonBedrock/Errors/GetAgentCollaboratorError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAgentCollaborators

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAgentCollaborators(ListAgentCollaboratorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`
- **Returns**: `ListAgentCollaboratorsResponse`
- **Error**: `ApiException<ListAgentCollaboratorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentCollaboratorsRequest` | `src/AmazonBedrock/Requests/Agentcollaborators/ListAgentCollaboratorsRequest.cs` |
| `AgentsAgentversionsAgentcollaboratorsRequestListAgentCollaborators` | `src/AmazonBedrock/Models/AgentsAgentversionsAgentcollaboratorsRequestListAgentCollaborators.cs` |
| `ListAgentCollaboratorsResponse` | `src/AmazonBedrock/Models/ListAgentCollaboratorsResponse.cs` |
| `ListAgentCollaboratorsError` | `src/AmazonBedrock/Errors/ListAgentCollaboratorsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateAgentCollaborator

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAgentCollaborator(UpdateAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentVersion`, `CollaboratorId`
- **Returns**: `UpdateAgentCollaboratorResponse`
- **Error**: `ApiException<UpdateAgentCollaboratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAgentCollaboratorRequest` | `src/AmazonBedrock/Requests/Agentcollaborators/UpdateAgentCollaboratorRequest.cs` |
| `AgentsAgentversionsAgentcollaboratorsCollaboratorIdRequest` | `src/AmazonBedrock/Models/AgentsAgentversionsAgentcollaboratorsCollaboratorIdRequest.cs` |
| `UpdateAgentCollaboratorResponse` | `src/AmazonBedrock/Models/UpdateAgentCollaboratorResponse.cs` |
| `UpdateAgentCollaboratorError` | `src/AmazonBedrock/Errors/UpdateAgentCollaboratorError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

