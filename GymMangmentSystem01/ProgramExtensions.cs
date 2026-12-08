using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem01
{
    public static class ProgramExtensions
    {
        public static async Task MigratedAndSeedAsync ( this WebApplication app )
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pending =(await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if ( pending.Count > 0 )
            {
                logger.LogInformation ( "Applying {count} pending migrations..." , pending.Count );
                await dbContext.Database.MigrateAsync ( );
            }
            var seedFilePath = Path.Combine ( app.Environment.ContentRootPath , "WWWroot" , "Files" );
            await GymDataSeeding.SeedAsync ( dbContext , seedFilePath , logger );
        }
    }
}
