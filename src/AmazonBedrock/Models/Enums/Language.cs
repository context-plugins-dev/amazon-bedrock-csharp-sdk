using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Language>))]
public sealed class Language : OpenStringEnum<Language>
{
    private Language(string value) : base(value)
    {
    }

    public static readonly Language En = new("EN");

    public static readonly Language De = new("DE");

    public static readonly Language Es = new("ES");

    public static readonly Language Fr = new("FR");

    public static readonly Language It = new("IT");

    public static readonly Language Pt = new("PT");

    public static readonly Language Ja = new("JA");

    public static readonly Language Ko = new("KO");

    public static readonly Language Cn = new("CN");

    public static readonly Language Tw = new("TW");

    public static readonly Language Hk = new("HK");

    public TResult Match<TResult>(Func<TResult> onEn,
        Func<TResult> onDe,
        Func<TResult> onEs,
        Func<TResult> onFr,
        Func<TResult> onIt,
        Func<TResult> onPt,
        Func<TResult> onJa,
        Func<TResult> onKo,
        Func<TResult> onCn,
        Func<TResult> onTw,
        Func<TResult> onHk,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == En => onEn(),
            _ when this == De => onDe(),
            _ when this == Es => onEs(),
            _ when this == Fr => onFr(),
            _ when this == It => onIt(),
            _ when this == Pt => onPt(),
            _ when this == Ja => onJa(),
            _ when this == Ko => onKo(),
            _ when this == Cn => onCn(),
            _ when this == Tw => onTw(),
            _ when this == Hk => onHk(),
            _ => otherwise(Value)
        };

    public void Match(Action onEn,
        Action onDe,
        Action onEs,
        Action onFr,
        Action onIt,
        Action onPt,
        Action onJa,
        Action onKo,
        Action onCn,
        Action onTw,
        Action onHk,
        Action<string> otherwise)
    {
        if (this == En) onEn();
        else if (this == De) onDe();
        else if (this == Es) onEs();
        else if (this == Fr) onFr();
        else if (this == It) onIt();
        else if (this == Pt) onPt();
        else if (this == Ja) onJa();
        else if (this == Ko) onKo();
        else if (this == Cn) onCn();
        else if (this == Tw) onTw();
        else if (this == Hk) onHk();
        else otherwise(Value);
    }
}
