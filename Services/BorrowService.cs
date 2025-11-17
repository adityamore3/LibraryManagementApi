using LibraryManagementApi.Data;
using LibraryManagementApi.DTOs.Borrow;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Services;

public class BorrowService
{
    private readonly LibraryDbContext _db;

    public BorrowService(LibraryDbContext db) => _db = db;

    public async Task<string> BorrowAsync(BorrowRequestDto dto)
    {
        var book = await _db.Books.FindAsync(dto.BookId);
        if (book == null || book.AvailableCopies <= 0)
            return "Book not available";

        book.AvailableCopies--;

        _db.BorrowRecords.Add(new BorrowRecord
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId
        });

        await _db.SaveChangesAsync();
        return "Borrowed successfully";
    }

    public async Task<string> ReturnAsync(ReturnRequestDto dto)
    {
        var record = await _db.BorrowRecords.FindAsync(dto.BorrowId);
        if (record == null || record.IsReturned)
            return "Invalid borrow record";

        record.IsReturned = true;
        record.ReturnDate = DateTime.UtcNow;

        var book = await _db.Books.FindAsync(record.BookId);
        if (book != null) book.AvailableCopies++;

        await _db.SaveChangesAsync();
        return "Returned successfully";
    }
}
