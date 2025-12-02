using OpenAPI.Request;
using OpenAPI.Responses;

namespace OpenAPI.Services;

public interface IProjectService
{
    Task AssignUserToTaskAsync(int projectId, int taskId, AssignUserToTaskRequest request, int currentUserId);
    Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest request, int currentUserId);
    Task<ProjectTaskResponse> CreateTaskAsync(int projectId, CreateTaskRequest request, int currentUserId);
    Task DeleteProjectAsync(int projectId, int currentUserId);
    Task DeleteTaskAsync(int projectId, int taskId, int currentUserId);
    Task EndProjectAsync(int projectId, int currentUserId);
    Task<ProjectResponse?> GetProjectAsync(int projectId);
    Task<List<ProjectResponse>> GetProjectsAsync();
    Task<ProjectTaskResponse> GetTaskAsync(int projectId, int taskId);
    Task ManageBudgetAsync(int projectId, UpdateBudgetRequest request, int currentUserId);
    Task UpdateProjectAsync(int projectId, UpdateProjectRequest request, int currentUserId);
    Task UpdateTaskAsync(int projectId, int taskId, UpdateTaskRequest request, int currentUserId);
    Task UpdateTaskStatusAsync(int projectId, int taskId, UpdateTaskStatusRequest request, int currentUserId);
}
