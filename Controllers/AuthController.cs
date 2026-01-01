using Microsoft.AspNetCore.Mvc;
using Luxe.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Luxe.Api.DTOs;

namespace Luxe.Api.Controllers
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

        // Customer Login (screenshot_7.png)
        [HttpPost("customer/login")]
        public async Task<IActionResult> CustomerLogin([FromBody] CustomerLoginDto dto)
        {
            var result = await _authService.CustomerLoginAsync(dto);
            if (!result.Success) return Unauthorized(result.Message);
            
            return Ok(new
            {
                token = result.Token,
                user = result.User,
                expiresIn = result.ExpiresIn
            });
        }

        // Customer Signup (screenshot_8.png)
        [HttpPost("customer/signup")]
        public async Task<IActionResult> CustomerSignup([FromBody] CustomerSignupDto dto)
        {
            var result = await _authService.CustomerSignupAsync(dto);
            if (!result.Success) return BadRequest(result.Message);
            
            return Ok(new
            {
                token = result.Token,
                user = result.User,
                expiresIn = result.ExpiresIn
            });
        }

        // Admin Login (screenshot_9.png)
        [HttpPost("admin/login")]
        public async Task<IActionResult> AdminLogin([FromBody] AdminLoginDto dto)
        {
            var result = await _authService.AdminLoginAsync(dto);
            if (!result.Success) return Unauthorized(result.Message);
            
            return Ok(new
            {
                token = result.Token,
                user = result.User,
                requires2fa = result.Requires2FA,
                expiresIn = result.ExpiresIn
            });
        }

        // Admin 2FA Verification
        [HttpPost("admin/verify-2fa")]
        [Authorize]
        public async Task<IActionResult> VerifyAdmin2FA([FromBody] Verify2FADto dto)
        {
            var result = await _authService.VerifyAdmin2FAAsync(dto);
            if (!result.Success) return Unauthorized(result.Message);
            
            return Ok(new
            {
                token = result.Token,
                user = result.User
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var result = await _authService.ForgotPasswordAsync(dto);
            if (!result) return BadRequest();
            return Ok(new { message = "Password reset email sent" });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            if (!result) return BadRequest();
            return Ok(new { message = "Password reset successfully" });
        }

        [HttpGet("profile")]
[Authorize]
public async Task<IActionResult> GetProfile()
{
    var profile = await _authService.GetProfileAsync();
    return Ok(profile);
}

[HttpPut("profile")]
[Authorize]
public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
{
    var result = await _authService.UpdateProfileAsync(dto);
    if (!result) return BadRequest("Failed to update profile");
    
    // يمكن إرجاع البيانات المحدثة
    var updatedProfile = await _authService.GetProfileAsync();
    return Ok(new 
    { 
        message = "Profile updated successfully", 
        profile = updatedProfile 
    });
}
    }
}