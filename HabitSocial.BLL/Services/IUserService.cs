using HabitSocial.BLL.DTOs;
using System.Threading.Tasks;

namespace HabitSocial.BLL.Services
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(RegisterRequest request);
        Task<string?> LoginAsync(LoginRequest request); // Trả về JWT Token nếu thành công
    }
}