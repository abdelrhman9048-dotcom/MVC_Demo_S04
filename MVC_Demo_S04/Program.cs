using Microsoft.EntityFrameworkCore;
using MVC_S3.Contexts;
using MVC_S3.Repositories.Classes;
using MVC_S3.Repositories.Interfaces;

namespace MVC_S3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // register services in DI Container
            builder.Services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();

            /*
            - Singelton service can not depend on scoped service [Liftetime]
            - Scoped service can depend on singelton service
            
            - Singeltion -> Singelton
            - Singelton -> Not allowed -> Scoped
            - Scoped -> Scoped
            - Scoped -> allowed -> Singelton
            
            */
        }
    }
}