using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryManagementApi.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
{
    public LibraryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();

        // Use your real connection string here (same as appsettings)
        optionsBuilder.UseSqlServer("Server=Theadityamore3\\MSSQLSERVER22;Database=LibraryMngDB;User Id=sa;Password=Sql123;TrustServerCertificate=True;MultipleActiveResultSets=true");

        return new LibraryDbContext(optionsBuilder.Options);
    }
}
