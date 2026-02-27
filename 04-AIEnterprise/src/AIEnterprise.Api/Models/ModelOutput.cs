using Microsoft.ML.Data;

namespace AIEnterprise.Api.Models;

/// <summary>
/// Output schema for sentiment analysis model.
/// PredictedLabel maps to the model's predicted class.
/// </summary>
public class ModelOutput
{
    [ColumnName("PredictedLabel")]
    public bool Sentiment { get; set; }

    public float Probability { get; set; }

    public float Score { get; set; }
}
