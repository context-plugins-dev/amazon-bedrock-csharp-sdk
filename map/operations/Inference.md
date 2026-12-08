<!-- Generated file — do not edit; regenerated with the SDK. -->

# Inference — operations

Accessor: `client.Inference` · Source: `src/AmazonBedrock/Api/Inference.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### InvokeModel

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeModel(InvokeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Returns**: `InvokeModelResponse`
- **Error**: `ApiException<InvokeModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetModelTimeoutException([NotNullWhen(true)] out ModelTimeoutException? value)` [408] · `TryGetModelErrorException([NotNullWhen(true)] out ModelErrorException? value)` [424] · `TryGetModelNotReadyException([NotNullWhen(true)] out ModelNotReadyException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeModelRequest` | `src/AmazonBedrock/Requests/Inference/InvokeModelRequest.cs` |
| `XAmznBedrockTrace` | `src/AmazonBedrock/Models/Enums/XAmznBedrockTrace.cs` |
| `XAmznBedrockPerformanceConfigLatency` | `src/AmazonBedrock/Models/Enums/XAmznBedrockPerformanceConfigLatency.cs` |
| `XAmznBedrockServiceTier` | `src/AmazonBedrock/Models/Enums/XAmznBedrockServiceTier.cs` |
| `InvokeModelResponse` | `src/AmazonBedrock/Models/InvokeModelResponse.cs` |
| `InvokeModelError` | `src/AmazonBedrock/Errors/InvokeModelError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ModelTimeoutException` | `src/AmazonBedrock/Models/ModelTimeoutException.cs` |
| `ModelErrorException` | `src/AmazonBedrock/Models/ModelErrorException.cs` |
| `ModelNotReadyException` | `src/AmazonBedrock/Models/ModelNotReadyException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### InvokeModelWithResponseStream

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeModelWithResponseStream(InvokeModelWithResponseStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Returns**: `InvokeModelWithResponseStreamResponse`
- **Error**: `ApiException<InvokeModelWithResponseStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetModelTimeoutException([NotNullWhen(true)] out ModelTimeoutException? value)` [408] · `TryGetModelErrorException([NotNullWhen(true)] out ModelErrorException? value)` [424] · `TryGetModelNotReadyException([NotNullWhen(true)] out ModelNotReadyException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeModelWithResponseStreamRequest` | `src/AmazonBedrock/Requests/Inference/InvokeModelWithResponseStreamRequest.cs` |
| `XAmznBedrockTrace` | `src/AmazonBedrock/Models/Enums/XAmznBedrockTrace.cs` |
| `XAmznBedrockPerformanceConfigLatency` | `src/AmazonBedrock/Models/Enums/XAmznBedrockPerformanceConfigLatency.cs` |
| `XAmznBedrockServiceTier` | `src/AmazonBedrock/Models/Enums/XAmznBedrockServiceTier.cs` |
| `InvokeModelWithResponseStreamResponse` | `src/AmazonBedrock/Models/InvokeModelWithResponseStreamResponse.cs` |
| `InvokeModelWithResponseStreamError` | `src/AmazonBedrock/Errors/InvokeModelWithResponseStreamError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ModelTimeoutException` | `src/AmazonBedrock/Models/ModelTimeoutException.cs` |
| `ModelErrorException` | `src/AmazonBedrock/Models/ModelErrorException.cs` |
| `ModelNotReadyException` | `src/AmazonBedrock/Models/ModelNotReadyException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

