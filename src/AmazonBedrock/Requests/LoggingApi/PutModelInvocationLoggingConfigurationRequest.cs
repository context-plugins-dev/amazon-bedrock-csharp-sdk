using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.LoggingApi;

/// <summary>
/// The inputs of the PutModelInvocationLoggingConfiguration operation.
/// </summary>
public sealed record PutModelInvocationLoggingConfigurationRequest
{
    public LoggingModelinvocationsRequest? Body { get; init; }
}
