using Microsoft.EntityFrameworkCore;
using PracticeWebApi.DataAccess.Context;
using PracticeWebApi.DataAccess.Repositories;
using PracticeWebApi.Interfaces.IManagers;
using PracticeWebApi.Interfaces.IRepositories;
using PracticeWebApi.Interfaces.IServices;
using PracticeWebApi.Managers;
using PracticeWebApi.Mappings;
using PracticeWebApi.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")!, b =>
             b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers();
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped(typeof(IDepartmentManager), typeof(DepartmentManager));
builder.Services.AddScoped(typeof(IEmployeeManager), typeof(EmployeeManager));

builder.Services.AddScoped(typeof(IDepartmentService), typeof(DepartmentService));
builder.Services.AddScoped(typeof(IEmployeeService), typeof(EmployeeService));
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
