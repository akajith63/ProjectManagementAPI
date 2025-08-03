namespace ProjectManagementAPI.Models
{
    public enum UserRole
    {
        Admin,
        ProjectManager,
        Developer,
        Viewer
    }

    public enum ProjectStatus
    {
        NotStarted,
        InProgress,
        Completed
    }

    public enum TaskStatus
    {
        Todo,
        InProgress,
        Done
    }
}
