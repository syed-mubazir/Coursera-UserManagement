using System.ComponentModel.DataAnnotations;
using UserManagementApi.Middleware;
using UserManagementApi.Models;
using UserManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IUserService, InMemoryUserService>();

var app = builder.Build();

// Middleware pipeline: centralized error handling + request timing/logging first
app.UseMiddleware<RequestLoggingAndExceptionMiddleware>();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/users", (IUserService userService) =>
    Results.Ok(userService.GetAll()));

app.MapGet("/api/users/{id:int}", (int id, IUserService userService) =>
{
    var user = userService.GetById(id);
    return user is not null ? Results.Ok(user) : Results.NotFound(new { message = $"User {id} not found." });
});

app.MapPost("/api/users", (CreateUserRequest request, IUserService userService) =>
{
    var errors = ValidateObject(request);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var (created, error) = userService.Create(request);
    if (error is not null)
        return Results.Conflict(new { message = error });

    return Results.Created($"/api/users/{created!.Id}", created);
});

app.MapPut("/api/users/{id:int}", (int id, UpdateUserRequest request, IUserService userService) =>
{
    var errors = ValidateObject(request);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var (updated, error, notFound) = userService.Update(id, request);
    if (notFound)
        return Results.NotFound(new { message = $"User {id} not found." });

    if (error is not null)
        return Results.Conflict(new { message = error });

    return Results.Ok(updated);
});

app.MapDelete("/api/users/{id:int}", (int id, IUserService userService) =>
{
    var deleted = userService.Delete(id);
    return deleted ? Results.NoContent() : Results.NotFound(new { message = $"User {id} not found." });
});

app.Run();

static Dictionary<string, string[]> ValidateObject<T>(T model) where T : class
{
    var validationContext = new ValidationContext(model);
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(model, validationContext, results, validateAllProperties: true);

    return results
        .GroupBy(r => r.MemberNames.FirstOrDefault() ?? "General")
        .ToDictionary(
            g => g.Key,
            g => g.Select(r => r.ErrorMessage ?? "Invalid value.").ToArray()
        );
}