<!-- Generated file — do not edit; regenerated with the SDK. -->

# Prompts — operations

Accessor: `client.Prompts` · Source: `src/AmazonBedrock/Api/Prompts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePrompt

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePrompt(CreatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePromptResponse`
- **Error**: `ApiException<CreatePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePromptRequest` | `src/AmazonBedrock/Requests/Prompts/CreatePromptRequest.cs` |
| `PromptsRequest` | `src/AmazonBedrock/Models/PromptsRequest.cs` |
| `CreatePromptResponse` | `src/AmazonBedrock/Models/CreatePromptResponse.cs` |
| `CreatePromptError` | `src/AmazonBedrock/Errors/CreatePromptError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeletePrompt

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePrompt(DeletePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PromptIdentifier`
- **Query params (wire ← C#)**: `promptVersion` ← `PromptVersion`
- **Returns**: `DeletePromptResponse`
- **Error**: `ApiException<DeletePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePromptRequest` | `src/AmazonBedrock/Requests/Prompts/DeletePromptRequest.cs` |
| `DeletePromptResponse` | `src/AmazonBedrock/Models/DeletePromptResponse.cs` |
| `DeletePromptError` | `src/AmazonBedrock/Errors/DeletePromptError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPrompt

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPrompt(GetPromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PromptIdentifier`
- **Query params (wire ← C#)**: `promptVersion` ← `PromptVersion`, `includedData` ← `IncludedData`
- **Returns**: `GetPromptResponse`
- **Error**: `ApiException<GetPromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPromptRequest` | `src/AmazonBedrock/Requests/Prompts/GetPromptRequest.cs` |
| `IncludedData` | `src/AmazonBedrock/Models/Enums/IncludedData.cs` |
| `GetPromptResponse` | `src/AmazonBedrock/Models/GetPromptResponse.cs` |
| `GetPromptError` | `src/AmazonBedrock/Errors/GetPromptError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPrompts

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPrompts(ListPromptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `promptIdentifier` ← `PromptIdentifier`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPromptsResponse`
- **Error**: `ApiException<ListPromptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPromptsRequest` | `src/AmazonBedrock/Requests/Prompts/ListPromptsRequest.cs` |
| `ListPromptsResponse` | `src/AmazonBedrock/Models/ListPromptsResponse.cs` |
| `ListPromptsError` | `src/AmazonBedrock/Errors/ListPromptsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdatePrompt

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePrompt(UpdatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PromptIdentifier`
- **Returns**: `UpdatePromptResponse`
- **Error**: `ApiException<UpdatePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePromptRequest` | `src/AmazonBedrock/Requests/Prompts/UpdatePromptRequest.cs` |
| `PromptsRequestUpdatePrompt` | `src/AmazonBedrock/Models/PromptsRequestUpdatePrompt.cs` |
| `UpdatePromptResponse` | `src/AmazonBedrock/Models/UpdatePromptResponse.cs` |
| `UpdatePromptError` | `src/AmazonBedrock/Errors/UpdatePromptError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

