using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using SixteenClothingMAP201.Contexts;

namespace SixteenClothingMAP201
{
    public class Program
    {
        public static void Main(string[] args)
        {
            
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
            var app = builder.Build();
            app.UseStaticFiles();
            app.MapDefaultControllerRoute();
            

            app.Run();
        }
    }
}
