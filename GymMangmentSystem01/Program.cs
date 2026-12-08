using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Profiles;
using GymMangmentSystem01.Repositories.Classes;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Classes;
using GymMangmentSystem01.Services.Interfaces;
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
            builder.Services.AddAutoMapper ( opt =>
            {
                opt.AddProfile ( new MappingProfile ( ) );
            } );
            builder.Services.AddScoped ( typeof ( IGenericRepository<> ) , typeof ( GenericRepository<> ) );

            // Add services to the container.
            builder.Services.AddControllersWithViews ( );

            var app = builder.Build();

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
