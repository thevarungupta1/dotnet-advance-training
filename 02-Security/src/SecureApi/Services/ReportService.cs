using SecureApi.Models;

namespace SecureApi.Services;

public class ReportService : IReportService
{
    private readonly List<Report> _reports =
    [
        new Report(1, "Q4 Sales Report", "Revenue increased by 15%", "alice", DateTime.UtcNow.AddDays(-5)),
        new Report(2, "Security Audit", "No critical issues found", "bob", DateTime.UtcNow.AddDays(-3)),
        new Report(3, "Budget Review", "Under budget by 5%", "alice", DateTime.UtcNow.AddDays(-1)),
    ];

    public IReadOnlyList<Report> GetAll() => _reports;

    public Report? GetById(int id) => _reports.FirstOrDefault(r => r.Id == id);

    /// <summary>
    /// UNSAFE: Simulates SQL-like search - vulnerable to injection if used with raw SQL.
    /// For demo we filter in-memory; in real SQL this pattern would be dangerous.
    /// </summary>
    public IReadOnlyList<Report> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return _reports;
        return _reports
            .Where(r => r.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        r.Content.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// SAFE: Parameterized / validated search - no injection risk.
    /// </summary>
    public IReadOnlyList<Report> SearchSafe(string query)
    {
        var sanitized = SanitizeSearchInput(query);
        if (string.IsNullOrWhiteSpace(sanitized)) return _reports;
        return _reports
            .Where(r => r.Title.Contains(sanitized, StringComparison.OrdinalIgnoreCase) ||
                        r.Content.Contains(sanitized, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static string SanitizeSearchInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        // Remove potential injection characters; in real SQL use parameterized queries
        var sanitized = new string(input.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '-').ToArray());
        return sanitized.Trim().Length > 50 ? sanitized[..50] : sanitized.Trim();
    }

    public bool CanUserDeleteReport(string userId, string role, int reportId)
    {
        var report = GetById(reportId);
        if (report == null) return false;
        return role.Equals("Admin", StringComparison.OrdinalIgnoreCase) || report.OwnerId.Equals(userId, StringComparison.OrdinalIgnoreCase);
    }
}
