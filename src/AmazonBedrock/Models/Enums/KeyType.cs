using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of KMS key (CustomerManagedKey or ServiceManagedKey).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType CustomerManagedKey = new("CustomerManagedKey");

    public static readonly KeyType ServiceManagedKey = new("ServiceManagedKey");

    public TResult Match<TResult>(Func<TResult> onCustomerManagedKey,
        Func<TResult> onServiceManagedKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerManagedKey => onCustomerManagedKey(),
            _ when this == ServiceManagedKey => onServiceManagedKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerManagedKey, Action onServiceManagedKey, Action<string> otherwise)
    {
        if (this == CustomerManagedKey) onCustomerManagedKey();
        else if (this == ServiceManagedKey) onServiceManagedKey();
        else otherwise(Value);
    }
}
