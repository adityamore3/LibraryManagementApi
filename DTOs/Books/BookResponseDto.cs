namespace LibraryManagementApi.DTOs.Books
{
    public class BookResponseDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string ISBN { get; set; } = "";
        public int AvailableCopies { get; set; }
    }
}
