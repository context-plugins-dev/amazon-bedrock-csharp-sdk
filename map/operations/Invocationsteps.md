<!-- Generated file — do not edit; regenerated with the SDK. -->

# Invocationsteps — operations

Accessor: `client.Invocationsteps` · Source: `src/AmazonBedrock/Api/Invocationsteps.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetInvocationStep

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInvocationStep(GetInvocationStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvocationStepId`, `SessionIdentifier`
- **Returns**: `GetInvocationStepResponse`
- **Error**: `ApiException<GetInvocationStepError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInvocationStepRequest` | `src/AmazonBedrock/Requests/Invocationsteps/GetInvocationStepRequest.cs` |
| `SessionsInvocationStepsRequestGetInvocationStep` | `src/AmazonBedrock/Models/SessionsInvocationStepsRequestGetInvocationStep.cs` |
| `GetInvocationStepResponse` | `src/AmazonBedrock/Models/GetInvocationStepResponse.cs` |
| `GetInvocationStepError` | `src/AmazonBedrock/Errors/GetInvocationStepError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### ListInvocationSteps

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInvocationSteps(ListInvocationStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListInvocationStepsResponse`
- **Error**: `ApiException<ListInvocationStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvocationStepsRequest` | `src/AmazonBedrock/Requests/Invocationsteps/ListInvocationStepsRequest.cs` |
| `SessionsInvocationStepsRequestListInvocationSteps` | `src/AmazonBedrock/Models/SessionsInvocationStepsRequestListInvocationSteps.cs` |
| `ListInvocationStepsResponse` | `src/AmazonBedrock/Models/ListInvocationStepsResponse.cs` |
| `ListInvocationStepsError` | `src/AmazonBedrock/Errors/ListInvocationStepsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### PutInvocationStep

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutInvocationStep(PutInvocationStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Returns**: `PutInvocationStepResponse`
- **Error**: `ApiException<PutInvocationStepError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutInvocationStepRequest` | `src/AmazonBedrock/Requests/Invocationsteps/PutInvocationStepRequest.cs` |
| `SessionsInvocationStepsRequest` | `src/AmazonBedrock/Models/SessionsInvocationStepsRequest.cs` |
| `PutInvocationStepResponse` | `src/AmazonBedrock/Models/PutInvocationStepResponse.cs` |
| `PutInvocationStepError` | `src/AmazonBedrock/Errors/PutInvocationStepError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

