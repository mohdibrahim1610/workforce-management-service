using Employee.api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers();
builder.Services.AddDbContext<EmployeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EmpCon")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


var app = builder.Build();
app.UseCors("AllowAll");

// Configure the HTTP request pipeline.

//app.UseHttpsRedirectmion();

app.UseAuthorization();

app.MapControllers();

app.Run();
