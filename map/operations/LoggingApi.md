<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoggingApi — operations

Accessor: `client.LoggingApi` · Source: `src/AmazonBedrock/Api/LoggingApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteModelInvocationLoggingConfiguration

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteModelInvocationLoggingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteModelInvocationLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteModelInvocationLoggingConfigurationError` | `src/AmazonBedrock/Errors/DeleteModelInvocationLoggingConfigurationError.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetModelInvocationLoggingConfiguration

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetModelInvocationLoggingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetModelInvocationLoggingConfigurationResponse`
- **Error**: `ApiException<GetModelInvocationLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetModelInvocationLoggingConfigurationResponse` | `src/AmazonBedrock/Models/GetModelInvocationLoggingConfigurationResponse.cs` |
| `GetModelInvocationLoggingConfigurationError` | `src/AmazonBedrock/Errors/GetModelInvocationLoggingConfigurationError.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### PutModelInvocationLoggingConfiguration

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutModelInvocationLoggingConfiguration(PutModelInvocationLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<PutModelInvocationLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutModelInvocationLoggingConfigurationRequest` | `src/AmazonBedrock/Requests/LoggingApi/PutModelInvocationLoggingConfigurationRequest.cs` |
| `LoggingModelinvocationsRequest` | `src/AmazonBedrock/Models/LoggingModelinvocationsRequest.cs` |
| `PutModelInvocationLoggingConfigurationError` | `src/AmazonBedrock/Errors/PutModelInvocationLoggingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

