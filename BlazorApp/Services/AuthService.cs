using IPT102BisInDomain.Models;
using IPT102BisInFramework.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BlazorApp.Services
{
    public class AuthService
    {
        private readonly BisinDbContext dbContext;
        private readonly CustomAuthStateProvider authStateProvider;
        private readonly PasswordHasher<UserAccountModel> passwordHasher = new();

        public AuthService(BisinDbContext dbContext, CustomAuthStateProvider authStateProvider)
        {
            this.dbContext = dbContext;
            this.authStateProvider = authStateProvider;
        }

        public async Task<(bool Success, string Message)> RegisterAsync(string userName, string password)
        {
            var normalizedUserName = userName.Trim();

            var exists = await dbContext.UserAccounts
                .AnyAsync(x => x.UserName == normalizedUserName);

            if (exists)
            {
                return (false, "Username already exists.");
            }

            var user = new UserAccountModel
            {
                UserName = normalizedUserName
            };

            user.PasswordHash = passwordHasher.HashPassword(user, password);

            dbContext.UserAccounts.Add(user);
            await dbContext.SaveChangesAsync();

            return (true, "Registration successful. You can now login.");
        }

        public async Task<(bool Success, string Message)> LoginAsync(string userName, string password)
        {
            var normalizedUserName = userName.Trim();

            var user = await dbContext.UserAccounts
                .FirstOrDefaultAsync(x => x.UserName == normalizedUserName);

            if (user is null)
            {
                return (false, "Invalid username or password.");
            }

            var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return (false, "Invalid username or password.");
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName)
            };

            var identity = new ClaimsIdentity(claims, "CustomAuth");
            authStateProvider.SetUser(new ClaimsPrincipal(identity));

            return (true, "Login successful.");
        }

        public Task LogoutAsync()
        {
            authStateProvider.SetUser(new ClaimsPrincipal(new ClaimsIdentity()));
            return Task.CompletedTask;
        }
    }
}