using Microsoft.EntityFrameworkCore;
using OpenAPI.Data;
using System.Threading.Tasks;

namespace OpenAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();

            builder.Services.AddApplicationServices(builder.Configuration);

            var app = builder.Build();

            #region Update Migration 

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.Migrate();
            await AppDbContextInitializer.InitializeAsync(context);
            #endregion


            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "Project API V1");
                    options.SwaggerEndpoint("/openapi/v2.json", "Project API V2");

                    options.EnableDeepLinking();
                    options.DisplayRequestDuration();
                    options.EnableFilter();
                });
            }



            app.Run();
        }
    }
}
