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
}


app.Run();
