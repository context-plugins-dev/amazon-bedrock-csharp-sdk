<!-- Generated file — do not edit; regenerated with the SDK. -->

# Evaluations — operations

Accessor: `client.Evaluations` · Source: `src/AmazonBedrock/Api/Evaluations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteBatchEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBatchEvaluation(DeleteBatchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchEvaluationId`
- **Returns**: `DeleteBatchEvaluationResponse`
- **Error**: `ApiException<DeleteBatchEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBatchEvaluationRequest` | `src/AmazonBedrock/Requests/Evaluations/DeleteBatchEvaluationRequest.cs` |
| `DeleteBatchEvaluationResponse` | `src/AmazonBedrock/Models/DeleteBatchEvaluationResponse.cs` |
| `DeleteBatchEvaluationError` | `src/AmazonBedrock/Errors/DeleteBatchEvaluationError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### Evaluate

- **Auth**: `options.Sigv4`
- **Signature**: `Evaluate(EvaluateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EvaluatorId`
- **Returns**: `EvaluateResponse`
- **Error**: `ApiException<EvaluateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EvaluateRequest` | `src/AmazonBedrock/Requests/Evaluations/EvaluateRequest.cs` |
| `EvaluationsEvaluateRequest` | `src/AmazonBedrock/Models/EvaluationsEvaluateRequest.cs` |
| `EvaluateResponse` | `src/AmazonBedrock/Models/EvaluateResponse.cs` |
| `EvaluateError` | `src/AmazonBedrock/Errors/EvaluateError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetBatchEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `GetBatchEvaluation(GetBatchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchEvaluationId`
- **Returns**: `GetBatchEvaluationResponse`
- **Error**: `ApiException<GetBatchEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchEvaluationRequest` | `src/AmazonBedrock/Requests/Evaluations/GetBatchEvaluationRequest.cs` |
| `GetBatchEvaluationResponse` | `src/AmazonBedrock/Models/GetBatchEvaluationResponse.cs` |
| `GetBatchEvaluationError` | `src/AmazonBedrock/Errors/GetBatchEvaluationError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListBatchEvaluations

- **Auth**: `options.Sigv4`
- **Signature**: `ListBatchEvaluations(ListBatchEvaluationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListBatchEvaluationsResponse`
- **Error**: `ApiException<ListBatchEvaluationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBatchEvaluationsRequest` | `src/AmazonBedrock/Requests/Evaluations/ListBatchEvaluationsRequest.cs` |
| `ListBatchEvaluationsResponse` | `src/AmazonBedrock/Models/ListBatchEvaluationsResponse.cs` |
| `ListBatchEvaluationsError` | `src/AmazonBedrock/Errors/ListBatchEvaluationsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartBatchEvaluation

- **Auth**: `options.Sigv4`
- **Signature**: `StartBatchEvaluation(StartBatchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartBatchEvaluationResponse`
- **Error**: `ApiException<StartBatchEvaluationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBatchEvaluationRequest` | `src/AmazonBedrock/Requests/Evaluations/StartBatchEvaluationRequest.cs` |
| `EvaluationsBatchEvaluateRequest` | `src/AmazonBedrock/Models/EvaluationsBatchEvaluateRequest.cs` |
| `StartBatchEvaluationResponse` | `src/AmazonBedrock/Models/StartBatchEvaluationResponse.cs` |
| `StartBatchEvaluationError` | `src/AmazonBedrock/Errors/StartBatchEvaluationError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

