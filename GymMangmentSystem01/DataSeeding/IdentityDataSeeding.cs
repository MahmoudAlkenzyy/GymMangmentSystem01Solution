using GymMangmentSystem01.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymMangmentSystem01.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync ( RoleManager<IdentityRole> roleManager , UserManager<ApplicationUser> userManager , ILogger logger )
        {
            if ( !roleManager.Roles.Any ( ) )
            {
                await roleManager.CreateAsync ( new IdentityRole ( "SuperAdmin" ) );
                await roleManager.CreateAsync ( new IdentityRole ( "Admin" ) );

            }
            if ( !userManager.Users.Any ( ) )
            {
                var superAdminUser = new ApplicationUser
                {
                    UserName = "superadmin",
                    Email = "superadmin@example.com"
                };
                var adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@example.com"
                };
                var ApplicationUser = new ApplicationUser
                {
                    UserName = "user",
                    Email = "user@example.com"
                };
                var result = await userManager.CreateAsync ( superAdminUser , "Password123!" );
                if ( result.Succeeded ) await userManager.AddToRoleAsync ( superAdminUser , "SuperAdmin" );
                result = await userManager.CreateAsync ( adminUser , "Password123!" );
                if ( result.Succeeded ) await userManager.AddToRoleAsync ( adminUser , "Admin" );
                result = await userManager.CreateAsync ( ApplicationUser , "Password123!" );
                if ( result.Succeeded ) await userManager.AddToRoleAsync ( ApplicationUser , "User" );
                logger.LogInformation ( "Identity data seeding completed successfully." );

            }
        }
    }
}
