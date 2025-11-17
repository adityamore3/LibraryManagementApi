using LibraryManagementApi.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApi.Services;

public class ReportService
{
    private readonly LibraryDbContext _db;

    public ReportService(LibraryDbContext db)
    {
        _db = db;
    }

    // Top 5 most borrowed books
    public async Task<IEnumerable<object>> GetTopBorrowedBooksAsync()
    {
        return await _db.BorrowRecords
            .GroupBy(br => br.BookId)
            .Select(g => new
            {
                BookId = g.Key,
                TimesBorrowed = g.Count(),
                BookTitle = _db.Books
                    .Where(b => b.BookId == g.Key)
                    .Select(b => b.Title)
                    .FirstOrDefault() ?? "Unknown"
            })
            .OrderByDescending(x => x.TimesBorrowed)
            .Take(5)
            .ToListAsync();
    }

    // Members who borrowed more than 3 books in last 30 days
    public async Task<IEnumerable<object>> GetActiveMembersAsync()
    {
        var cutoff = DateTime.UtcNow.AddDays(-30);

        return await _db.BorrowRecords
            .Where(br => br.BorrowDate >= cutoff)
            .GroupBy(br => br.MemberId)
            .Where(g => g.Count() > 3)
            .Select(g => new
            {
                MemberId = g.Key,
                TotalBorrowed = g.Count(),
                MemberName = _db.Members
                    .Where(m => m.MemberId == g.Key)
                    .Select(m => m.Name)
                    .FirstOrDefault() ?? "Unknown"
            })
            .ToListAsync();
    }

    // Overdue books
    public async Task<IEnumerable<object>> GetOverdueBooksAsync()
    {
        return await _db.BorrowRecords
            .Where(br => !br.IsReturned &&
                         EF.Functions.DateDiffDay(br.BorrowDate, DateTime.UtcNow) > 14)
            .Select(br => new
            {
                br.BorrowId,
                br.BookId,
                BookTitle = _db.Books
                    .Where(b => b.BookId == br.BookId)
                    .Select(b => b.Title)
                    .FirstOrDefault() ?? "Unknown",

                br.MemberId,
                MemberName = _db.Members
                    .Where(m => m.MemberId == br.MemberId)
                    .Select(m => m.Name)
                    .FirstOrDefault() ?? "Unknown",

                br.BorrowDate,
                DaysOverdue = EF.Functions.DateDiffDay(br.BorrowDate.AddDays(14), DateTime.UtcNow)
            })
            .ToListAsync();
    }

    // Books currently borrowed by a member
    public async Task<IEnumerable<object>> GetBooksBorrowedByMemberAsync(int memberId)
    {
        return await _db.BorrowRecords
            .Where(br => br.MemberId == memberId && !br.IsReturned)
            .Select(br => new
            {
                br.BorrowId,
                br.BookId,
                BookTitle = _db.Books
                    .Where(b => b.BookId == br.BookId)
                    .Select(b => b.Title)
                    .FirstOrDefault() ?? "Unknown",

                br.BorrowDate,
                DueDate = br.BorrowDate.AddDays(14)
            })
            .ToListAsync();
    }
}
