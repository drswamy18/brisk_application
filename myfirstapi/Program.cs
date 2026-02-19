using LoginApi.Data;
using Microsoft.EntityFrameworkCore;
using ProductApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Product API", Version = "v1" });
});

// Add DbContext with LocalDB (SQL Server Express)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        @"Server=(localdb)\mssqllocaldb;Database=ProductDb;Trusted_Connection=True;TrustServerCertificate=True;",
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()
    ));

builder.Services.AddDbContext<LoginDbContext>(options =>
    options.UseSqlServer(
        @"Server=(localdb)\mssqllocaldb;Database=LoginDb;Trusted_Connection=True;TrustServerCertificate=True;",
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()
    ));

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    try
    {
        var appDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var loginDbContext = scope.ServiceProvider.GetRequiredService<LoginDbContext>();
        
        // Ensure databases are created and apply pending migrations
        appDbContext.Database.EnsureCreated();
        loginDbContext.Database.EnsureCreated();
        
        Console.WriteLine("✅ Databases created successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error creating database: {ex.Message}");
        Console.WriteLine("Please ensure LocalDB is installed and running.");
        Console.WriteLine("Install LocalDB from: https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();