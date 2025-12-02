namespace OpenAPI.Request;

/// <summary>
/// Represents the request to assign a user to a task.
/// </summary>
public class AssignUserToTaskRequest
{
    /// <summary>
    /// Gets or sets the ID of the user to assign.
    /// </summary>
    public int UserId { get; set; }
}