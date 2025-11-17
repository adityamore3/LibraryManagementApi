using LibraryManagementApi.DTOs.Borrow;
using LibraryManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers;

[ApiController]
[Route("api/borrow")]
public class BorrowController : ControllerBase
{
    private readonly BorrowService _service;

    public BorrowController(BorrowService service) => _service = service;

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Borrow(BorrowRequestDto dto)
    {
        return Ok(await _service.BorrowAsync(dto));
    }

    [Authorize]
    [HttpPost("return")]
    public async Task<IActionResult> Return(ReturnRequestDto dto)
    {
        return Ok(await _service.ReturnAsync(dto));
    }
}
