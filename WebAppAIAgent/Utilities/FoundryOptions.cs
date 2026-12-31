using System.ComponentModel.DataAnnotations;

namespace WebAppAIAgent.Utilities;

public sealed class FoundryOptions
{
    public const string FoundryOptionsName = "AzureAIFoundry";

    [Required(ErrorMessage = "Project endpoint is required"), Url(ErrorMessage = "Project endpoint URI format")]
    public string ProjectEndpoint { get; set; } = String.Empty;

    [Required(ErrorMessage = "Deployment name is required.")]
    public string DeploymentName { get; set; } = String.Empty;
    [Required(ErrorMessage = "API Key is required.")]
    public string APIKey { get; set; } = String.Empty;

    [Required, Url]
    public string OpenAIEndpoint { get; set; } = String.Empty;

    [Required]
    public string EmbeddingDeployment { get; set; } = String.Empty;

    [Required, Url]
    public string AzureSearchEndpoint { get; set; } = String.Empty;

    public string IndexName { get; set; } = String.Empty;
}
