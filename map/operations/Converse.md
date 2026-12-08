<!-- Generated file — do not edit; regenerated with the SDK. -->

# Converse — operations

Accessor: `client.Converse` · Source: `src/AmazonBedrock/Api/Converse.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ConverseInvoke

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ConverseInvoke(ConverseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Returns**: `ConverseResponse`
- **Error**: `ApiException<ConverseError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetModelTimeoutException([NotNullWhen(true)] out ModelTimeoutException? value)` [408] · `TryGetModelErrorException([NotNullWhen(true)] out ModelErrorException? value)` [424] · `TryGetModelNotReadyException([NotNullWhen(true)] out ModelNotReadyException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConverseRequest` | `src/AmazonBedrock/Requests/Converse/ConverseRequest.cs` |
| `ModelConverseRequest` | `src/AmazonBedrock/Models/ModelConverseRequest.cs` |
| `ConverseResponse` | `src/AmazonBedrock/Models/ConverseResponse.cs` |
| `ConverseError` | `src/AmazonBedrock/Errors/ConverseError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ModelTimeoutException` | `src/AmazonBedrock/Models/ModelTimeoutException.cs` |
| `ModelErrorException` | `src/AmazonBedrock/Models/ModelErrorException.cs` |
| `ModelNotReadyException` | `src/AmazonBedrock/Models/ModelNotReadyException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### ConverseStream

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ConverseStream(ConverseStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Returns**: `ConverseStreamResponse`
- **Error**: `ApiException<ConverseStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetModelTimeoutException([NotNullWhen(true)] out ModelTimeoutException? value)` [408] · `TryGetModelErrorException([NotNullWhen(true)] out ModelErrorException? value)` [424] · `TryGetModelNotReadyException([NotNullWhen(true)] out ModelNotReadyException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConverseStreamRequest` | `src/AmazonBedrock/Requests/Converse/ConverseStreamRequest.cs` |
| `ModelConverseStreamRequest` | `src/AmazonBedrock/Models/ModelConverseStreamRequest.cs` |
| `ConverseStreamResponse` | `src/AmazonBedrock/Models/ConverseStreamResponse.cs` |
| `ConverseStreamError` | `src/AmazonBedrock/Errors/ConverseStreamError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ModelTimeoutException` | `src/AmazonBedrock/Models/ModelTimeoutException.cs` |
| `ModelErrorException` | `src/AmazonBedrock/Models/ModelErrorException.cs` |
| `ModelNotReadyException` | `src/AmazonBedrock/Models/ModelNotReadyException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

