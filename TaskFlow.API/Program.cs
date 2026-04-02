using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.API.Hubs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Enums;
using TaskFlow.Core.Interfaces;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Database (InMemory for development)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TaskFlowDb"));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        // SignalR JWT support
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/tasks"))
                    context.Token = accessToken;
                return Task.CompletedTask;
            }
        };
    });

// SignalR
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddProblemDetails();

var app = builder.Build();

// Global error handler
app.UseExceptionHandler(err => err.Run(async context =>
{
    context.Response.ContentType = "application/json";
    var ex = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    context.Response.StatusCode = ex switch
    {
        UnauthorizedAccessException => 401,
        KeyNotFoundException => 404,
        InvalidOperationException => 400,
        _ => 500
    };
    await context.Response.WriteAsJsonAsync(new { message = ex?.Message ?? "An error occurred" });
}));

// Seed demo data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Users.Any())
    {
        var pritam = new User { FullName = "Pritam Chavan", Email = "pritam@taskflow.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456") };
        var mayuri = new User { FullName = "Mayuri Kawar", Email = "mayuri@taskflow.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456") };
        var shivani = new User { FullName = "Shivani Patil", Email = "shivani@taskflow.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456") };
        db.Users.AddRange(pritam, mayuri, shivani);
        db.SaveChanges();

        var project = new Project { Name = "ShopEase E-Commerce", Description = "Full-stack e-commerce platform", CreatedByUserId = pritam.Id };
        db.Projects.Add(project);
        db.SaveChanges();

        db.ProjectMembers.AddRange(
            new ProjectMember { ProjectId = project.Id, UserId = pritam.Id, Role = ProjectRole.Admin },
            new ProjectMember { ProjectId = project.Id, UserId = mayuri.Id, Role = ProjectRole.Manager },
            new ProjectMember { ProjectId = project.Id, UserId = shivani.Id, Role = ProjectRole.Member }
        );
        db.SaveChanges();

        var p = project.Id;
        var tasks = new[]
        {
            // Done - 10 tasks
            new TaskItem { Title = "Setup project structure", Description = "Initialize Clean Architecture with 4 layers", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = pritam.Id },
            new TaskItem { Title = "Design database schema", Description = "Create ERD and define all entities with relationships", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = mayuri.Id },
            new TaskItem { Title = "Setup EF Core with SQL Server", Description = "Configure DbContext, migrations, and seed data", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = pritam.Id },
            new TaskItem { Title = "Implement JWT authentication", Description = "Register, login endpoints with token generation", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.Urgent, ProjectId = p, AssignedToUserId = pritam.Id },
            new TaskItem { Title = "User registration & validation", Description = "Email uniqueness, password hashing, input validation", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = shivani.Id },
            new TaskItem { Title = "Product model & CRUD APIs", Description = "Create, read, update, delete products with categories", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = shivani.Id },
            new TaskItem { Title = "Category management API", Description = "CRUD for categories with subcategory support", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.Medium, ProjectId = p, AssignedToUserId = mayuri.Id },
            new TaskItem { Title = "Role-based access control", Description = "Admin and Customer roles with authorization policies", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.Urgent, ProjectId = p, AssignedToUserId = pritam.Id },
            new TaskItem { Title = "Product search & filtering", Description = "Search by name, filter by category, price range, sorting", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.Medium, ProjectId = p, AssignedToUserId = mayuri.Id },
            new TaskItem { Title = "Swagger API documentation", Description = "Setup Swagger with JWT bearer auth support", Status = TaskFlow.Core.Enums.TaskStatus.Done, Priority = TaskPriority.Low, ProjectId = p, AssignedToUserId = shivani.Id },

            // Review - 3 tasks
            new TaskItem { Title = "Shopping cart API", Description = "Add to cart, update quantity, remove items, stock validation", Status = TaskFlow.Core.Enums.TaskStatus.Review, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = mayuri.Id },
            new TaskItem { Title = "Order placement flow", Description = "Create order from cart, calculate totals, reduce stock", Status = TaskFlow.Core.Enums.TaskStatus.Review, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = shivani.Id },
            new TaskItem { Title = "Address management API", Description = "CRUD for user addresses with pincode auto-fill", Status = TaskFlow.Core.Enums.TaskStatus.Review, Priority = TaskPriority.Medium, ProjectId = p, AssignedToUserId = pritam.Id },

            // InProgress - 4 tasks
            new TaskItem { Title = "Order status management", Description = "Update order status with validation flow", Status = TaskFlow.Core.Enums.TaskStatus.InProgress, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = shivani.Id },
            new TaskItem { Title = "Admin dashboard API", Description = "Stats, revenue, order analytics, top products", Status = TaskFlow.Core.Enums.TaskStatus.InProgress, Priority = TaskPriority.Medium, ProjectId = p, AssignedToUserId = pritam.Id },
            new TaskItem { Title = "Admin order management", Description = "View all orders, update status, filter by date/status", Status = TaskFlow.Core.Enums.TaskStatus.InProgress, Priority = TaskPriority.Medium, ProjectId = p, AssignedToUserId = mayuri.Id },
            new TaskItem { Title = "Angular frontend - Auth pages", Description = "Login, register, forgot password UI with validation", Status = TaskFlow.Core.Enums.TaskStatus.InProgress, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = pritam.Id },

            // Todo - 4 tasks
            new TaskItem { Title = "Payment gateway integration", Description = "Integrate Razorpay for online payments", Status = TaskFlow.Core.Enums.TaskStatus.Todo, Priority = TaskPriority.Urgent, ProjectId = p, AssignedToUserId = mayuri.Id, DueDate = DateTime.UtcNow.AddDays(5) },
            new TaskItem { Title = "Email notifications", Description = "Order confirmation, status update, welcome emails", Status = TaskFlow.Core.Enums.TaskStatus.Todo, Priority = TaskPriority.Medium, ProjectId = p, AssignedToUserId = shivani.Id, DueDate = DateTime.UtcNow.AddDays(7) },
            new TaskItem { Title = "Angular frontend - Product pages", Description = "Product listing, detail, search, cart UI", Status = TaskFlow.Core.Enums.TaskStatus.Todo, Priority = TaskPriority.High, ProjectId = p, AssignedToUserId = pritam.Id, DueDate = DateTime.UtcNow.AddDays(3) },
            new TaskItem { Title = "Deploy to Azure", Description = "Setup CI/CD and deploy to Azure App Service", Status = TaskFlow.Core.Enums.TaskStatus.Todo, Priority = TaskPriority.Low, ProjectId = p, AssignedToUserId = mayuri.Id, DueDate = DateTime.UtcNow.AddDays(14) },
        };
        db.TaskItems.AddRange(tasks);
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<TaskHub>("/hubs/tasks");

app.Run();
