<!-- Generated file — do not edit; regenerated with the SDK. -->

# Executions — operations

Accessor: `client.Executions` · Source: `src/AmazonBedrock/Api/Executions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetFlowExecution

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetFlowExecution(GetFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`, `FlowAliasIdentifier`, `ExecutionIdentifier`
- **Returns**: `GetFlowExecutionResponse`
- **Error**: `ApiException<GetFlowExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFlowExecutionRequest` | `src/AmazonBedrock/Requests/Executions/GetFlowExecutionRequest.cs` |
| `GetFlowExecutionResponse` | `src/AmazonBedrock/Models/GetFlowExecutionResponse.cs` |
| `GetFlowExecutionError` | `src/AmazonBedrock/Errors/GetFlowExecutionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### ListFlowExecutions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFlowExecutions(ListFlowExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`
- **Query params (wire ← C#)**: `flowAliasIdentifier` ← `FlowAliasIdentifier`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFlowExecutionsResponse`
- **Error**: `ApiException<ListFlowExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFlowExecutionsRequest` | `src/AmazonBedrock/Requests/Executions/ListFlowExecutionsRequest.cs` |
| `ListFlowExecutionsResponse` | `src/AmazonBedrock/Models/ListFlowExecutionsResponse.cs` |
| `ListFlowExecutionsError` | `src/AmazonBedrock/Errors/ListFlowExecutionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### StartFlowExecution

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartFlowExecution(StartFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`, `FlowAliasIdentifier`
- **Returns**: `StartFlowExecutionResponse`
- **Error**: `ApiException<StartFlowExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartFlowExecutionRequest` | `src/AmazonBedrock/Requests/Executions/StartFlowExecutionRequest.cs` |
| `FlowsAliasesExecutionsRequest` | `src/AmazonBedrock/Models/FlowsAliasesExecutionsRequest.cs` |
| `StartFlowExecutionResponse` | `src/AmazonBedrock/Models/StartFlowExecutionResponse.cs` |
| `StartFlowExecutionError` | `src/AmazonBedrock/Errors/StartFlowExecutionError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

