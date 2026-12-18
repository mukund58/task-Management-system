using TaskManagement.Features;
using TaskManagement.Features.Tasks.DTOs;
using TaskManagement.Features.Tasks.Services;
using System.Security.Claims;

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
            ClaimsPrincipal user,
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

            var userId = AuthenticatedUser.GetId(user);
            return userId is null
                ? Results.Unauthorized()
                : Results.Ok(await service.GetAllAsync(
                    page, pageSize, search, status, projectId, userId.Value));
        });

        tasks.MapPost("", async (
            CreateTaskDto input,
            ClaimsPrincipal user,
            TaskService service) =>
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

            var task = await service.CreateAsync(input, userId.Value);
            return task is null
                ? Results.BadRequest(new { message = "The specified project is unavailable." })
                : Results.Json(task, statusCode: StatusCodes.Status201Created);
        });

        tasks.MapPut("/{id:int}", async (
            int id,
            UpdateTaskDto input,
            ClaimsPrincipal user,
            TaskService service) =>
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

            var task = await service.UpdateAsync(id, input, userId.Value);
            return task is null ? Results.NotFound() : Results.Ok(task);
        });

        tasks.MapDelete("/{id:int}", async (
            int id,
            ClaimsPrincipal user,
            TaskService service) =>
        {
            var userId = AuthenticatedUser.GetId(user);
            if (userId is null)
            {
                return Results.Unauthorized();
            }

            return await service.DeleteAsync(id, userId.Value)
                ? Results.NoContent()
                : Results.NotFound();
        });

        return endpoints;
    }
}
