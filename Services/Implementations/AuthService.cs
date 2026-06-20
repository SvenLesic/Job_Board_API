using Job_Board_API.Context;
using Job_Board_API.Models.Dbo;
using Job_Board_API.Services.Interfaces;
using Job_Board_API.Shared.Model.Binding;
using Job_Board_API.Shared.Model.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Job_Board_API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public AuthService(ApplicationDbContext dbContext, IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        public async Task<UserViewModel> RegisterAsync(RegisterUserBinding model)
        {
            var existingUser = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (existingUser != null)
                new Exception("User with this Email already exists");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                CompanyId = model.CompanyId,
                CreatedAt = DateTime.UtcNow

            };

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            return MapToUSerViewModel(user);

        }

        public async Task<string> LoginAsync(LoginBindingModel model)
        {
            // Pronađi usera po emailu
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null)
                throw new Exception("Invalid email or password");

            // Provjeri password
            if (!BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                throw new Exception("Invalid email or password");

            // Generiši JWT token
            return GenerateJwtToken(user);
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private UserViewModel MapToUSerViewModel(User user)
        {
            return new UserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
                CompanyId = user.CompanyId,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
