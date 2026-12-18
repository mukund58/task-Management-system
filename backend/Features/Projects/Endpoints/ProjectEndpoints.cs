using TaskManagement.Features;
using TaskManagement.Features.Projects.DTOs;
using TaskManagement.Features.Projects.Services;
using System.Security.Claims;

namespace TaskManagement.Features.Projects.Endpoints;

public static class ProjectEndpoints
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var projects = endpoints.MapGroup("/api/projects")
            .WithTags("Projects")
            .RequireAuthorization();

        projects.MapGet("", async (ClaimsPrincipal user, ProjectService service) =>
        {
            var userId = AuthenticatedUser.GetId(user);
            return userId is null
                ? Results.Unauthorized()
                : Results.Ok(await service.GetAllAsync(userId.Value));
        });

        projects.MapGet("/{id:int}", async (int id, ClaimsPrincipal user, ProjectService service) =>
        {
            var userId = AuthenticatedUser.GetId(user);
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            var project = await service.GetByIdAsync(id, userId.Value);
            return project is null ? Results.NotFound() : Results.Ok(project);
        })
        .WithName("GetProjectById");

        projects.MapPost("", async (
            CreateProjectDto input,
            ClaimsPrincipal user,
            ProjectService service) =>
        {
            var errors = RequestValidation.Validate(input);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var userId = AuthenticatedUser.GetId(user);
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            var project = await service.CreateAsync(input, userId.Value);
            return Results.CreatedAtRoute("GetProjectById", new { id = project.Id }, project);
        });

        return endpoints;
    }
}
