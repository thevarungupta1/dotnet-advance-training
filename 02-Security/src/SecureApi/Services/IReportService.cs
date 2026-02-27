using SecureApi.Models;

namespace SecureApi.Services;

public interface IReportService
{
    IReadOnlyList<Report> GetAll();
    Report? GetById(int id);
    IReadOnlyList<Report> Search(string query);
    IReadOnlyList<Report> SearchSafe(string query);
    bool CanUserDeleteReport(string userId, string role, int reportId);
}
