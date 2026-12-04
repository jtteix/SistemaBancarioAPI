using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Services
{
    public interface IAuthService
    {
        Task<Usuario> RegistrarAsync(UsuarioCreateDTO dto);
        Task<string> AutenticarAsync(LoginDTO dto);
    }
}