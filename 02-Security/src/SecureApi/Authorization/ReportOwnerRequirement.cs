using Microsoft.AspNetCore.Authorization;
using SecureApi.Services;

namespace SecureApi.Authorization;

public class ReportOwnerRequirement : IAuthorizationRequirement { }

public class ReportOwnerHandler : AuthorizationHandler<ReportOwnerRequirement, int>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IReportService _reportService;

    public ReportOwnerHandler(IHttpContextAccessor httpContextAccessor, IReportService reportService)
    {
        _httpContextAccessor = httpContextAccessor;
        _reportService = reportService;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ReportOwnerRequirement requirement,
        int resource)
    {
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var role = context.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (userId != null && _reportService.CanUserDeleteReport(userId, role ?? "", resource))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
