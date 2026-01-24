
using ClinicManagement.BLL.Services;
using ClinicManagement.Common.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginRequestDTO request)
        {
            var result = await _authService.LoginAsync(request);
            if (result == null)
                return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng" });

            return Ok(result);
        }
        // Thêm vào AuthController.cs
        [HttpPost("register")]
        [Authorize(Roles = "Admin")] // Chỉ Admin mới có quyền tạo tài khoản
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request)
        {
            // Logic: Gọi xuống AuthService để kiểm tra trùng Username và lưu User mới
            var result = await _authService.RegisterAsync(request);
            if (!result) return BadRequest(new { message = "Tên đăng nhập đã tồn tại" });

            return Ok(new { message = "Tạo tài khoản thành công" });
        }
    }

}

