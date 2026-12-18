using TaskManagement.Features;
using TaskManagement.Features.Tasks.DTOs;
using TaskManagement.Features.Tasks.Services;

namespace TaskManagement.Features.Tasks.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var tasks = endpoints.MapGroup("/api/tasks")
            .WithTags("Tasks")
            .RequireAuthorization();

        tasks.MapGet("", async (
            TaskService service,
            int page = 1,
            int pageSize = 20,
            string? search = null,
            string? status = null,
            int? projectId = null) =>
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return Results.BadRequest(
                    "Page must be positive and pageSize must be between 1 and 100.");
            }

            return Results.Ok(await service.GetAllAsync(page, pageSize, search, status, projectId));
        });

        tasks.MapPost("", async (CreateTaskDto input, TaskService service) =>
        {
            var errors = RequestValidation.Validate(input);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var task = await service.CreateAsync(input);
            return task is null
                ? Results.BadRequest(new { message = "The specified project does not exist." })
                : Results.Json(task, statusCode: StatusCodes.Status201Created);
        });

        tasks.MapPut("/{id:int}", async (int id, UpdateTaskDto input, TaskService service) =>
        {
            var errors = RequestValidation.Validate(input);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var task = await service.UpdateAsync(id, input);
            return task is null ? Results.NotFound() : Results.Ok(task);
        });

        tasks.MapDelete("/{id:int}", async (int id, TaskService service) =>
            await service.DeleteAsync(id) ? Results.NoContent() : Results.NotFound());

        return endpoints;
    }
}
