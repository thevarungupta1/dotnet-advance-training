using Agents.Api.Endpoints;
using Agents.Api.Services;
using Agents.Api.Tools;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

builder.Services.AddSingleton<AgentMemory>();
builder.Services.AddSingleton<StoreNotesTool>();
builder.Services.AddSingleton<AgentService>();

builder.Services.AddSingleton<OpenAIClientService>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new OpenAIClientService(config, factory);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "Agents API", Version = "v1" }));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapAgentEndpoints();

app.MapGet("/", () => new
{
    message = "Session 11: Building Intelligent Agents with LLMs",
    endpoints = new
    {
        run = "POST /api/agent/run with { \"message\": \"...\" }",
        memory = "GET /api/agent/memory",
        clearMemory = "POST /api/agent/memory/clear",
        swagger = "/swagger"
    },
    setup = "Configure AzureOpenAI:Endpoint and ApiKey in User Secrets."
});

app.Run();
