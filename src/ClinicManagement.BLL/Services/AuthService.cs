using ClinicManagement.BLL.Helpers;
using ClinicManagement.Common.DTOs;
using ClinicManagement.DAL.Data;
using ClinicManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ClinicManagement.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly ClinicDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ClinicDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO request)
        {
            var user = await _context.NguoiDungs
                .FirstOrDefaultAsync(u => u.TenDangNhap == request.Username);

            if (user == null || user.MatKhau != request.Password)
                return null;

            if (!user.TrangThai)
                return null;

            var token = JwtHelper.GenerateToken(user, _configuration);

            return new LoginResponseDTO
            {
                Token = token,
                MaNguoiDung = user.MaNguoiDung,
                HoTen = user.HoTen,
                VaiTro = user.VaiTro
            };
        }
        public async Task<bool> RegisterAsync(RegisterRequestDTO request)
        {
            // 1. Kiểm tra username đã tồn tại chưa
            if (await _context.NguoiDungs.AnyAsync(u => u.TenDangNhap == request.Username))
                return false;

            // 2. Tạo đối tượng người dùng mới
            var newUser = new NguoiDung
            {
                MaNguoiDung = "NV" + DateTime.Now.Ticks.ToString().Substring(10),
                TenDangNhap = request.Username,
                MatKhau = request.Password, // Lưu ý: Trong thực tế nên Hash mật khẩu
                HoTen = request.HoTen,
                VaiTro = request.VaiTro,
                TrangThai = true
            };

            _context.NguoiDungs.Add(newUser);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
