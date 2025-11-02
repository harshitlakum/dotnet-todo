using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TodoApi.Data;
using TodoApi.Models;

var builder = WebApplication.CreateBuilder(args);

// EF Core (SQLite)
builder.Services.AddDbContext<TodoDb>(opts =>
    opts.UseSqlite(builder.Configuration.GetConnectionString("Todo")));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Todo API", Version = "v1" }));

var app = builder.Build();

// No HTTPS redirect for local simplicity
// app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(c =>
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API v1"));

// Health
app.MapGet("/healthz", () => Results.Ok(new { ok = true }));

// CRUD
app.MapGet("/api/todos", async (TodoDb db) =>
    await db.Todos.OrderBy(t => t.Id).ToListAsync());

app.MapGet("/api/todos/{id:int}", async (int id, TodoDb db) =>
    await db.Todos.FindAsync(id) is { } t ? Results.Ok(t) : Results.NotFound());

app.MapPost("/api/todos", async (Todo todo, TodoDb db) =>
{
    if (string.IsNullOrWhiteSpace(todo.Title))
        return Results.BadRequest("Title required");
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

app.MapPut("/api/todos/{id:int}", async (int id, Todo update, TodoDb db) =>
{
    var t = await db.Todos.FindAsync(id);
    if (t is null) return Results.NotFound();
    if (!string.IsNullOrWhiteSpace(update.Title)) t.Title = update.Title;
    t.Done = update.Done;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/todos/{id:int}", async (int id, TodoDb db) =>
{
    var t = await db.Todos.FindAsync(id);
    if (t is null) return Results.NotFound();
    db.Todos.Remove(t);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Ensure DB/migrations applied on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoDb>();
    db.Database.Migrate();
}

app.Run();
