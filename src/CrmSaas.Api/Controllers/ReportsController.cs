using CrmSaas.Api.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrmSaas.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly IAuditService _auditService;

    public ReportsController(IReportService reportService, IAuditService auditService)
    {
        _reportService = reportService;
        _auditService = auditService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var tenantId = GetTenantId();
        var report = await _reportService.GetDashboardReportAsync(tenantId);
        return Ok(report);
    }

    [HttpGet("sales")]
    public async Task<IActionResult> GetSalesReport([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var tenantId = GetTenantId();
        var report = await _reportService.GetSalesReportAsync(tenantId, startDate, endDate);
        return Ok(report);
    }

    [HttpGet("custom/{reportType}")]
    public async Task<IActionResult> GetCustomReport(string reportType)
    {
        var tenantId = GetTenantId();
        var report = await _reportService.GetCustomReportAsync(tenantId, reportType);
        return Ok(report);
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var tenantId = GetTenantId();
        var result = await _auditService.GetAuditLogsAsync(tenantId, page, pageSize);
        return Ok(result);
    }

    private Guid GetTenantId()
    {
        return (Guid)(HttpContext.Items["TenantId"] ?? throw new UnauthorizedAccessException("Tenant not resolved"));
    }
}
