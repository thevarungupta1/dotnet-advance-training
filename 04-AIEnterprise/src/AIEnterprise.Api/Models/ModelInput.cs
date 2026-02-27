namespace AIEnterprise.Api.Models;

/// <summary>
/// Input schema for sentiment analysis model.
/// Must match the schema used during training.
/// </summary>
public class ModelInput
{
    public string SentimentText { get; set; } = string.Empty;
}
