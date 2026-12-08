using AmazonBedrock.Servers;

namespace AmazonBedrock;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonBedrockActiongroupsApiOptions DefaultAmazonBedrockActiongroupsApi { get; set; } = new();
    public DefaultAmazonBedrockAdvancedPromptOptimizationJobsApiOptions DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public DefaultAmazonBedrockAsyncInvokeApiOptions DefaultAmazonBedrockAsyncInvokeApi { get; set; } = new();
    public DefaultAmazonBedrockBlueprintsApiOptions DefaultAmazonBedrockBlueprintsApi { get; set; } = new();
    public DefaultAmazonBedrockBrowserProfilesApiOptions DefaultAmazonBedrockBrowserProfilesApi { get; set; } = new();
    public SecondaryAmazonBedrockOperationsApiOptions SecondaryAmazonBedrockOperationsApi { get; set; } = new();
}
