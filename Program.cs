using mvcLab.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer; 
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using mvcLab.ErrorHandler;
using mvcLab.Repository.IRepository;
using mvcLab.Repository;
using Microsoft.AspNetCore.Identity;
namespace mvcLab
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Add services to the container.
            builder.Services.AddControllersWithViews(
                //op =>
            //{
            //    op.Filters.Add<CustomHandlerFilter>();
            //}
            );
            builder.Services.AddIdentity<ApplicationUser,IdentityRole>(op=>
            {
                op.Password.RequireLowercase = false;
                op.Password.RequireUppercase = false;
                op.Password.RequireNonAlphanumeric = false;
                op.Password.RequiredLength = 4;


            }).AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddScoped<IRepository<Department>, Repository<Department>>();
            builder.Services.AddScoped<IRepository<Course>, Repository<Course>>();
            builder.Services.AddScoped<IRepository<DeptCourse>, Repository<DeptCourse>>();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
