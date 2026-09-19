using KafkaLearning.InventoryService;
using KafkaLearning.InventoryService.Data;
using KafkaLearning.InventoryService.Repositories;
using KafkaLearning.InventoryService.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

//var connectionString =
//    "Server=localhost,1433;Database=KafkaLearningInventory;User Id=sa;Password=Shubh@m9096;TrustServerCertificate=True;";

var connectionStringBuilder = new SqlConnectionStringBuilder
{
    DataSource = "127.0.0.1,1433",
    InitialCatalog = "KafkaLearningInventory",
    UserID = "sa",
    Password = builder.Configuration["SqlServerPassword"],
    TrustServerCertificate = true
};

var connectionString = connectionStringBuilder.ConnectionString;

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
using (var scope = host.Services.CreateScope())
{
    var dbContext =
        scope.ServiceProvider
            .GetRequiredService<InventoryDbContext>();

    InventoryDbInitializer.Initialize(dbContext);
}
host.Run();