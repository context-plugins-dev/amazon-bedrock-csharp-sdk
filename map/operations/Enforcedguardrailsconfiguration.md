<!-- Generated file — do not edit; regenerated with the SDK. -->

# Enforcedguardrailsconfiguration — operations

Accessor: `client.Enforcedguardrailsconfiguration` · Source: `src/AmazonBedrock/Api/Enforcedguardrailsconfiguration.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteEnforcedGuardrailConfiguration

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnforcedGuardrailConfiguration(DeleteEnforcedGuardrailConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteEnforcedGuardrailConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnforcedGuardrailConfigurationRequest` | `src/AmazonBedrock/Requests/Enforcedguardrailsconfiguration/DeleteEnforcedGuardrailConfigurationRequest.cs` |
| `DeleteEnforcedGuardrailConfigurationError` | `src/AmazonBedrock/Errors/DeleteEnforcedGuardrailConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListEnforcedGuardrailsConfiguration

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEnforcedGuardrailsConfiguration(ListEnforcedGuardrailsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`
- **Returns**: `ListEnforcedGuardrailsConfigurationResponse`
- **Error**: `ApiException<ListEnforcedGuardrailsConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnforcedGuardrailsConfigurationRequest` | `src/AmazonBedrock/Requests/Enforcedguardrailsconfiguration/ListEnforcedGuardrailsConfigurationRequest.cs` |
| `ListEnforcedGuardrailsConfigurationResponse` | `src/AmazonBedrock/Models/ListEnforcedGuardrailsConfigurationResponse.cs` |
| `ListEnforcedGuardrailsConfigurationError` | `src/AmazonBedrock/Errors/ListEnforcedGuardrailsConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### PutEnforcedGuardrailConfiguration

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutEnforcedGuardrailConfiguration(PutEnforcedGuardrailConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutEnforcedGuardrailConfigurationResponse`
- **Error**: `ApiException<PutEnforcedGuardrailConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEnforcedGuardrailConfigurationRequest` | `src/AmazonBedrock/Requests/Enforcedguardrailsconfiguration/PutEnforcedGuardrailConfigurationRequest.cs` |
| `EnforcedGuardrailsConfigurationRequest` | `src/AmazonBedrock/Models/EnforcedGuardrailsConfigurationRequest.cs` |
| `PutEnforcedGuardrailConfigurationResponse` | `src/AmazonBedrock/Models/PutEnforcedGuardrailConfigurationResponse.cs` |
| `PutEnforcedGuardrailConfigurationError` | `src/AmazonBedrock/Errors/PutEnforcedGuardrailConfigurationError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

