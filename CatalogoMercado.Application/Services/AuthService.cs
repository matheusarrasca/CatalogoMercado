using CatalogoMercado.Application.DTOs;
using CatalogoMercado.Application.DTOs.Auth;
using CatalogoMercado.Application.Interfaces;
using CatalogoMercado.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

//using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
//using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace CatalogoMercado.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email)
                ?? throw new UnauthorizedAccessException("Credencias invalidas");

            var validPassWord = await _userManager.CheckPasswordAsync(user, request.Password);
                if (!validPassWord)
            {
                _logger.LogWarning("Tentativa de login falhou para {Email}", request.Email); // ← log
                throw new UnauthorizedAccessException("Credenciais invalidas");
            }

            _logger.LogInformation("Login realizado com sucesso para {Email}", request.Email); // ← log

            return await GenerateTokenAsync (user);
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var principal = GetPrincipalFromExpiredToken(request.AccessToken);
            var email = principal.FindFirstValue(ClaimTypes.Email)
                ?? throw new UnauthorizedAccessException("Token Invalido.");

            var user = await _userManager.FindByEmailAsync(email)
                ?? throw new UnauthorizedAccessException("Usuario não encontrado");

            if(user.RefreshToken !=  request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token inválido ou expirado.");

            return await GenerateTokenAsync(user);
        }

        public async Task RemoveTaskAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email)
                ?? throw new UnauthorizedAccessException("Usuario não encontrado.");

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _userManager.UpdateAsync(user);
        }
        
        private async Task<LoginResponseDto> GenerateTokenAsync(ApplicationUser user)
        {
            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();
            var expiry = DateTime.UtcNow.AddMinutes(GetTokenExpiryMinutes());

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ??
                "7"));

            await _userManager.UpdateAsync(user);
            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiry
            };
        }

        private string GenerateAccessToken(ApplicationUser user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!)
        };

            var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(GetTokenExpiryMinutes()),
            signingCredentials: new SigningCredentials(Key, SecurityAlgorithms.HmacSha256)
        );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateLifetime = false // permite token expirado no refresh
            };

            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, parameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwt ||
                !jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Token inválido.");

            return principal;
        }

        private int GetTokenExpiryMinutes() =>
            int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "60");

        public async Task RegisterAsync(RegisterRequestDto request)
        {
            var userExistis = await _userManager.FindByEmailAsync(request.Email);
            if(userExistis != null)
            {
                _logger.LogWarning("Tentativa de registro com e-mail já cadastrado: {Email}", request.Email); // ← log
                throw new InvalidOperationException("E-mail já cadastrado.");
            }
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Erro ao criar usuário {Email}: {Errors}", request.Email, errors); // ← log
                throw new InvalidOperationException($"Erro ao criar usuário: {errors}");
            }

        }
    }
}
