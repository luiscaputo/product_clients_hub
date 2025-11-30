using Microsoft.OpenApi.Models;
using ProductClientsHub.API.FIlters;

namespace ProductClientsHub.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddMvc((option => option.Filters.Add(typeof(ExceptionFilter))));
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "ProductClientsHub.API",
                    Version = "v1"
                });
            });
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProductClientsHub.API v1");
                    c.RoutePrefix = "swagger";
                });

                app.MapOpenApi();
            }

            app.UseAuthorization();

            app.MapControllers();
            
            app.Run();
        }
    }
}