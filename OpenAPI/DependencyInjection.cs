using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenAPI.Data;
using OpenAPI.Exceptions;
using OpenAPI.Identity;
using OpenAPI.OpenAPI.Transformers;
using OpenAPI.Permissions;
using OpenAPI.Services;
using OpenAPI.Validation;
using System.Text;
using System.Text.Json.Serialization;

namespace OpenAPI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection service,IConfiguration configuration)
        {

            service.AddDatabase(configuration)
                .AddCustomProblemDetails()
                .AddCustomApiVersioning()
                .AddExceptionHandling()
                .AddApiDocumentation()
                .AddControllerWithJsonConfiguration()
                .AddValidation()
                .AddJwtAuthentication(configuration)
                .AddAuthorizationPolicies()
                .AddBusinessServices();

            return service;
        }

        public static IServiceCollection AddValidation(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<CreateProjectRequestValidator>();
            return services;
        }

        public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();
            return services;
        }

        public static IServiceCollection AddCustomApiVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                // 🔹 Sets the default API version to 1.0
                // If the client doesn’t specify a version, version 1.0 will be used automatically.
                options.DefaultApiVersion = new ApiVersion(1, 0);

                // 🔹 Assumes the default version when the client does not specify one.
                // Without this, requests without a version would fail.
                options.AssumeDefaultVersionWhenUnspecified = true;

                // 🔹 Adds version information to the API responses.
                // Useful for Swagger or for clients to know which versions are supported.
                options.ReportApiVersions = true;

                // 🔹 Specifies how the API version is read from incoming requests.
                // Here, it reads the version from the URL path (e.g., /api/v1/products).
                options.ApiVersionReader = new UrlSegmentApiVersionReader();  // api/v1/products
            });

            return services;
        }
        public static IServiceCollection AddCustomProblemDetails(this IServiceCollection services)
        {
            services.AddProblemDetails(options =>
            {
                options.CustomizeProblemDetails = (context) =>
                {
                    context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                    context.ProblemDetails.Extensions.Add("requestId", context.HttpContext.TraceIdentifier);
                };
            });

            return services;
        }
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            return services;
        }

        public static IServiceCollection AddControllerWithJsonConfiguration(this IServiceCollection services)
        {
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });
            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false, // TODO: Set to true in production
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)
                    )
                };
            });

            return services;
        }

        public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                // Project Management Permissions
                AddProjectPolicies(options);

                // Task Management Permissions
                AddTaskPolicies(options);
            });

            return services;
        }

        private static void AddProjectPolicies(AuthorizationOptions options)
        {
            options.AddPolicy(Permission.Project.Create,
                policy => policy.RequireClaim("permission", Permission.Project.Create));
            options.AddPolicy(Permission.Project.Read,
                policy => policy.RequireClaim("permission", Permission.Project.Read));
            options.AddPolicy(Permission.Project.Update,
                policy => policy.RequireClaim("permission", Permission.Project.Update));
            options.AddPolicy(Permission.Project.Delete,
                policy => policy.RequireClaim("permission", Permission.Project.Delete));
            options.AddPolicy(Permission.Project.ManageBudget,
                policy => policy.RequireClaim("permission", Permission.Project.ManageBudget));
        }

        private static void AddTaskPolicies(AuthorizationOptions options)
        {
            options.AddPolicy(Permission.Task.Create,
                policy => policy.RequireClaim("permission", Permission.Task.Create));
            options.AddPolicy(Permission.Task.Read,
                policy => policy.RequireClaim("permission", Permission.Task.Read));
            options.AddPolicy(Permission.Task.Update,
                policy => policy.RequireClaim("permission", Permission.Task.Update));
            options.AddPolicy(Permission.Task.Delete,
                policy => policy.RequireClaim("permission", Permission.Task.Delete));
            options.AddPolicy(Permission.Task.AssignUser,
                policy => policy.RequireClaim("permission", Permission.Task.AssignUser));
            options.AddPolicy(Permission.Task.UpdateStatus,
                policy => policy.RequireClaim("permission", Permission.Task.UpdateStatus));
            options.AddPolicy(Permission.Task.Comment,
                policy => policy.RequireClaim("permission", Permission.Task.Comment));
        }

        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<JwtTokenProvider>();
            services.AddScoped<IProjectService, ProjectService>();

            return services;
        }

        public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
        {
            //Versions
            string[] versions = new[] { "v1", "v2" };

            foreach (var version in versions)
            {
                services.AddOpenApi(version, options =>
                {
                    // Versioning config
                    options.AddDocumentTransformer<VersionInfoTransformer>();
                    // Security Scheme config
                    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                    options.AddOperationTransformer<BearerSecuritySchemeTransformer>();
                });
            }
            

            return services;
        }
    }
}
