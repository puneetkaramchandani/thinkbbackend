using Microsoft.EntityFrameworkCore;
using System;
using ThinkB.Invoice.Database;

namespace ThinkB.Invoice
{
    public static class Progrma
    {
        private static string MyCorsPolicy = "_myCorsPolicy";
        public static void Main(String[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Adding CORS Policy
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyCorsPolicy, builder =>
                {
                    builder
                    .WithOrigins("http://localhost:3000")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
                });
            });

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(builder.Configuration.GetConnectionString("ThinkB"));
            });

            var app = builder.Build();

            app.UseCors(MyCorsPolicy);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();

        }
    }
}