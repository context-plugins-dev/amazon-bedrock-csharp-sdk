using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the flow. The following statuses are possible: NotPrepared – The flow has been created or updated, but hasn't been prepared. If you just created the flow, you can't test it. If you updated the flow, the DRAFT version won't contain the latest changes for testing. Send a PrepareFlow request to package the latest changes into the DRAFT version. Preparing – The flow is being prepared so that the DRAFT version contains the latest changes for testing. Prepared – The flow is prepared and the DRAFT version contains the latest changes for testing. Failed – The last API operation that you
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantGnprsa>))]
public sealed class StatusVariantGnprsa : OpenStringEnum<StatusVariantGnprsa>
{
    private StatusVariantGnprsa(string value) : base(value)
    {
    }

    public static readonly StatusVariantGnprsa Failed = new("Failed");

    public static readonly StatusVariantGnprsa Prepared = new("Prepared");

    public static readonly StatusVariantGnprsa Preparing = new("Preparing");

    public static readonly StatusVariantGnprsa NotPrepared = new("NotPrepared");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onPrepared,
        Func<TResult> onPreparing,
        Func<TResult> onNotPrepared,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Prepared => onPrepared(),
            _ when this == Preparing => onPreparing(),
            _ when this == NotPrepared => onNotPrepared(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onPrepared,
        Action onPreparing,
        Action onNotPrepared,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Prepared) onPrepared();
        else if (this == Preparing) onPreparing();
        else if (this == NotPrepared) onNotPrepared();
        else otherwise(Value);
    }
}
