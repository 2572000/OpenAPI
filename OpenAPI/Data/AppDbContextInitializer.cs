using OpenAPI.Models;

namespace OpenAPI.Data
{
    public class AppDbContextInitializer
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            if (context.Projects.Any()) return;

            var ecommerce = new Project
            {
                Name = "E-Commerce Platform",
                Description = "Online shopping system with cart, checkout, and payment.",
                ExpectedStartDate = DateTime.UtcNow,
                OwnerId = 1,
                CreatedAt = DateTime.UtcNow,
                ProjectTasks = new List<ProjectTask>
            {
                new() { AssignedUserId = 2, Title = "Design product catalog", CreatedAt = DateTime.UtcNow  },
                new() { AssignedUserId = 2, Title = "Implement shopping cart", CreatedAt = DateTime.UtcNow },
                new() { AssignedUserId = 2, Title = "Add payment gateway", CreatedAt = DateTime.UtcNow },
                new() { AssignedUserId = 2, Title = "Set up user authentication", CreatedAt = DateTime.UtcNow },
                new() { AssignedUserId = 2, Title = "Deploy initial version", CreatedAt = DateTime.UtcNow }
            }
            };

            context.Projects.AddRange(ecommerce);

            await context.SaveChangesAsync();
        }
    }
}
