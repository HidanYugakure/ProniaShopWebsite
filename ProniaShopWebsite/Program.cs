using Microsoft.EntityFrameworkCore;
using ProniaShopWebsite.DAL;

namespace ProniaShopWebsite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>
                (options =>
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
                });
            var app = builder.Build();
            app.UseStaticFiles();
            app.MapControllerRoute(
                "area",
                "{area:exists}/{controller=home}/{action=Index}/{id?}");
            app.MapControllerRoute
                (
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
                );
            app.Run();
        }
    }
}
