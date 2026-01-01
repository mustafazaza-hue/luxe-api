namespace Luxe.Api.Entities
{
    public class UserPaymentMethod
    {
        public int Id { get; set; }
        public int UserProfileId { get; set; }
        public string Type { get; set; } // Credit Card, PayPal, etc.
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string ExpiryDate { get; set; }
        public bool IsDefault { get; set; }
        
        public UserProfile UserProfile { get; set; }
    }
}