using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets>))]
public sealed class AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets : OpenStringEnum<AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets>
{
    private AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets(string value) : base(value)
    {
    }

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets BuildLog = new("BUILD_LOG");

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets QualityReport = new(
        "QUALITY_REPORT");

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets PolicyDefinition = new(
        "POLICY_DEFINITION");

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets GeneratedTestCases = new(
        "GENERATED_TEST_CASES");

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets PolicyScenarios = new(
        "POLICY_SCENARIOS");

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets FidelityReport = new(
        "FIDELITY_REPORT");

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets AssetManifest = new(
        "ASSET_MANIFEST");

    public static readonly AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets SourceDocument = new(
        "SOURCE_DOCUMENT");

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
