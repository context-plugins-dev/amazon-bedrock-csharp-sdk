<!-- Generated file — do not edit; regenerated with the SDK. -->

# Identities — operations

Accessor: `client.Identities` · Source: `src/AmazonBedrock/Api/Identities.cs` · 35 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompleteResourceTokenAuth

- **Auth**: `options.Sigv4`
- **Signature**: `CompleteResourceTokenAuth(CompleteResourceTokenAuthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CompleteResourceTokenAuthError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteResourceTokenAuthRequest` | `src/AmazonBedrock/Requests/Identities/CompleteResourceTokenAuthRequest.cs` |
| `IdentitiesCompleteResourceTokenAuthRequest` | `src/AmazonBedrock/Models/IdentitiesCompleteResourceTokenAuthRequest.cs` |
| `CompleteResourceTokenAuthError` | `src/AmazonBedrock/Errors/CompleteResourceTokenAuthError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateApiKeyCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateApiKeyCredentialProvider(CreateApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateApiKeyCredentialProviderResponse`
- **Error**: `ApiException<CreateApiKeyCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/CreateApiKeyCredentialProviderRequest.cs` |
| `IdentitiesCreateApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesCreateApiKeyCredentialProviderRequest.cs` |
| `CreateApiKeyCredentialProviderResponse` | `src/AmazonBedrock/Models/CreateApiKeyCredentialProviderResponse.cs` |
| `CreateApiKeyCredentialProviderError` | `src/AmazonBedrock/Errors/CreateApiKeyCredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateConsentPortal

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateConsentPortal(CreateConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConsentPortalResponse`
- **Error**: `ApiException<CreateConsentPortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConsentPortalRequest` | `src/AmazonBedrock/Requests/Identities/CreateConsentPortalRequest.cs` |
| `IdentitiesCreateConsentPortalRequest` | `src/AmazonBedrock/Models/IdentitiesCreateConsentPortalRequest.cs` |
| `CreateConsentPortalResponse` | `src/AmazonBedrock/Models/CreateConsentPortalResponse.cs` |
| `CreateConsentPortalError` | `src/AmazonBedrock/Errors/CreateConsentPortalError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateOauth2CredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateOauth2CredentialProvider(CreateOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateOauth2CredentialProviderResponse`
- **Error**: `ApiException<CreateOauth2CredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOauth2CredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/CreateOauth2CredentialProviderRequest.cs` |
| `IdentitiesCreateOauth2CredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesCreateOauth2CredentialProviderRequest.cs` |
| `CreateOauth2CredentialProviderResponse` | `src/AmazonBedrock/Models/CreateOauth2CredentialProviderResponse.cs` |
| `CreateOauth2CredentialProviderError` | `src/AmazonBedrock/Errors/CreateOauth2CredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreatePaymentCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePaymentCredentialProvider(CreatePaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePaymentCredentialProviderResponse`
- **Error**: `ApiException<CreatePaymentCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/CreatePaymentCredentialProviderRequest.cs` |
| `IdentitiesCreatePaymentCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesCreatePaymentCredentialProviderRequest.cs` |
| `CreatePaymentCredentialProviderResponse` | `src/AmazonBedrock/Models/CreatePaymentCredentialProviderResponse.cs` |
| `CreatePaymentCredentialProviderError` | `src/AmazonBedrock/Errors/CreatePaymentCredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateWorkloadIdentity

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateWorkloadIdentity(CreateWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateWorkloadIdentityResponse`
- **Error**: `ApiException<CreateWorkloadIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkloadIdentityRequest` | `src/AmazonBedrock/Requests/Identities/CreateWorkloadIdentityRequest.cs` |
| `IdentitiesCreateWorkloadIdentityRequest` | `src/AmazonBedrock/Models/IdentitiesCreateWorkloadIdentityRequest.cs` |
| `CreateWorkloadIdentityResponse` | `src/AmazonBedrock/Models/CreateWorkloadIdentityResponse.cs` |
| `CreateWorkloadIdentityError` | `src/AmazonBedrock/Errors/CreateWorkloadIdentityError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteApiKeyCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApiKeyCredentialProvider(DeleteApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteApiKeyCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/DeleteApiKeyCredentialProviderRequest.cs` |
| `IdentitiesDeleteApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesDeleteApiKeyCredentialProviderRequest.cs` |
| `DeleteApiKeyCredentialProviderError` | `src/AmazonBedrock/Errors/DeleteApiKeyCredentialProviderError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteConsentPortal

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConsentPortal(DeleteConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteConsentPortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConsentPortalRequest` | `src/AmazonBedrock/Requests/Identities/DeleteConsentPortalRequest.cs` |
| `IdentitiesDeleteConsentPortalRequest` | `src/AmazonBedrock/Models/IdentitiesDeleteConsentPortalRequest.cs` |
| `DeleteConsentPortalError` | `src/AmazonBedrock/Errors/DeleteConsentPortalError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteOauth2CredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOauth2CredentialProvider(DeleteOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteOauth2CredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOauth2CredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/DeleteOauth2CredentialProviderRequest.cs` |
| `IdentitiesDeleteOauth2CredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesDeleteOauth2CredentialProviderRequest.cs` |
| `DeleteOauth2CredentialProviderError` | `src/AmazonBedrock/Errors/DeleteOauth2CredentialProviderError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeletePaymentCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePaymentCredentialProvider(DeletePaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeletePaymentCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePaymentCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/DeletePaymentCredentialProviderRequest.cs` |
| `IdentitiesDeletePaymentCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesDeletePaymentCredentialProviderRequest.cs` |
| `DeletePaymentCredentialProviderError` | `src/AmazonBedrock/Errors/DeletePaymentCredentialProviderError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteWorkloadIdentity

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkloadIdentity(DeleteWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteWorkloadIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkloadIdentityRequest` | `src/AmazonBedrock/Requests/Identities/DeleteWorkloadIdentityRequest.cs` |
| `IdentitiesDeleteWorkloadIdentityRequest` | `src/AmazonBedrock/Models/IdentitiesDeleteWorkloadIdentityRequest.cs` |
| `DeleteWorkloadIdentityError` | `src/AmazonBedrock/Errors/DeleteWorkloadIdentityError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetApiKeyCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetApiKeyCredentialProvider(GetApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetApiKeyCredentialProviderResponse`
- **Error**: `ApiException<GetApiKeyCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/GetApiKeyCredentialProviderRequest.cs` |
| `IdentitiesGetApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesGetApiKeyCredentialProviderRequest.cs` |
| `GetApiKeyCredentialProviderResponse` | `src/AmazonBedrock/Models/GetApiKeyCredentialProviderResponse.cs` |
| `GetApiKeyCredentialProviderError` | `src/AmazonBedrock/Errors/GetApiKeyCredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetConsentPortal

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetConsentPortal(GetConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetConsentPortalResponse`
- **Error**: `ApiException<GetConsentPortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConsentPortalRequest` | `src/AmazonBedrock/Requests/Identities/GetConsentPortalRequest.cs` |
| `IdentitiesGetConsentPortalRequest` | `src/AmazonBedrock/Models/IdentitiesGetConsentPortalRequest.cs` |
| `GetConsentPortalResponse` | `src/AmazonBedrock/Models/GetConsentPortalResponse.cs` |
| `GetConsentPortalError` | `src/AmazonBedrock/Errors/GetConsentPortalError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetOauth2CredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetOauth2CredentialProvider(GetOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetOauth2CredentialProviderResponse`
- **Error**: `ApiException<GetOauth2CredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOauth2CredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/GetOauth2CredentialProviderRequest.cs` |
| `IdentitiesGetOauth2CredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesGetOauth2CredentialProviderRequest.cs` |
| `GetOauth2CredentialProviderResponse` | `src/AmazonBedrock/Models/GetOauth2CredentialProviderResponse.cs` |
| `GetOauth2CredentialProviderError` | `src/AmazonBedrock/Errors/GetOauth2CredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPaymentCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPaymentCredentialProvider(GetPaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPaymentCredentialProviderResponse`
- **Error**: `ApiException<GetPaymentCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/GetPaymentCredentialProviderRequest.cs` |
| `IdentitiesGetPaymentCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesGetPaymentCredentialProviderRequest.cs` |
| `GetPaymentCredentialProviderResponse` | `src/AmazonBedrock/Models/GetPaymentCredentialProviderResponse.cs` |
| `GetPaymentCredentialProviderError` | `src/AmazonBedrock/Errors/GetPaymentCredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetResourceApiKey

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceApiKey(GetResourceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetResourceApiKeyResponse`
- **Error**: `ApiException<GetResourceApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceApiKeyRequest` | `src/AmazonBedrock/Requests/Identities/GetResourceApiKeyRequest.cs` |
| `IdentitiesApiKeyRequest` | `src/AmazonBedrock/Models/IdentitiesApiKeyRequest.cs` |
| `GetResourceApiKeyResponse` | `src/AmazonBedrock/Models/GetResourceApiKeyResponse.cs` |
| `GetResourceApiKeyError` | `src/AmazonBedrock/Errors/GetResourceApiKeyError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetResourceOauth2Token

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceOauth2Token(GetResourceOauth2TokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetResourceOauth2TokenResponse`
- **Error**: `ApiException<GetResourceOauth2TokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceOauth2TokenRequest` | `src/AmazonBedrock/Requests/Identities/GetResourceOauth2TokenRequest.cs` |
| `IdentitiesOauth2TokenRequest` | `src/AmazonBedrock/Models/IdentitiesOauth2TokenRequest.cs` |
| `GetResourceOauth2TokenResponse` | `src/AmazonBedrock/Models/GetResourceOauth2TokenResponse.cs` |
| `GetResourceOauth2TokenError` | `src/AmazonBedrock/Errors/GetResourceOauth2TokenError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetResourcePaymentToken

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePaymentToken(GetResourcePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetResourcePaymentTokenResponse`
- **Error**: `ApiException<GetResourcePaymentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePaymentTokenRequest` | `src/AmazonBedrock/Requests/Identities/GetResourcePaymentTokenRequest.cs` |
| `IdentitiesPaymentTokenRequest` | `src/AmazonBedrock/Models/IdentitiesPaymentTokenRequest.cs` |
| `GetResourcePaymentTokenResponse` | `src/AmazonBedrock/Models/GetResourcePaymentTokenResponse.cs` |
| `GetResourcePaymentTokenError` | `src/AmazonBedrock/Errors/GetResourcePaymentTokenError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetTokenVault

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTokenVault(GetTokenVaultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTokenVaultResponse`
- **Error**: `ApiException<GetTokenVaultError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTokenVaultRequest` | `src/AmazonBedrock/Requests/Identities/GetTokenVaultRequest.cs` |
| `IdentitiesGetTokenVaultRequest` | `src/AmazonBedrock/Models/IdentitiesGetTokenVaultRequest.cs` |
| `GetTokenVaultResponse` | `src/AmazonBedrock/Models/GetTokenVaultResponse.cs` |
| `GetTokenVaultError` | `src/AmazonBedrock/Errors/GetTokenVaultError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetWorkloadAccessToken

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkloadAccessToken(GetWorkloadAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetWorkloadAccessTokenResponse`
- **Error**: `ApiException<GetWorkloadAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkloadAccessTokenRequest` | `src/AmazonBedrock/Requests/Identities/GetWorkloadAccessTokenRequest.cs` |
| `IdentitiesGetWorkloadAccessTokenRequest` | `src/AmazonBedrock/Models/IdentitiesGetWorkloadAccessTokenRequest.cs` |
| `GetWorkloadAccessTokenResponse` | `src/AmazonBedrock/Models/GetWorkloadAccessTokenResponse.cs` |
| `GetWorkloadAccessTokenError` | `src/AmazonBedrock/Errors/GetWorkloadAccessTokenError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetWorkloadAccessTokenForJwt

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkloadAccessTokenForJwt(GetWorkloadAccessTokenForJwtRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetWorkloadAccessTokenForJwtResponse`
- **Error**: `ApiException<GetWorkloadAccessTokenForJwtError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkloadAccessTokenForJwtRequest` | `src/AmazonBedrock/Requests/Identities/GetWorkloadAccessTokenForJwtRequest.cs` |
| `IdentitiesGetWorkloadAccessTokenForJwtRequest` | `src/AmazonBedrock/Models/IdentitiesGetWorkloadAccessTokenForJwtRequest.cs` |
| `GetWorkloadAccessTokenForJwtResponse` | `src/AmazonBedrock/Models/GetWorkloadAccessTokenForJwtResponse.cs` |
| `GetWorkloadAccessTokenForJwtError` | `src/AmazonBedrock/Errors/GetWorkloadAccessTokenForJwtError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetWorkloadAccessTokenForUserId

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkloadAccessTokenForUserId(GetWorkloadAccessTokenForUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetWorkloadAccessTokenForUserIdResponse`
- **Error**: `ApiException<GetWorkloadAccessTokenForUserIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkloadAccessTokenForUserIdRequest` | `src/AmazonBedrock/Requests/Identities/GetWorkloadAccessTokenForUserIdRequest.cs` |
| `IdentitiesGetWorkloadAccessTokenForUserIdRequest` | `src/AmazonBedrock/Models/IdentitiesGetWorkloadAccessTokenForUserIdRequest.cs` |
| `GetWorkloadAccessTokenForUserIdResponse` | `src/AmazonBedrock/Models/GetWorkloadAccessTokenForUserIdResponse.cs` |
| `GetWorkloadAccessTokenForUserIdError` | `src/AmazonBedrock/Errors/GetWorkloadAccessTokenForUserIdError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetWorkloadIdentity

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkloadIdentity(GetWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetWorkloadIdentityResponse`
- **Error**: `ApiException<GetWorkloadIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkloadIdentityRequest` | `src/AmazonBedrock/Requests/Identities/GetWorkloadIdentityRequest.cs` |
| `IdentitiesGetWorkloadIdentityRequest` | `src/AmazonBedrock/Models/IdentitiesGetWorkloadIdentityRequest.cs` |
| `GetWorkloadIdentityResponse` | `src/AmazonBedrock/Models/GetWorkloadIdentityResponse.cs` |
| `GetWorkloadIdentityError` | `src/AmazonBedrock/Errors/GetWorkloadIdentityError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListApiKeyCredentialProviders

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListApiKeyCredentialProviders(ListApiKeyCredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListApiKeyCredentialProvidersResponse`
- **Error**: `ApiException<ListApiKeyCredentialProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApiKeyCredentialProvidersRequest` | `src/AmazonBedrock/Requests/Identities/ListApiKeyCredentialProvidersRequest.cs` |
| `IdentitiesListApiKeyCredentialProvidersRequest` | `src/AmazonBedrock/Models/IdentitiesListApiKeyCredentialProvidersRequest.cs` |
| `ListApiKeyCredentialProvidersResponse` | `src/AmazonBedrock/Models/ListApiKeyCredentialProvidersResponse.cs` |
| `ListApiKeyCredentialProvidersError` | `src/AmazonBedrock/Errors/ListApiKeyCredentialProvidersError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListConsentPortals

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListConsentPortals(ListConsentPortalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListConsentPortalsResponse`
- **Error**: `ApiException<ListConsentPortalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConsentPortalsRequest` | `src/AmazonBedrock/Requests/Identities/ListConsentPortalsRequest.cs` |
| `IdentitiesListConsentPortalsRequest` | `src/AmazonBedrock/Models/IdentitiesListConsentPortalsRequest.cs` |
| `ListConsentPortalsResponse` | `src/AmazonBedrock/Models/ListConsentPortalsResponse.cs` |
| `ListConsentPortalsError` | `src/AmazonBedrock/Errors/ListConsentPortalsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListOauth2CredentialProviders

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListOauth2CredentialProviders(ListOauth2CredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListOauth2CredentialProvidersResponse`
- **Error**: `ApiException<ListOauth2CredentialProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOauth2CredentialProvidersRequest` | `src/AmazonBedrock/Requests/Identities/ListOauth2CredentialProvidersRequest.cs` |
| `IdentitiesListOauth2CredentialProvidersRequest` | `src/AmazonBedrock/Models/IdentitiesListOauth2CredentialProvidersRequest.cs` |
| `ListOauth2CredentialProvidersResponse` | `src/AmazonBedrock/Models/ListOauth2CredentialProvidersResponse.cs` |
| `ListOauth2CredentialProvidersError` | `src/AmazonBedrock/Errors/ListOauth2CredentialProvidersError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPaymentCredentialProviders

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPaymentCredentialProviders(ListPaymentCredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPaymentCredentialProvidersResponse`
- **Error**: `ApiException<ListPaymentCredentialProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentCredentialProvidersRequest` | `src/AmazonBedrock/Requests/Identities/ListPaymentCredentialProvidersRequest.cs` |
| `IdentitiesListPaymentCredentialProvidersRequest` | `src/AmazonBedrock/Models/IdentitiesListPaymentCredentialProvidersRequest.cs` |
| `ListPaymentCredentialProvidersResponse` | `src/AmazonBedrock/Models/ListPaymentCredentialProvidersResponse.cs` |
| `ListPaymentCredentialProvidersError` | `src/AmazonBedrock/Errors/ListPaymentCredentialProvidersError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListWorkloadIdentities

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkloadIdentities(ListWorkloadIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListWorkloadIdentitiesResponse`
- **Error**: `ApiException<ListWorkloadIdentitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkloadIdentitiesRequest` | `src/AmazonBedrock/Requests/Identities/ListWorkloadIdentitiesRequest.cs` |
| `IdentitiesListWorkloadIdentitiesRequest` | `src/AmazonBedrock/Models/IdentitiesListWorkloadIdentitiesRequest.cs` |
| `ListWorkloadIdentitiesResponse` | `src/AmazonBedrock/Models/ListWorkloadIdentitiesResponse.cs` |
| `ListWorkloadIdentitiesError` | `src/AmazonBedrock/Errors/ListWorkloadIdentitiesError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ResetTokenVaultKeyMaterial

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ResetTokenVaultKeyMaterial(ResetTokenVaultKeyMaterialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResetTokenVaultKeyMaterialResponse`
- **Error**: `ApiException<ResetTokenVaultKeyMaterialError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetTokenVaultKeyMaterialRequest` | `src/AmazonBedrock/Requests/Identities/ResetTokenVaultKeyMaterialRequest.cs` |
| `IdentitiesResetTokenVaultKeyMaterialRequest` | `src/AmazonBedrock/Models/IdentitiesResetTokenVaultKeyMaterialRequest.cs` |
| `ResetTokenVaultKeyMaterialResponse` | `src/AmazonBedrock/Models/ResetTokenVaultKeyMaterialResponse.cs` |
| `ResetTokenVaultKeyMaterialError` | `src/AmazonBedrock/Errors/ResetTokenVaultKeyMaterialError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### SetTokenVaultCmk

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetTokenVaultCmk(SetTokenVaultCmkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SetTokenVaultCmkResponse`
- **Error**: `ApiException<SetTokenVaultCmkError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetTokenVaultCmkRequest` | `src/AmazonBedrock/Requests/Identities/SetTokenVaultCmkRequest.cs` |
| `IdentitiesSetTokenVaultCmkRequest` | `src/AmazonBedrock/Models/IdentitiesSetTokenVaultCmkRequest.cs` |
| `SetTokenVaultCmkResponse` | `src/AmazonBedrock/Models/SetTokenVaultCmkResponse.cs` |
| `SetTokenVaultCmkError` | `src/AmazonBedrock/Errors/SetTokenVaultCmkError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConcurrentModificationException` | `src/AmazonBedrock/Models/ConcurrentModificationException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateApiKeyCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApiKeyCredentialProvider(UpdateApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateApiKeyCredentialProviderResponse`
- **Error**: `ApiException<UpdateApiKeyCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/UpdateApiKeyCredentialProviderRequest.cs` |
| `IdentitiesUpdateApiKeyCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesUpdateApiKeyCredentialProviderRequest.cs` |
| `UpdateApiKeyCredentialProviderResponse` | `src/AmazonBedrock/Models/UpdateApiKeyCredentialProviderResponse.cs` |
| `UpdateApiKeyCredentialProviderError` | `src/AmazonBedrock/Errors/UpdateApiKeyCredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateConsentPortal

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConsentPortal(UpdateConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateConsentPortalResponse`
- **Error**: `ApiException<UpdateConsentPortalError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConsentPortalRequest` | `src/AmazonBedrock/Requests/Identities/UpdateConsentPortalRequest.cs` |
| `IdentitiesUpdateConsentPortalRequest` | `src/AmazonBedrock/Models/IdentitiesUpdateConsentPortalRequest.cs` |
| `UpdateConsentPortalResponse` | `src/AmazonBedrock/Models/UpdateConsentPortalResponse.cs` |
| `UpdateConsentPortalError` | `src/AmazonBedrock/Errors/UpdateConsentPortalError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateOauth2CredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOauth2CredentialProvider(UpdateOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateOauth2CredentialProviderResponse`
- **Error**: `ApiException<UpdateOauth2CredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOauth2CredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/UpdateOauth2CredentialProviderRequest.cs` |
| `IdentitiesUpdateOauth2CredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesUpdateOauth2CredentialProviderRequest.cs` |
| `UpdateOauth2CredentialProviderResponse` | `src/AmazonBedrock/Models/UpdateOauth2CredentialProviderResponse.cs` |
| `UpdateOauth2CredentialProviderError` | `src/AmazonBedrock/Errors/UpdateOauth2CredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdatePaymentCredentialProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePaymentCredentialProvider(UpdatePaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdatePaymentCredentialProviderResponse`
- **Error**: `ApiException<UpdatePaymentCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetDecryptionFailure([NotNullWhen(true)] out DecryptionFailure? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePaymentCredentialProviderRequest` | `src/AmazonBedrock/Requests/Identities/UpdatePaymentCredentialProviderRequest.cs` |
| `IdentitiesUpdatePaymentCredentialProviderRequest` | `src/AmazonBedrock/Models/IdentitiesUpdatePaymentCredentialProviderRequest.cs` |
| `UpdatePaymentCredentialProviderResponse` | `src/AmazonBedrock/Models/UpdatePaymentCredentialProviderResponse.cs` |
| `UpdatePaymentCredentialProviderError` | `src/AmazonBedrock/Errors/UpdatePaymentCredentialProviderError.cs` |
| `DecryptionFailure` | `src/AmazonBedrock/Models/DecryptionFailure.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateWorkloadIdentity

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkloadIdentity(UpdateWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateWorkloadIdentityResponse`
- **Error**: `ApiException<UpdateWorkloadIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkloadIdentityRequest` | `src/AmazonBedrock/Requests/Identities/UpdateWorkloadIdentityRequest.cs` |
| `IdentitiesUpdateWorkloadIdentityRequest` | `src/AmazonBedrock/Models/IdentitiesUpdateWorkloadIdentityRequest.cs` |
| `UpdateWorkloadIdentityResponse` | `src/AmazonBedrock/Models/UpdateWorkloadIdentityResponse.cs` |
| `UpdateWorkloadIdentityError` | `src/AmazonBedrock/Errors/UpdateWorkloadIdentityError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

