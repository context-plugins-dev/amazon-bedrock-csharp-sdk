using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of asset (e.g., BUILD_LOG, QUALITY_REPORT, POLICY_DEFINITION, GENERATED_TEST_CASES, POLICY_SCENARIOS, FIDELITY_REPORT, ASSET_MANIFEST, SOURCE_DOCUMENT).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssetType>))]
public sealed class AssetType : OpenStringEnum<AssetType>
{
    private AssetType(string value) : base(value)
    {
    }

    public static readonly AssetType BuildLog = new("BUILD_LOG");

    public static readonly AssetType QualityReport = new("QUALITY_REPORT");

    public static readonly AssetType PolicyDefinition = new("POLICY_DEFINITION");

    public static readonly AssetType GeneratedTestCases = new("GENERATED_TEST_CASES");

    public static readonly AssetType PolicyScenarios = new("POLICY_SCENARIOS");

    public static readonly AssetType FidelityReport = new("FIDELITY_REPORT");

    public static readonly AssetType AssetManifest = new("ASSET_MANIFEST");

    public static readonly AssetType SourceDocument = new("SOURCE_DOCUMENT");

    public TResult Match<TResult>(Func<TResult> onBuildLog,
        Func<TResult> onQualityReport,
        Func<TResult> onPolicyDefinition,
        Func<TResult> onGeneratedTestCases,
        Func<TResult> onPolicyScenarios,
        Func<TResult> onFidelityReport,
        Func<TResult> onAssetManifest,
        Func<TResult> onSourceDocument,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BuildLog => onBuildLog(),
            _ when this == QualityReport => onQualityReport(),
            _ when this == PolicyDefinition => onPolicyDefinition(),
            _ when this == GeneratedTestCases => onGeneratedTestCases(),
            _ when this == PolicyScenarios => onPolicyScenarios(),
            _ when this == FidelityReport => onFidelityReport(),
            _ when this == AssetManifest => onAssetManifest(),
            _ when this == SourceDocument => onSourceDocument(),
            _ => otherwise(Value)
        };

    public void Match(Action onBuildLog,
        Action onQualityReport,
        Action onPolicyDefinition,
        Action onGeneratedTestCases,
        Action onPolicyScenarios,
        Action onFidelityReport,
        Action onAssetManifest,
        Action onSourceDocument,
        Action<string> otherwise)
    {
        if (this == BuildLog) onBuildLog();
        else if (this == QualityReport) onQualityReport();
        else if (this == PolicyDefinition) onPolicyDefinition();
        else if (this == GeneratedTestCases) onGeneratedTestCases();
        else if (this == PolicyScenarios) onPolicyScenarios();
        else if (this == FidelityReport) onFidelityReport();
        else if (this == AssetManifest) onAssetManifest();
        else if (this == SourceDocument) onSourceDocument();
        else otherwise(Value);
    }
}
