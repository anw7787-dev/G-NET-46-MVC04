using GymSystem.BLL;
using GymSystem.BLL.Service.Classes;
using GymSystem.BLL.Service.InterFaces;
using GymSystem.DAL.Date.DbContexts;
using GymSystem.DAL.Repositories.Classes;
using GymSystem.DAL.Repostories.Classes;
using GymSystem.DAL.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace gymsystem
{ 
    public class Program 
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenreicRepository<>));
            builder.Services.AddScoped<IMemeberService,MemberService>();
            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));
            builder.Services.AddDbContext<GymDbContext>(options =>
            builder.Services.AddDbContext<ISessionRepository, SessionRepository>(); 
            builder.Services.AddDbContext<ISessionService, SessionService>();


            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("GymDbConnection"));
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
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
