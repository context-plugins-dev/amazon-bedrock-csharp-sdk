<!-- Generated file — do not edit; regenerated with the SDK. -->

# Flows — operations

Accessor: `client.Flows` · Source: `src/AmazonBedrock/Api/Flows.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFlow

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateFlow(CreateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFlowResponse`
- **Error**: `ApiException<CreateFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFlowRequest` | `src/AmazonBedrock/Requests/Flows/CreateFlowRequest.cs` |
| `FlowsRequestCreateFlow` | `src/AmazonBedrock/Models/FlowsRequestCreateFlow.cs` |
| `CreateFlowResponse` | `src/AmazonBedrock/Models/CreateFlowResponse.cs` |
| `CreateFlowError` | `src/AmazonBedrock/Errors/CreateFlowError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteFlow

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFlow(DeleteFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`
- **Query params (wire ← C#)**: `skipResourceInUseCheck` ← `SkipResourceInUseCheck`
- **Returns**: `DeleteFlowResponse`
- **Error**: `ApiException<DeleteFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFlowRequest` | `src/AmazonBedrock/Requests/Flows/DeleteFlowRequest.cs` |
| `DeleteFlowResponse` | `src/AmazonBedrock/Models/DeleteFlowResponse.cs` |
| `DeleteFlowError` | `src/AmazonBedrock/Errors/DeleteFlowError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetFlow

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetFlow(GetFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`
- **Query params (wire ← C#)**: `includedData` ← `IncludedData`
- **Returns**: `GetFlowResponse`
- **Error**: `ApiException<GetFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFlowRequest` | `src/AmazonBedrock/Requests/Flows/GetFlowRequest.cs` |
| `IncludedData` | `src/AmazonBedrock/Models/Enums/IncludedData.cs` |
| `GetFlowResponse` | `src/AmazonBedrock/Models/GetFlowResponse.cs` |
| `GetFlowError` | `src/AmazonBedrock/Errors/GetFlowError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListFlows

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFlows(ListFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFlowsResponse`
- **Error**: `ApiException<ListFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFlowsRequest` | `src/AmazonBedrock/Requests/Flows/ListFlowsRequest.cs` |
| `ListFlowsResponse` | `src/AmazonBedrock/Models/ListFlowsResponse.cs` |
| `ListFlowsError` | `src/AmazonBedrock/Errors/ListFlowsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### PrepareFlow

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PrepareFlow(PrepareFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`
- **Returns**: `PrepareFlowResponse`
- **Error**: `ApiException<PrepareFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PrepareFlowRequest` | `src/AmazonBedrock/Requests/Flows/PrepareFlowRequest.cs` |
| `PrepareFlowResponse` | `src/AmazonBedrock/Models/PrepareFlowResponse.cs` |
| `PrepareFlowError` | `src/AmazonBedrock/Errors/PrepareFlowError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateFlow

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlow(UpdateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`
- **Returns**: `UpdateFlowResponse`
- **Error**: `ApiException<UpdateFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowRequest` | `src/AmazonBedrock/Requests/Flows/UpdateFlowRequest.cs` |
| `FlowsRequest` | `src/AmazonBedrock/Models/FlowsRequest.cs` |
| `UpdateFlowResponse` | `src/AmazonBedrock/Models/UpdateFlowResponse.cs` |
| `UpdateFlowError` | `src/AmazonBedrock/Errors/UpdateFlowError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ValidateFlowDefinition

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ValidateFlowDefinition(ValidateFlowDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ValidateFlowDefinitionResponse`
- **Error**: `ApiException<ValidateFlowDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateFlowDefinitionRequest` | `src/AmazonBedrock/Requests/Flows/ValidateFlowDefinitionRequest.cs` |
| `LoopFlowNodeConfiguration` | `src/AmazonBedrock/Models/LoopFlowNodeConfiguration.cs` |
| `ValidateFlowDefinitionResponse` | `src/AmazonBedrock/Models/ValidateFlowDefinitionResponse.cs` |
| `ValidateFlowDefinitionError` | `src/AmazonBedrock/Errors/ValidateFlowDefinitionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

