using Kol.Data;
using Kol.Services;
using Microsoft.EntityFrameworkCore;

namespace Kol
{
    //dotnet ef migrations add Init
    //dotnet ef database update
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //dodajemy do scope inaczej di nie zadziala w controllerze
            builder.Services.AddScoped<IOrdersService, OrdersService>();

            var app = builder.Build();


            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
