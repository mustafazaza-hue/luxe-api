namespace Luxe.Api.Entities
{
    public class AdminPermission
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
        public bool IsActive { get; set; } = true;
    }
}