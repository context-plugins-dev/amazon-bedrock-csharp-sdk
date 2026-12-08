using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of authentication to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRedshiftServerlessAuthConfiguration>))]
public sealed class TypeRedshiftServerlessAuthConfiguration : OpenStringEnum<TypeRedshiftServerlessAuthConfiguration>
{
    private TypeRedshiftServerlessAuthConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeRedshiftServerlessAuthConfiguration Iam = new("IAM");

    public static readonly TypeRedshiftServerlessAuthConfiguration UsernamePassword = new("USERNAME_PASSWORD");

    public TResult Match<TResult>(Func<TResult> onIam,
        Func<TResult> onUsernamePassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iam => onIam(),
            _ when this == UsernamePassword => onUsernamePassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onIam, Action onUsernamePassword, Action<string> otherwise)
    {
        if (this == Iam) onIam();
        else if (this == UsernamePassword) onUsernamePassword();
        else otherwise(Value);
    }
}
