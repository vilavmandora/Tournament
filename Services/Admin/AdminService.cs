using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scorer.Data;
using Scorer.Dtos;
using Scorer.Model;

namespace Scorer.Services.AdminSvc
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AdminService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // REGISTER ADMIN
        public async Task<RegisterResponse> RegisterAdminAsync(AdminRegisterRequest request)
        {
            var existsAdmin = await _context.Admins
                .AnyAsync(a => a.Username == request.Username || a.Email == request.Email);

            if (existsAdmin)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "Admin already exists"
                };
            }

            var admin = new Scorer.Model.Admin
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = Hash(request.Password),
                Role = "Admin"
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();

            return new RegisterResponse
            {
                Success = true,
                Message = "Admin registered successfully",
                Playerid = admin.Id
            };
        }

        // LOGIN
        public async Task<LoginResponse> LoginAsync(AdminLoginRequest request)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a =>
                    a.Username == request.Username || a.Email == request.Username);

            if (admin == null || !Verify(request.Password, admin.PasswordHash))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid username or password"
                };
            }

            var token = GenerateToken(admin);

            return new LoginResponse
            {
                Success = true,
                Message = "Login successful",
                Token = token
            };
        }

        // PASSWORD HASH (your logic retained)
        private string Hash(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password))
            );
        }

        private bool Verify(string password, string hash)
        {
            return Hash(password) == hash;
        }

        // JWT TOKEN
        private string GenerateToken(Scorer.Model.Admin admin)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "defaultkey")
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Name, admin.Username),
                new Claim(ClaimTypes.Role, admin.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<Scorer.Model.Admin?> GetAdminByIdAsync(int id)
        {
            return await _context.Admins.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Scorer.Model.Admin>> GetAllAdminsAsync()
        {
            return await _context.Admins.ToListAsync();
        }



    }
}
