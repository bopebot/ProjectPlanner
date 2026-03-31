using Microsoft.EntityFrameworkCore;
using ProjectPlanner_API.Infrastructure.Data;
using ProjectPlanner_API.Domain.Entites;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnections"));
});

// Auth
builder.Services.AddAuthorization();

var app = builder.Build();

// Identity endpoints
app.MapIdentityApi<User>();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.Run();
