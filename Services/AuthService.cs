using LibraryManagementApi.Data;
using LibraryManagementApi.DTOs.Auth;
using LibraryManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagementApi.Services;

public class AuthService
{
    private readonly LibraryDbContext _db;
    private readonly JwtService _jwt;

    public AuthService(LibraryDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<Member?> RegisterAsync(RegisterDto dto)
    {
        if (await _db.Members.AnyAsync(m => m.Email == dto.Email))
            return null;

        var member = new Member
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = Hash(dto.Password)
        };

        _db.Members.Add(member);
        await _db.SaveChangesAsync();
        return member;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m =>
            m.Email == dto.Email && m.PasswordHash == Hash(dto.Password));

        if (member == null) return null;

        return new LoginResponseDto
        {
            Token = _jwt.CreateToken(member.MemberId),
            Email = member.Email,
            MemberId = member.MemberId
        };
    }

    private string Hash(string pw)
    {
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(pw)));
    }
}
