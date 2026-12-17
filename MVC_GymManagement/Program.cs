using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.DataSeeding;
using MVC_GymManagement.Entities.Identity;
using MVC_GymManagement.Extensions;
using MVC_GymManagement.MailHelper;
using MVC_GymManagement.Profiles;
using MVC_GymManagement.Repositories;
using MVC_GymManagement.Repositories.Classes;
using MVC_GymManagement.Repositories.Interfaces;
using MVC_GymManagement.Services;
using MVC_GymManagement.Services.Classes;
using MVC_GymManagement.Services.Interfaces;

namespace MVC_GymManagement
{
    public class Program    
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Register DbContext Service  within DI 
            builder.Services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("GymDbContext")));

            // Register PlanRepository Service within DI
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<IMailService, MailService>();


            //Default life time --> transient
            //builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));
            //builder.Services.AddAutoMapper(cfg => { },typeof(MappingProfile).Assembly);
            //builder.Services.AddAutoMapper(cfg => { },[typeof(MappingProfile).Assembly],serviceLifetime: ServiceLifetime.Scoped);
            //builder.Services.AddAutoMapper(mapper => mapper.AddProfiles([new MappingProfile()]));

            builder.Services.AddAutoMapper(mapper =>
            {
                mapper.AddProfile(new MappingProfile());
            });

            #region Identity Services
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5; 
            })
                .AddEntityFrameworkStores<GymDbContext>()
                .AddDefaultTokenProviders();  

            builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(2);
            });


            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            #endregion

            var app = builder.Build();

            await app.MigrateAndSeedAsync();


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
