using TaskManagement.Features;
using TaskManagement.Features.Auth.DTOs;
using TaskManagement.Features.Auth.Services;

namespace TaskManagement.Features.Auth.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var auth = endpoints.MapGroup("/api/auth").WithTags("Authentication");

        auth.MapPost("/register", async (RegisterRequest input, AuthService service) =>
        {
            var errors = RequestValidation.Validate(input);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var result = await service.RegisterAsync(input);
            return !result
                ? Results.Conflict(new { message = "An account with this email already exists." })
                : Results.Json(
                    new { message = "Account created. Please sign in." },
                    statusCode: StatusCodes.Status201Created);
        });

        auth.MapPost("/login", async (LoginRequest input, AuthService service) =>
        {
            var errors = RequestValidation.Validate(input);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var result = await service.LoginAsync(input);
            return result is null
                ? Results.Json(
                    new { message = "Invalid email or password." },
                    statusCode: StatusCodes.Status401Unauthorized)
                : Results.Ok(result);
        });

        return endpoints;
    }
}
