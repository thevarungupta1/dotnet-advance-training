using OpenAIIntegration.Api.Endpoints;
using OpenAIIntegration.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();
builder.Services.AddSingleton<SemanticSearchService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "OpenAI Integration API", Version = "v1" }));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapSearchEndpoints();
app.MapChatEndpoints();

app.MapGet("/", () => new
{
    message = "Session 10: Integrating OpenAI & Azure Cognitive Services",
    endpoints = new
    {
        semanticSearch = "POST /api/search/semantic with { \"query\": \"...\" }",
        documents = "GET /api/search/documents",
        chat = "POST /api/chat with { \"message\": \"...\", \"systemPrompt\": \"...\" }",
        swagger = "/swagger"
    },
    setup = "Configure AzureOpenAI:Endpoint and ApiKey in User Secrets."
});

app.Run();
