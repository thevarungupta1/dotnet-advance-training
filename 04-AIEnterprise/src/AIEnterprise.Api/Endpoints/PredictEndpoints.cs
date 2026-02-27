using AIEnterprise.Api.Models;
using Microsoft.Extensions.ML;

namespace AIEnterprise.Api.Endpoints;

public static class PredictEndpoints
{
    private const string ModelName = "SentimentModel";

    public static void MapPredictEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api").WithTags("Prediction");

        g.MapPost("/predict", (
            PredictRequest request,
            PredictionEnginePool<ModelInput, ModelOutput> pool) =>
        {
            var input = new ModelInput { SentimentText = request.SentimentText ?? "" };
            var prediction = pool.Predict(ModelName, input);

            return Results.Ok(new PredictResponse(
                prediction.Sentiment ? "Positive" : "Negative",
                prediction.Probability,
                prediction.Score,
                prediction.Sentiment));
        })
        .WithName("PredictSentiment")
        .Produces<PredictResponse>(200);
    }
}

public record PredictRequest(string? SentimentText);

public record PredictResponse(string Sentiment, float Probability, float Score, bool RawSentiment);
