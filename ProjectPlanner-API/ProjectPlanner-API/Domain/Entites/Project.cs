namespace ProjectPlanner_API.Domain.Entites
{
    public class Project
    {
        public  Guid Id { get; set; }
        public required string ProjectTitle { get; set; }
        public string ProjectDescription { get; set; } = string.Empty;
        public string CardColor { get; set; } = string.Empty;

        // Binding Users to Projects 
        public required string UserId { get; set; }
        public required User User { get; set; }

        

        // Sections in Project
        public ICollection<Section> Sections { get; set; } =  new List<Section>();
        
    }
}
