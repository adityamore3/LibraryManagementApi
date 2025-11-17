using LibraryManagementApi.DTOs.Books;
using LibraryManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly BookService _service;

    public BooksController(BookService service) => _service = service;

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Add(BookCreateDto dto)
    {
        var book = await _service.AddBookAsync(dto);
        return Ok(book);
    }

    [HttpGet]
    public IActionResult Get() => Ok(_service.GetAllBooks());
}
