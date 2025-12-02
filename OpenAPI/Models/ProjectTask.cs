using OpenAPI.Enums;

namespace OpenAPI.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int ProjectId { get; set; }
        public int AssignedUserId { get; set; }
        public ProjectTaskStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public Project Project { get; set; } = null!;
    }
}
