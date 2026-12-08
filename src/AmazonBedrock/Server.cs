using AmazonBedrock.Core.Models;
using AmazonBedrock.Servers;

namespace AmazonBedrock;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonBedrockActiongroupsApi(string path) =>
        _options.DefaultAmazonBedrockActiongroupsApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(string path) =>
        _options.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi.Resolve(_environment, path);
    internal UrlTemplate Secondary(string path) => _options.Secondary.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonBedrockAsyncInvokeApi(string path) =>
        _options.DefaultAmazonBedrockAsyncInvokeApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonBedrockBlueprintsApi(string path) =>
        _options.DefaultAmazonBedrockBlueprintsApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonBedrockBrowserProfilesApi(string path) =>
        _options.DefaultAmazonBedrockBrowserProfilesApi.Resolve(_environment, path);
    internal UrlTemplate SecondaryAmazonBedrockOperationsApi(string path) =>
        _options.SecondaryAmazonBedrockOperationsApi.Resolve(_environment, path);
}
