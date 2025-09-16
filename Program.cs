using Assignments_11._3.Data;
using Assignments_11._3.Model;
using Microsoft.EntityFrameworkCore;

namespace Assignments_11._3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<PlayerContext>(options=>options.UseSqlServer("data source=JEROME_CAGADO;initial catalog=PCAD18LiverPoolPLayers;integrated security=True;encrypt=False;trustservercertificate=True;MultipleActiveResultSets=True"));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<PlayerContext>();
                dbContext.Database.EnsureCreated();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
