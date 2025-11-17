using LibraryManagementApi.Data;
using LibraryManagementApi.DTOs.Books;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Services;

public class BookService
{
    private readonly LibraryDbContext _db;

    public BookService(LibraryDbContext db) => _db = db;

    public async Task<Book> AddBookAsync(BookCreateDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            ISBN = dto.ISBN,
            AvailableCopies = dto.AvailableCopies
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public IEnumerable<Book> GetAllBooks() => _db.Books.ToList();
}
