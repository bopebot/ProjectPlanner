namespace ProjectPlanner_API.Domain.Entites
{
    public class Section
    {
        public Guid Id { get; set; }
        public required string SectionTitle { get; set; }
        
        // Relationship with Project 
        public Guid ProjectId { get; set; }
        public required Project Project { get; set; }


        /// Relationship with Task
        public ICollection<Subtask> Subtasks { get; set; } = new List<Subtask>();
        
    }
}
