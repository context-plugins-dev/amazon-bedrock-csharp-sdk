using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The source type of the authorization private key. Use MANAGED if the secret is managed by the service, or EXTERNAL if you manage the secret yourself in Amazon Web Services Secrets Manager.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizationPrivateKeySourceStripePrivyConfigurationInput>))]
public sealed class AuthorizationPrivateKeySourceStripePrivyConfigurationInput : OpenStringEnum<AuthorizationPrivateKeySourceStripePrivyConfigurationInput>
{
    private AuthorizationPrivateKeySourceStripePrivyConfigurationInput(string value) : base(value)
    {
    }

    public static readonly AuthorizationPrivateKeySourceStripePrivyConfigurationInput Managed = new("MANAGED");

    public static readonly AuthorizationPrivateKeySourceStripePrivyConfigurationInput External = new("EXTERNAL");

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
