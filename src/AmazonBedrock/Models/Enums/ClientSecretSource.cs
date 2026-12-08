using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The source type of the client secret for the Atlassian OAuth2 provider. Use MANAGED if the secret is managed by the service, or EXTERNAL if you manage the secret yourself in Amazon Web Services Secrets Manager.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClientSecretSource>))]
public sealed class ClientSecretSource : OpenStringEnum<ClientSecretSource>
{
    private ClientSecretSource(string value) : base(value)
    {
    }

    public static readonly ClientSecretSource Managed = new("MANAGED");

    public static readonly ClientSecretSource External = new("EXTERNAL");

    public TResult Match<TResult>(Func<TResult> onManaged, Func<TResult> onExternal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Managed => onManaged(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onManaged, Action onExternal, Action<string> otherwise)
    {
        if (this == Managed) onManaged();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
