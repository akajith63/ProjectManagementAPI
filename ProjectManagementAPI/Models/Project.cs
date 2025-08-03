namespace ProjectManagementAPI.Models
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid ProjectManagerId { get; set; }
        public List<Guid> DeveloperIds { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public ProjectStatus Status { get; set; }
    }
}
