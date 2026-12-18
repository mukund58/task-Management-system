using TaskManagement.Features;
using TaskManagement.Features.Projects.DTOs;
using TaskManagement.Features.Projects.Services;

namespace TaskManagement.Features.Projects.Endpoints;

public static class ProjectEndpoints
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var projects = endpoints.MapGroup("/api/projects")
            .WithTags("Projects")
            .RequireAuthorization();

        projects.MapGet("", async (ProjectService service) =>
            Results.Ok(await service.GetAllAsync()));

        projects.MapGet("/{id:int}", async (int id, ProjectService service) =>
        {
            var project = await service.GetByIdAsync(id);
            return project is null ? Results.NotFound() : Results.Ok(project);
        })
        .WithName("GetProjectById");

        projects.MapPost("", async (CreateProjectDto input, ProjectService service) =>
        {
            var errors = RequestValidation.Validate(input);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var project = await service.CreateAsync(input);
            return Results.CreatedAtRoute("GetProjectById", new { id = project.Id }, project);
        });

        return endpoints;
    }
}
