
using KafkaLearning.Auth.API.Data;
using KafkaLearning.Auth.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database connection
var connectionStringBuilder = new SqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("IdentityDb"));

connectionStringBuilder.Password =
    builder.Configuration["SqlServerPassword"]
    ?? throw new InvalidOperationException("SQL Server password is missing.");

// Register Entity Framework Core
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(connectionStringBuilder.ConnectionString));

builder.Services.AddDataProtection();

// Register ASP.NET Core Identity
builder.Services
    .AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<AuthDbContext>()
    .AddDefaultTokenProviders();

// Register application services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
