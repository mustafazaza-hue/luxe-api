namespace Luxe.Api.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Company { get; set; }
        public string MembershipLevel { get; set; } = "Regular";
        public decimal TotalExpenditure { get; set; }
        public bool IsActive { get; set; } = true;
        public string Notes { get; set; }
    }
}