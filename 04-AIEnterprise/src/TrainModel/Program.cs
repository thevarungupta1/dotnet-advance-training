using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;

namespace TrainModel;

/// <summary>
/// Trains a simple sentiment analysis model and saves it for use by AIEnterprise.Api.
/// Run: dotnet run --project src/TrainModel
/// Output: src/AIEnterprise.Api/MLModels/sentiment_model.zip
/// </summary>
internal static class Program
{
    // Output to API project's MLModels folder (relative to solution root - cwd when using dotnet run)
    private const string ModelPath = "src/AIEnterprise.Api/MLModels/sentiment_model.zip";

    private static void Main()
    {
        var mlContext = new MLContext(seed: 0);

        // Sample sentiment data (positive=1, negative=0)
        var data = new List<SentimentData>
        {
            new("This is great!", true),
            new("I love it", true),
            new("Excellent product", true),
            new("Amazing experience", true),
            new("Highly recommend", true),
            new("This is terrible", false),
            new("I hate it", false),
            new("Worst product ever", false),
            new("Very disappointing", false),
            new("Do not buy", false),
            new("Fantastic and wonderful", true),
            new("Complete waste of money", false),
            new("Outstanding quality", true),
            new("Poor quality", false),
            new("Best purchase I made", true),
            new("Regret buying this", false),
            new("Super happy with it", true),
            new("Total garbage", false),
            new("Could not be better", true),
            new("Avoid at all costs", false)
        };

        var dataView = mlContext.Data.LoadFromEnumerable(data);

        var pipeline = mlContext.Transforms.Text
            .FeaturizeText("Features", "SentimentText")
            .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                labelColumnName: "Label",
                featureColumnName: "Features"));

        Console.WriteLine("Training sentiment model...");
        var model = pipeline.Fit(dataView);

        var outputDir = Path.GetDirectoryName(ModelPath)!;
        Directory.CreateDirectory(outputDir);

        mlContext.Model.Save(model, dataView.Schema, ModelPath);
        Console.WriteLine($"Model saved to {Path.GetFullPath(ModelPath)}");
        Console.WriteLine("Run the API: dotnet run --project src/AIEnterprise.Api");
    }
}

internal record SentimentData(string SentimentText, bool Label);
