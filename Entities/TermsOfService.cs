// Entities/TermsOfService.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Luxe.Api.Entities
{
    public class TermsOfService
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(10000)]
        public string Content { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Version { get; set; } = string.Empty;

        // ✅ FIX: Changed from object to DateTime
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
        public bool RequireAcceptance { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}