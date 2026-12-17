
using Microsoft.EntityFrameworkCore;
using API_UTN_001.Data;
namespace API_UTN_001
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            
            // var connectionString = builder.Configuration.GetConnectionString("Postgre") ??
            //   throw new InvalidOperationException("Connection string 'Postgres' not found.");
            //var connectionString = builder.Configuration.GetConnectionString("MySQL") ??
            //    throw new InvalidOperationException("Connection string 'MySQL / MariaDB' not found.");
            var connectionString = builder.Configuration.GetConnectionString("RenderPostgre") ??
                throw new InvalidOperationException("Connection string 'Render' not found.");

            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString)); //Postgre
            //options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))); //MariaDB (MySQL



            // Add services to the container.
            builder.Services.AddControllers()./*para manejar generacion de invocacion en ciclos infinitos*/
                AddNewtonsoftJson(
                options => options.SerializerSettings.ReferenceLoopHandling = 
                Newtonsoft.Json.ReferenceLoopHandling.Ignore);


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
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
