// في مجلد Luxe.Api/Entities/User.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Username { get; set; }
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }
        
        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }
        
        [StringLength(50)]
        public string Role { get; set; } = "User";
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? LastLogin { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        [StringLength(500)]
        public string RefreshToken { get; set; }
        
        public DateTime? RefreshTokenExpiryTime { get; set; }
        
        // علاقة مع UserProfile (إذا كان موجوداً)
        public int? UserProfileId { get; set; }
        public virtual UserProfile UserProfile { get; set; }
    }
}