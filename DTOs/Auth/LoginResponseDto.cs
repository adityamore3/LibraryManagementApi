namespace LibraryManagementApi.DTOs.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = "";
    public string Email { get; set; } = "";
    public int MemberId { get; set; }
}
