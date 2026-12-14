
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SendMailApi.Models;
using SendMailApi.Services;
using SendMailApi.Services.Interfaces;

namespace SendMailApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<SendMailContext>(options =>
            {
                options.UseMySQL(builder.Configuration.GetConnectionString("Mysql")!);
            });

            builder.Services.AddScoped<ISend,Send>();

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
