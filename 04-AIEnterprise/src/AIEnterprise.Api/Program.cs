using AIEnterprise.Api.Endpoints;
using Microsoft.Extensions.ML;

var builder = WebApplication.CreateBuilder(args);

// ----- ML.NET PredictionEnginePool -----
// Option 1: Local model (run TrainModel first) — copy to output via csproj
// Option 2: Pre-trained from GitHub when local file missing
var modelPath = Path.Combine(AppContext.BaseDirectory, "MLModels", "sentiment_model.zip");
var modelUri = "https://github.com/dotnet/samples/raw/main/machine-learning/models/sentimentanalysis/sentiment_model.zip";

if (File.Exists(modelPath))
{
    builder.Services.AddPredictionEnginePool<AIEnterprise.Api.Models.ModelInput, AIEnterprise.Api.Models.ModelOutput>()
        .FromFile(modelName: "SentimentModel", filePath: modelPath, watchForChanges: true);
}
else
{
    builder.Services.AddPredictionEnginePool<AIEnterprise.Api.Models.ModelInput, AIEnterprise.Api.Models.ModelOutput>()
        .FromUri(modelName: "SentimentModel", uri: modelUri, period: TimeSpan.FromMinutes(5));
}

// ----- Swagger -----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "AI Enterprise API", Version = "v1" }));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPredictEndpoints();

app.MapGet("/", () => new
{
    message = "Session 9: AI in Enterprise .NET Applications",
    endpoints = new
    {
        predict = "POST /api/predict with { \"sentimentText\": \"Your text here\" }",
        swagger = "/swagger"
    }
});

app.Run();
