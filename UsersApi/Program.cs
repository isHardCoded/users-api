using Microsoft.EntityFrameworkCore;
using UsersApi.Data;
using UsersApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(
    (opt) => opt.UseInMemoryDatabase("UsersList")
);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/users", async (AppDbContext db) =>
{
    List<User> users = await db.Users.ToListAsync();

    if (users.Count == 0)
    {
        return Results.NotFound("No users found");
    }

    return Results.Ok(users);
});

app.MapPost("/users", async (AppDbContext db, User user) =>
{
    db.Add(user);
    await db.SaveChangesAsync();

    return Results.Created($"/users/{user.Id}", user);
});

app.MapPut("/users/{id}", async (int id, AppDbContext db, User newUser) =>
{
    var user = await db.Users.FindAsync(id);

    if (user is null) return Results.NotFound();

    user.FirstName = newUser.FirstName;
    user.LastName = newUser.LastName;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/users/{id}", async (int id, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(id);

    if (user is null) return Results.NotFound();

    db.Users.Remove(user);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();
