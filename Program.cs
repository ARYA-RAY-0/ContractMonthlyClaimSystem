using ContractMonthlyClaimSystem.Services; // Add this using statement
// using ContractMonthlyClaimSystem.Data;   // Comment out for Part 2
// using Microsoft.AspNetCore.Identity;     // Comment out for Part 2
// using Microsoft.EntityFrameworkCore;     // Comment out for Part 2

namespace ContractMonthlyClaimSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // COMMENT OUT DATABASE & IDENTITY FOR PART 2
            /*
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();
            */

            builder.Services.AddControllersWithViews();

            // ADD OUR APPLICATION SERVICES FOR PART 2
            builder.Services.AddApplicationServices(); // ? ADD THIS LINE

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // app.UseMigrationsEndPoint(); // Comment out for Part 2
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // app.UseAuthentication();    // Comment out for Part 2
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            // app.MapRazorPages();        // Comment out for Part 2

            app.Run();
        }
    }
}