using FluentValidation;
using FluentValidation.AspNetCore;
using Library.Application.Interfaces;
using Library.Application.Services;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add EF Core DbContext (use DefaultConnection or a sensible local fallback)
var connection = builder.Configuration.GetConnectionString("DefaultConnection")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;MultipleActiveResultSets=true";
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(connection));

// Register infrastructure repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBorrowRepository, BorrowRepository>();

// Register application services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IBorrowService, BorrowService>();

// Register FluentValidation: scan assembly for validators and enable automatic validation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Library.Application.Validators.CreateBookRequestValidator>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),

            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();

// Add controllers for MVC-style controllers (AuthController)
builder.Services.AddControllers();

// Minimal wiring so solution builds and tests can reference Program
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply migrations and seed data (admin user password taken from environment variable "ADMIN_PASSWORD")
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<LibraryDbContext>();

    // Apply pending migrations (safe in dev/test; adjust for production)
    db.Database.Migrate();

    // Seed admin user
    var userRepo = services.GetRequiredService<IUserRepository>();
    var adminUserName = builder.Configuration["AdminUserName"] ?? "admin";
    var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? builder.Configuration["AdminPassword"];

    if (!string.IsNullOrEmpty(adminPassword))
    {
        var adminExisting = await userRepo.GetByUserNameAsync(adminUserName);
        if (adminExisting == null)
        {
            var adminUser = new Library.Domain.Entities.User
            {
                UserName = adminUserName,
                Role = "Admin",
                // Hash password using helper
                PasswordHash = Library.Application.Services.AuthService_Helper.HashPassword(adminPassword)
            };

            await userRepo.CreateAsync(adminUser);
        }
    }

    // Seed 5 sample books if none exist
    if (!await db.Books.AnyAsync())
    {
        var samples = new[]
        {
            new Library.Domain.Entities.Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", TotalCopies = 3, CopiesAvailable = 3 },
            new Library.Domain.Entities.Book { Title = "1984", Author = "George Orwell", TotalCopies = 4, CopiesAvailable = 4 },
            new Library.Domain.Entities.Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", TotalCopies = 2, CopiesAvailable = 2 },
            new Library.Domain.Entities.Book { Title = "Moby Dick", Author = "Herman Melville", TotalCopies = 1, CopiesAvailable = 1 },
            new Library.Domain.Entities.Book { Title = "Pride and Prejudice", Author = "Jane Austen", TotalCopies = 3, CopiesAvailable = 3 }
        };

        await db.Books.AddRangeAsync(samples);
        await db.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Ok(new { Status = "Library API", Version = "0.1" }));



// Map controllers (AuthController)
app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();

app.Run();

// Make Program discoverable by WebApplicationFactory in integration tests
public partial class Program { }



