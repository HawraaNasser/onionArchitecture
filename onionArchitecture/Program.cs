using BL.Dto;
using BL.Repository;
using BL.Service.DepartmentService;
using BL.Service.EmployeeService;
using BL.Service.Taskservice;
using DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace onionArchitecture
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var conString = builder.Configuration.GetConnectionString("DataBase") ??
            throw new InvalidOperationException("Connection string DataBase not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(conString));


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddTransient( typeof(Repository<>));
            builder.Services.AddTransient<IRepository<DepartmentDto>, DepartmentService>();
            builder.Services.AddTransient<IRepository<EmployeeDto>, EmployeeService>();
            builder.Services.AddTransient<IRepository<TaskDto>, TaskService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
