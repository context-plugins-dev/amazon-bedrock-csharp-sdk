<!-- Generated file — do not edit; regenerated with the SDK. -->

# Invocations — operations

Accessor: `client.Invocations` · Source: `src/AmazonBedrock/Api/Invocations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInvocation

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateInvocation(CreateInvocationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Returns**: `CreateInvocationResponse`
- **Error**: `ApiException<CreateInvocationError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInvocationRequest` | `src/AmazonBedrock/Requests/Invocations/CreateInvocationRequest.cs` |
| `SessionsInvocationsRequest` | `src/AmazonBedrock/Models/SessionsInvocationsRequest.cs` |
| `CreateInvocationResponse` | `src/AmazonBedrock/Models/CreateInvocationResponse.cs` |
| `CreateInvocationError` | `src/AmazonBedrock/Errors/CreateInvocationError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### GetAgentCard

- **Auth**: `options.Sigv4`
- **Signature**: `GetAgentCard(GetAgentCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeArn`
- **Query params (wire ← C#)**: `qualifier` ← `Qualifier`
- **Returns**: `GetAgentCardResponse`
- **Error**: `ApiException<GetAgentCardError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRetryableConflictException([NotNullWhen(true)] out RetryableConflictException? value)` [409] · `TryGetRuntimeClientError([NotNullWhen(true)] out RuntimeClientError? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentCardRequest` | `src/AmazonBedrock/Requests/Invocations/GetAgentCardRequest.cs` |
| `GetAgentCardResponse` | `src/AmazonBedrock/Models/GetAgentCardResponse.cs` |
| `GetAgentCardError` | `src/AmazonBedrock/Errors/GetAgentCardError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `RetryableConflictException` | `src/AmazonBedrock/Models/RetryableConflictException.cs` |
| `RuntimeClientError` | `src/AmazonBedrock/Models/RuntimeClientError.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### InvokeAgentRuntime

- **Auth**: `options.Sigv4`
- **Signature**: `InvokeAgentRuntime(InvokeAgentRuntimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeArn`
- **Query params (wire ← C#)**: `qualifier` ← `Qualifier`, `accountId` ← `AccountId`
- **Returns**: `InvokeAgentRuntimeResponse`
- **Error**: `ApiException<InvokeAgentRuntimeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRetryableConflictException([NotNullWhen(true)] out RetryableConflictException? value)` [409] · `TryGetRuntimeClientError([NotNullWhen(true)] out RuntimeClientError? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeAgentRuntimeRequest` | `src/AmazonBedrock/Requests/Invocations/InvokeAgentRuntimeRequest.cs` |
| `InvokeAgentRuntimeResponse` | `src/AmazonBedrock/Models/InvokeAgentRuntimeResponse.cs` |
| `InvokeAgentRuntimeError` | `src/AmazonBedrock/Errors/InvokeAgentRuntimeError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `RetryableConflictException` | `src/AmazonBedrock/Models/RetryableConflictException.cs` |
| `RuntimeClientError` | `src/AmazonBedrock/Models/RuntimeClientError.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListInvocations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInvocations(ListInvocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListInvocationsResponse`
- **Error**: `ApiException<ListInvocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvocationsRequest` | `src/AmazonBedrock/Requests/Invocations/ListInvocationsRequest.cs` |
| `ListInvocationsResponse` | `src/AmazonBedrock/Models/ListInvocationsResponse.cs` |
| `ListInvocationsError` | `src/AmazonBedrock/Errors/ListInvocationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

