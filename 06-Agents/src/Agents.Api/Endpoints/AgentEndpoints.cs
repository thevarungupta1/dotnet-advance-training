using Agents.Api.Services;

namespace Agents.Api.Endpoints;

public static class AgentEndpoints
{
    public static void MapAgentEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/agent").WithTags("Agent");

        g.MapPost("/run", async (AgentRunRequest request, AgentService agent, CancellationToken ct) =>
        {
            try
            {
                var result = await agent.RunAsync(request.Message ?? "", ct);
                return Results.Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message, setup = "Configure AzureOpenAI:Endpoint and ApiKey in User Secrets." });
            }
        })
        .WithName("RunAgent")
        .Produces<AgentRunResult>(200)
        .Produces(400);

        g.MapGet("/memory", async (AgentMemory memory, CancellationToken ct) =>
        {
            var items = await memory.GetAllAsync(ct);
            return Results.Ok(items);
        })
        .WithName("GetMemory");

        g.MapPost("/memory/clear", async (AgentMemory memory, CancellationToken ct) =>
        {
            await memory.ClearAsync(ct);
            return Results.Ok(new { message = "Memory cleared." });
        })
        .WithName("ClearMemory");
    }
}

public record AgentRunRequest(string? Message);
