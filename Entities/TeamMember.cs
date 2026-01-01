
    namespace Luxe.Api.Entities
    {
        public class TeamMember
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Role { get; set; }
            public string Bio { get; set; }
            public string ImageUrl { get; set; }
        }

        public class Achievement
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string IconUrl { get; set; }
        }

        public class SustainabilityPoint
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string IconUrl { get; set; }
        }
    }


