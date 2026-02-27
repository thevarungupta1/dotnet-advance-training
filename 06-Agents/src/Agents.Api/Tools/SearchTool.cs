namespace Agents.Api.Tools;

/// <summary>
/// Demo tool: searches in-memory documents.
/// In production, use vector search or full-text search.
/// </summary>
public static class SearchTool
{
    public const string Name = "search";

    private static readonly string[] Documents =
    [
        "API rate limits: 100 requests per minute for free tier.",
        "Password reset: Go to Settings > Security > Reset password.",
        "Billing: Manage subscription under Account > Billing.",
        "Support hours: Monday to Friday, 9am-5pm EST."
    ];

    public static string Execute(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return "Error: query is required";

        var q = query.ToLowerInvariant();
        var matches = Documents
            .Where(d => d.ToLowerInvariant().Contains(q))
            .ToList();

        return matches.Count > 0
            ? string.Join("\n", matches)
            : "No matching documents found.";
    }
}