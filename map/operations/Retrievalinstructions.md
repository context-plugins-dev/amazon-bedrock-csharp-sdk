<!-- Generated file — do not edit; regenerated with the SDK. -->

# Retrievalinstructions — operations

Accessor: `client.Retrievalinstructions` · Source: `src/AmazonBedrock/Api/Retrievalinstructions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRetrievalInstruction

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRetrievalInstruction(CreateRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRetrievalInstructionResponse`
- **Error**: `ApiException<CreateRetrievalInstructionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRetrievalInstructionRequest` | `src/AmazonBedrock/Requests/Retrievalinstructions/CreateRetrievalInstructionRequest.cs` |
| `RetrievalinstructionsRequest` | `src/AmazonBedrock/Models/RetrievalinstructionsRequest.cs` |
| `CreateRetrievalInstructionResponse` | `src/AmazonBedrock/Models/CreateRetrievalInstructionResponse.cs` |
| `CreateRetrievalInstructionError` | `src/AmazonBedrock/Errors/CreateRetrievalInstructionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteRetrievalInstruction

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRetrievalInstruction(DeleteRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RetrievalInstructionId`
- **Query params (wire ← C#)**: `retrievalInstructionVersion` ← `RetrievalInstructionVersion`
- **Returns**: `DeleteRetrievalInstructionResponse`
- **Error**: `ApiException<DeleteRetrievalInstructionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRetrievalInstructionRequest` | `src/AmazonBedrock/Requests/Retrievalinstructions/DeleteRetrievalInstructionRequest.cs` |
| `DeleteRetrievalInstructionResponse` | `src/AmazonBedrock/Models/DeleteRetrievalInstructionResponse.cs` |
| `DeleteRetrievalInstructionError` | `src/AmazonBedrock/Errors/DeleteRetrievalInstructionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetRetrievalInstruction

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRetrievalInstruction(GetRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RetrievalInstructionId`
- **Query params (wire ← C#)**: `retrievalInstructionVersion` ← `RetrievalInstructionVersion`
- **Returns**: `GetRetrievalInstructionResponse`
- **Error**: `ApiException<GetRetrievalInstructionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRetrievalInstructionRequest` | `src/AmazonBedrock/Requests/Retrievalinstructions/GetRetrievalInstructionRequest.cs` |
| `GetRetrievalInstructionResponse` | `src/AmazonBedrock/Models/GetRetrievalInstructionResponse.cs` |
| `GetRetrievalInstructionError` | `src/AmazonBedrock/Errors/GetRetrievalInstructionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListRetrievalInstructions

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRetrievalInstructions(ListRetrievalInstructionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRetrievalInstructionsResponse`
- **Error**: `ApiException<ListRetrievalInstructionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRetrievalInstructionsRequest` | `src/AmazonBedrock/Requests/Retrievalinstructions/ListRetrievalInstructionsRequest.cs` |
| `StatusListRetrievalInstructions` | `src/AmazonBedrock/Models/Enums/StatusListRetrievalInstructions.cs` |
| `ListRetrievalInstructionsResponse` | `src/AmazonBedrock/Models/ListRetrievalInstructionsResponse.cs` |
| `ListRetrievalInstructionsError` | `src/AmazonBedrock/Errors/ListRetrievalInstructionsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateRetrievalInstruction

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRetrievalInstruction(UpdateRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RetrievalInstructionId`
- **Returns**: `UpdateRetrievalInstructionResponse`
- **Error**: `ApiException<UpdateRetrievalInstructionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRetrievalInstructionRequest` | `src/AmazonBedrock/Requests/Retrievalinstructions/UpdateRetrievalInstructionRequest.cs` |
| `RetrievalinstructionsRequestUpdateRetrievalInstruction` | `src/AmazonBedrock/Models/RetrievalinstructionsRequestUpdateRetrievalInstruction.cs` |
| `UpdateRetrievalInstructionResponse` | `src/AmazonBedrock/Models/UpdateRetrievalInstructionResponse.cs` |
| `UpdateRetrievalInstructionError` | `src/AmazonBedrock/Errors/UpdateRetrievalInstructionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

