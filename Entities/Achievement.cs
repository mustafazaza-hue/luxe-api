using System.ComponentModel.DataAnnotations;

namespace Luxe.Api.Entities
{
    public class UserAchievement
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
        
        [MaxLength(50)]
        public string Value { get; set; } // مثل "5,000+", "25+", "99.8%"
        
        [MaxLength(500)]
        public string Description { get; set; }
        
        [MaxLength(50)]
        public string Icon { get; set; } // مثل: "ar", "users", "globe", "check", "brands"
        
        public int Order { get; set; } = 0;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
    }
}