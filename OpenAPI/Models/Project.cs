namespace OpenAPI.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int OwnerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpectedStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public decimal Budget { get; set; }

        public ICollection<ProjectTask> ProjectTasks { get; set; }=new HashSet<ProjectTask>();
    }
}
