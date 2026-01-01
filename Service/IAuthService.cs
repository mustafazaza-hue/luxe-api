using Luxe.Api.DTOs;

namespace Luxe.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> CustomerLoginAsync(CustomerLoginDto dto);
        Task<AuthResponseDto> CustomerSignupAsync(CustomerSignupDto dto);
        Task<AuthResponseDto> AdminLoginAsync(AdminLoginDto dto);
        Task<AuthResponseDto> VerifyAdmin2FAAsync(Verify2FADto dto);
        Task LogoutAsync();
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<bool> ResetPasswordAsync(ResetPasswordDto dto);
        Task<UserProfileDto> GetProfileAsync();
        Task<bool> UpdateProfileAsync(UpdateProfileDto dto);
    }

    public class AuthService : IAuthService
    {
        // 🔐 تعريف رموز 2FA ثابتة للتنمية
        private const string DEVELOPMENT_2FA_CODE = "123456";
        private const string DEV_ADMIN_EMAIL = "admin@luxury.com";
        private const string DEV_ADMIN_PASSWORD = "admin123";
        
        public Task<AuthResponseDto> CustomerLoginAsync(CustomerLoginDto dto) 
        {
            // Simulate successful login
            var response = new AuthResponseDto
            {
                Success = true,
                Message = "Login successful",
                Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c",
                User = new UserProfileDto
                {
                    Id = "1",
                    FirstName = "John",
                    LastName = "Doe",
                    Email = dto.Email,
                    Phone = "0123456789",
                    Role = "Customer",
                    AvatarUrl = null,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    LastLogin = DateTime.UtcNow,
                    IsActive = true
                },
                Requires2FA = false,
                ExpiresIn = 3600 // 1 hour in seconds
            };
            return Task.FromResult(response);
        }

        public Task<AuthResponseDto> CustomerSignupAsync(CustomerSignupDto dto) 
        {
            // Simulate successful signup
            var response = new AuthResponseDto
            {
                Success = true,
                Message = "Registration successful",
                Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIyMjIyMjIyMjIyIiwibmFtZSI6Ik5ldyBVc2VyIiwiaWF0IjoxNTE2MjM5MDIyfQ.5fH5hJ7v4kL9g8hJ3kL2pOqW8eR2tY6uI7zVx1c3b4m",
                User = new UserProfileDto
                {
                    Id = Guid.NewGuid().ToString(),
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Role = "Customer",
                    AvatarUrl = null,
                    CreatedAt = DateTime.UtcNow,
                    LastLogin = DateTime.UtcNow,
                    IsActive = true
                },
                Requires2FA = false,
                ExpiresIn = 3600
            };
            return Task.FromResult(response);
        }

        public Task<AuthResponseDto> AdminLoginAsync(AdminLoginDto dto) 
        {
            // 🔧 إضافة تحسين للتنمية
            Console.WriteLine($"🔐 Admin login attempt: {dto.Email}");
            
            // في التنمية، تجاوز 2FA إذا كانت بيانات الاعتماد الافتراضية
            if (dto.Email == DEV_ADMIN_EMAIL && dto.Password == DEV_ADMIN_PASSWORD)
            {
                Console.WriteLine("✅ Using development admin credentials - bypassing 2FA");
                
                var response = new AuthResponseDto
                {
                    Success = true,
                    Message = "Development login successful",
                    Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMDAxMDAxMDAxIiwibmFtZSI6IkRldiBBZG1pbiIsInJvbGUiOiJBZG1pbiIsImlhdCI6MTUxNjIzOTAyMn0.abc123def456",
                    User = new UserProfileDto
                    {
                        Id = "100",
                        FirstName = "Development",
                        LastName = "Admin",
                        Email = dto.Email,
                        Phone = "01112223344",
                        Role = "Admin",
                        AvatarUrl = null,
                        CreatedAt = DateTime.UtcNow.AddMonths(-6),
                        LastLogin = DateTime.UtcNow,
                        IsActive = true
                    },
                    Requires2FA = false, // ⭐ تغيير من true إلى false للتطوير
                    ExpiresIn = 7200
                };
                return Task.FromResult(response);
            }
            
            // Simulate admin login with 2FA requirement
            var defaultResponse = new AuthResponseDto
            {
                Success = true,
                Message = "2FA code sent to your email",
                Token = null,
                User = null,
                Requires2FA = true,
                ExpiresIn = 300 // 5 minutes for 2FA
            };
            return Task.FromResult(defaultResponse);
        }

        public Task<AuthResponseDto> VerifyAdmin2FAAsync(Verify2FADto dto) 
        {
            // 🔧 إضافة رمز ثابت للتنمية
            Console.WriteLine($"🔐 2FA Verification for: {dto.Email}");
            Console.WriteLine($"📝 Code entered: {dto.Code}");
            
            // قائمة بالرموز المقبولة للتنمية
            var devCodes = new[] { "123456", "000000", "111111", "999999", "123123", "654321" };
            
            // التحقق من الرموز الثابتة للتنمية
            if (devCodes.Contains(dto.Code))
            {
                Console.WriteLine($"✅ Development 2FA code accepted: {dto.Code}");
                
                var response = new AuthResponseDto
                {
                    Success = true,
                    Message = $"2FA verification successful (Development Mode - Used: {dto.Code})",
                    Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMDAxMDAxMDAxIiwibmFtZSI6IkRldiBBZG1pbiIsInJvbGUiOiJBZG1pbiIsImlhdCI6MTUxNjIzOTAyMn0.dev_mode_token_" + DateTime.Now.Ticks,
                    User = new UserProfileDto
                    {
                        Id = "100",
                        FirstName = "Development",
                        LastName = "Admin",
                        Email = (string)dto.Email,
                        Phone = "01112223344",
                        Role = "Admin",
                        AvatarUrl = null,
                        CreatedAt = DateTime.UtcNow.AddMonths(-6),
                        LastLogin = DateTime.UtcNow,
                        IsActive = true
                    },
                    Requires2FA = false,
                    ExpiresIn = 7200
                };
                return Task.FromResult(response);
            }
            
            // إذا لم يكن الرمز صحيحاً
            Console.WriteLine($"❌ Invalid 2FA code: {dto.Code}");
            Console.WriteLine($"💡 Valid development codes: {string.Join(", ", devCodes)}");
            
            return Task.FromResult(new AuthResponseDto
            {
                Success = false,
                Message = $"Invalid 2FA code. Try one of: {string.Join(", ", devCodes)}",
                Token = null,
                User = null,
                Requires2FA = true,
                ExpiresIn = 0
            });
        }

        public Task LogoutAsync() 
        {
            // Simulate logout (in real app, invalidate token)
            return Task.CompletedTask;
        }

        public Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto) 
        {
            // Simulate password reset request
            return Task.FromResult(true);
        }

        public Task<bool> ResetPasswordAsync(ResetPasswordDto dto) 
        {
            // Simulate password reset
            return Task.FromResult(true);
        }

        public Task<UserProfileDto> GetProfileAsync() 
        {
            // Simulate getting user profile
            var profile = new UserProfileDto
            {
                Id = "1",
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "0123456789",
                Role = "Customer",
                AvatarUrl = "https://example.com/avatar.jpg",
                CreatedAt = DateTime.UtcNow.AddMonths(-3),
                LastLogin = DateTime.UtcNow.AddHours(-2),
                IsActive = true
            };
            return Task.FromResult(profile);
        }

        public Task<bool> UpdateProfileAsync(UpdateProfileDto dto) 
        {
            // Simulate profile update
            return Task.FromResult(true);
        }
    }
}