namespace TravelAgent
{
    public class ConfigOptions
    {
        public required AzureConfigOptions Azure { get; set; }
    }

    /// <summary>
    /// Options for Azure OpenAI configuration
    /// Note: Authentication is handled via Managed Identity (DefaultAzureCredential)
    /// </summary>
    public class AzureConfigOptions
    {
        public required string OpenAIEndpoint { get; set; }
        public required string OpenAIDeploymentName { get; set; }
    }
}