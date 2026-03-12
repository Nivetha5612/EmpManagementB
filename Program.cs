using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.Repositories;
using EmployeeTaskManagement.Repositories.Interfaces;
using EmployeeTaskManagement.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DATABASE
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// REPOSITORIES
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// SIGNALR
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

var app = builder.Build();


// SWAGGER
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee Task API v1");
    c.RoutePrefix = "swagger";
});

// CORS
app.UseCors("AllowReact");

// HTTPS REDIRECTION (missing earlier)
app.UseHttpsRedirection();


app.UseAuthorization();

app.MapControllers();

// SIGNALR HUB
app.MapHub<TaskHub>("/taskHub");

app.Run();