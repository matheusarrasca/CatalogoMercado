using CatalogoMercado.Application.DTOs;
using CatalogoMercado.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
        Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task RemoveTaskAsync(string email);
        Task RegisterAsync(RegisterRequestDto request);
    }
}
