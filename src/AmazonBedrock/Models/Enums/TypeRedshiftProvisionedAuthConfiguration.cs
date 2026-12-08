using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authentication to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRedshiftProvisionedAuthConfiguration>))]
public sealed class TypeRedshiftProvisionedAuthConfiguration : OpenStringEnum<TypeRedshiftProvisionedAuthConfiguration>
{
    private TypeRedshiftProvisionedAuthConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeRedshiftProvisionedAuthConfiguration Iam = new("IAM");

    public static readonly TypeRedshiftProvisionedAuthConfiguration UsernamePassword = new("USERNAME_PASSWORD");

    public static readonly TypeRedshiftProvisionedAuthConfiguration Username = new("USERNAME");

    public TResult Match<TResult>(Func<TResult> onIam,
        Func<TResult> onUsernamePassword,
        Func<TResult> onUsername,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iam => onIam(),
            _ when this == UsernamePassword => onUsernamePassword(),
            _ when this == Username => onUsername(),
            _ => otherwise(Value)
        };

    public void Match(Action onIam, Action onUsernamePassword, Action onUsername, Action<string> otherwise)
    {
        if (this == Iam) onIam();
        else if (this == UsernamePassword) onUsernamePassword();
        else if (this == Username) onUsername();
        else otherwise(Value);
    }
}
