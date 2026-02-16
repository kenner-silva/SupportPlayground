using Microsoft.EntityFrameworkCore;
using SupportPlayground.Api.Data;
using SupportPlayground.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// SQLite database
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=tickets.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    //Seed
        if (!db.Tickets.Any())
    {
        db.Tickets.AddRange(
            new Ticket { Title = "Login fails for some users", Severity = "High" },
            new Ticket { Title = "Slow search results", Severity = "Medium" },
            new Ticket { Title = null, Severity = "Low" } // bug seed
        );
        db.SaveChanges();
    }
}

// Routes
app.MapGet("/health", () => Results.Ok(new { status = "up" }));
app.MapGet("/tickets", async (string? severity, AppDbContext db) =>
{
    IQueryable<Ticket> q = db.Tickets;

    if (!string.IsNullOrWhiteSpace(severity))
        q = q.Where(t => t.Severity == severity); // BUG here

    var list = await q.OrderByDescending(t => t.CreatedAtUtc).ToListAsync();
    return Results.Ok(list);
});
app.MapGet("/tickets/{id:int}", async (int id, AppDbContext db) =>
{
    var t = await db.Tickets.FindAsync(id);
    if (t is null) return Results.NotFound();

    var summary = $"#{t.Id} - {t.Title!.Trim()} ({t.Severity})"; // BUG here
    return Results.Ok(new { ticket = t, summary });
});
app.MapPost("/tickets", async (TicketCreate req, AppDbContext db) =>
{
    var ticket = new Ticket { Title = req.Title, Severity = req.Severity };
    db.Tickets.Add(ticket);
    await db.SaveChangesAsync();

    app.Logger.LogInformation("Created ticket {TicketId} severity {Severity}", ticket.Id, ticket.Severity);
    return Results.Created($"/tickets/{ticket.Id}", ticket);
});

app.Run();



app.Run();
