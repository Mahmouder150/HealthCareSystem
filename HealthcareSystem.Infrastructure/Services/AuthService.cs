using HealthcareSystem.Application.Context;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Domain.AuthModels;
using HealthcareSystem.Infrastructure.Helper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HealthcareSystem.Infrastructure.Services
{


    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;
        public AuthService(UserManager<AppUser> userManager,
                           IJwtService jwtService, IEmailService emailService, IConfiguration config,AppDbContext context)
        {
            _userManager = userManager;
            _jwtService = jwtService;
            _emailService = emailService;
            _config = config;
            _context = context; 

        }

        public async Task<AuthResponse> RegisterAsync(RegisterDto dto)
        {
            var user = new AppUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                FullName = dto.FullName,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            
            if (!result.Succeeded)
                throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "User");
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var encodedToken = Uri.EscapeDataString(token);

            var url = $"{_config["AppUrl"]}/HealthCare/Auth/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(
                user.Email,
                "Confirm your email",
                $"<h3>Click here to confirm:</h3><a href='{url}'>Confirm Email</a>"
            );

            return new AuthResponse
            {
                Message = "Registration successful. Please confirm your email."
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                throw new ApplicationException("Invalid Email or Password");

            if (!user.EmailConfirmed)
                throw new ApplicationException("Please confirm your email first");

            return await GenerateAuthResponse(user);
        }
        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return; // عشان الأمان

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = Uri.EscapeDataString(token);

            var url = $"{_config["AppUrl"]}/Test/Auth/reset-password?email={user.Email}&token={encodedToken}";

            await _emailService.SendEmailAsync(
                user.Email,
                "Reset Password",
                $"<h3>Click here to reset your password:</h3><a href='{url}'>Reset Password</a>"
            );
        }
        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Invalid request");

            var decodedToken = Uri.UnescapeDataString(dto.Token);

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);

            if (!result.Succeeded)
                throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));
        }
        public async Task<AuthResponse> RefreshTokenAsync(string token)
        {
            var refreshToken = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == token && !x.IsRevoked);

            if (refreshToken == null || refreshToken.ExpiresOn < DateTime.Now)
                throw new ApplicationException("Invalid refresh token");

            refreshToken.IsRevoked = true;

            await _context.SaveChangesAsync(); //  مهم

            return await GenerateAuthResponse(refreshToken.User);
        }
        private async Task<AuthResponse> GenerateAuthResponse(AppUser user)
        {
            var jwt = await _jwtService.CreateTokenAsync(user);

            var refreshToken = new RefreshToken
            {
                Token = TokenHelper.GenerateRefreshToken(),
                ExpiresOn = DateTime.Now.AddDays(7),
                UserId = user.Id
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                Token = jwt,
                RefreshToken = refreshToken.Token,
                Expiration = DateTime.Now.AddMinutes(30)
            };
        }
        public async Task LogoutAsync(string token)
        {
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == token);

            if (refreshToken != null)
            {
                refreshToken.IsRevoked = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
