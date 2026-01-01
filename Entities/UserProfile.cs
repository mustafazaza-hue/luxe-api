// Entities/UserProfile.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Luxe.Api.Entities
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(50)]
        public string? MembershipStatus { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalSpent { get; set; }

        public int TotalOrders { get; set; }
        public int WishlistCount { get; set; }

        // ✅ FIX: Changed from object to DateTime
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; } = true;
        public bool EmailVerified { get; set; }
        public bool PhoneVerified { get; set; }

        // Navigation Properties
        public virtual ICollection<UserAddress>? Addresses { get; set; }
        public virtual ICollection<UserPaymentMethod>? PaymentMethods { get; set; }
    }
}