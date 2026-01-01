namespace Luxe.Api.Entities
{
    public class UserAddress
    {
        public int Id { get; set; }
        public int UserProfileId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public bool IsDefault { get; set; }
        
        // Navigation
        public UserProfile UserProfile { get; set; }
    }
}