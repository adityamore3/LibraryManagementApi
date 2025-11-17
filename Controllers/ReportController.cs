using LibraryManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportController : ControllerBase
{
    private readonly ReportService _reports;

    public ReportController(ReportService reports)
    {
        _reports = reports;
    }

    [Authorize]
    [HttpGet("top-borrowed")]
    public async Task<IActionResult> TopBorrowed()
    {
        return Ok(await _reports.GetTopBorrowedBooksAsync());
    }

    [Authorize]
    [HttpGet("active-members")]
    public async Task<IActionResult> ActiveMembers()
    {
        return Ok(await _reports.GetActiveMembersAsync());
    }

    [Authorize]
    [HttpGet("overdue")]
    public async Task<IActionResult> Overdue()
    {
        return Ok(await _reports.GetOverdueBooksAsync());
    }

    [Authorize]
    [HttpGet("member/{memberId}/current")]
    public async Task<IActionResult> MemberBorrowed(int memberId)
    {
        return Ok(await _reports.GetBooksBorrowedByMemberAsync(memberId));
    }
}
