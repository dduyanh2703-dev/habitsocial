using BCrypt.Net;
using HabitSocial.BLL.DTOs;
using HabitSocial.DAL.Entities;
using HabitSocial.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using HabitSocial.BLL.Helpers;

namespace HabitSocial.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtHelper _jwtHelper;

        public UserService(IGenericRepository<User> userRepository, IUnitOfWork unitOfWork, JwtHelper jwtHelper)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _jwtHelper = jwtHelper;
        }

        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            // 1. Kiểm tra Email trùng lặp (Ép kiểu về DbContext/DbSet của Generic để dùng LINQ nâng cao)
            // Vì GenericRepository không viết sẵn hàm FindByEmail, ta tạm thời xử lý qua GetAll hoặc viết thêm sau.
            var users = await _userRepository.GetAllAsync();
            foreach (var u in users)
            {
                if (u.Email == request.Email) return false; // Email đã tồn tại
            }

            // 2. Mã hóa mật khẩu bằng BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 3. Tạo Entity mới khớp với schema database của bạn
            var newUser = new User
            {
                Email = request.Email,
                PasswordHash = passwordHash,
                DisplayName = request.DisplayName,
                PrivacyMode = "public"
            };

            // 4. Lưu vào Database thông qua Repository và UoW
            await _userRepository.AddAsync(newUser);
            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0;
        }

        public async Task<string?> LoginAsync(LoginRequest request)
        {
            // Tìm user theo email
            var users = await _userRepository.GetAllAsync();
            User? user = null;
            foreach (var u in users)
            {
                if (u.Email == request.Email)
                {
                    user = u;
                    break;
                }
            }

            if (user == null) return null;

            // Kiểm tra mật khẩu mã hóa
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid) return null;

            // Sử dụng JwtHelper để sinh JWT Token
            return _jwtHelper.GenerateToken(user.Id, user.Email);
        }
    }
}