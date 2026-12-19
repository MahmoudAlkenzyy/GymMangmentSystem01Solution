using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Entities.Identity;
using GymMangmentSystem01.Profiles;
using GymMangmentSystem01.Repositories.Classes;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Classes;
using GymMangmentSystem01.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem01
{
    public class Program
    {
        public static async Task Main ( string[ ] args )
        {
            var builder = WebApplication.CreateBuilder(args);

            //DI
            builder.Services.AddScoped<IPlanService , PlanService> ( );
            builder.Services.AddScoped<IPlanRepository , PlanRepository> ( );
            builder.Services.AddScoped<IMembershipRepository , MembershipRepository> ( );
            builder.Services.AddDbContext<GymDbContext> ( options => options.UseSqlServer ( builder.Configuration.GetConnectionString ( "DefaultConnection" ) ) );
            builder.Services.AddScoped<IMemberService , MemberService> ( );
            builder.Services.AddScoped<IMemberRepository , MemberRepository> ( );
            builder.Services.AddScoped<IMemberShipService , MembershipServices> ( );
            builder.Services.AddScoped<IAnalyticsService , AnalyticsService> ( );


            builder.Services.AddAutoMapper ( opt =>
            {
                opt.AddProfile ( new MappingProfile ( ) );
            } );
            builder.Services.AddScoped ( typeof ( IGenericRepository<> ) , typeof ( GenericRepository<> ) );

            // Add services to the container.
            builder.Services.AddControllersWithViews ( );

            // Identity must be registered before the WebApplication is built.
            builder.Services.AddIdentity<ApplicationUser , IdentityRole> ( options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes ( 5 );
                options.Lockout.MaxFailedAccessAttempts = 5;
            } ).AddEntityFrameworkStores<GymDbContext> ( );

            builder.Services.ConfigureApplicationCookie ( options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            } );

            var app = builder.Build ( );

            await app.MigratedAndSeedAsync ( );
            // Configure the HTTP request pipeline.
            if ( !app.Environment.IsDevelopment ( ) )
            {
                app.UseExceptionHandler ( "/Home/Error" );
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts ( );
            }

            app.UseHttpsRedirection ( );
            app.UseRouting ( );

            app.UseAuthentication ( );
            app.UseAuthorization ( );

            app.MapStaticAssets ( );
            app.MapControllerRoute (
                name: "default" ,
                pattern: "{controller=Home}/{action=Index}/{id?}" )
                .WithStaticAssets ( );

            app.Run ( );
        }
    }
}
