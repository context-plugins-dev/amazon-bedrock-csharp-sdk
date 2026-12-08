using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<GuardrailOrigin>))]
public sealed class GuardrailOrigin : OpenStringEnum<GuardrailOrigin>
{
    private GuardrailOrigin(string value) : base(value)
    {
    }

    public static readonly GuardrailOrigin Request = new("REQUEST");

    public static readonly GuardrailOrigin AccountEnforced = new("ACCOUNT_ENFORCED");

    public static readonly GuardrailOrigin OrganizationEnforced = new("ORGANIZATION_ENFORCED");

    public TResult Match<TResult>(Func<TResult> onRequest,
        Func<TResult> onAccountEnforced,
        Func<TResult> onOrganizationEnforced,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Request => onRequest(),
            _ when this == AccountEnforced => onAccountEnforced(),
            _ when this == OrganizationEnforced => onOrganizationEnforced(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequest,
        Action onAccountEnforced,
        Action onOrganizationEnforced,
        Action<string> otherwise)
    {
        if (this == Request) onRequest();
        else if (this == AccountEnforced) onAccountEnforced();
        else if (this == OrganizationEnforced) onOrganizationEnforced();
        else otherwise(Value);
    }
}
