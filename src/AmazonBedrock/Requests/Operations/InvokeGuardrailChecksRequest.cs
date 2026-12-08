using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeGuardrailChecks operation.
/// </summary>
public sealed record InvokeGuardrailChecksRequest
{
    public GuardrailChecksInvokeRequest? Body { get; init; }
}
