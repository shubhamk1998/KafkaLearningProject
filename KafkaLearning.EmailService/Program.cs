using KafkaLearning.EmailService;
using KafkaLearning.EmailService.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using KafkaLearning.Application.Interfaces;
using KafkaLearning.EmailService.Repositories;
using KafkaLearning.Application.Services;
using KafkaLearning.EmailService.Services;

var builder = Host.CreateApplicationBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("NotificationsDb")
    ?? throw new InvalidOperationException(
        "NotificationsDb connection string is missing.");

var password = builder.Configuration["SqlServerPassword"]
    ?? throw new InvalidOperationException(
        "SQL Server password is missing from User Secrets.");

var sqlConnectionString =
    new SqlConnectionStringBuilder(connectionString)
    {
        Password = password
    }.ConnectionString;

builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseSqlServer(sqlConnectionString));

builder.Services.AddHostedService<Worker>();

builder.Services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();
builder.Services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

var host = builder.Build();

host.Run();