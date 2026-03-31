namespace ProjectPlanner_API.Domain.Entites
{
    public class Subtask
    {
        public Guid Id { get; set; }
        public required string TaskName { get; set; }
        public bool Status { get; set; } = false;

        // RelationShip with Section  
        public Guid SectionId { get; set; }
        public required Section Section { get; set; }
    }
}
