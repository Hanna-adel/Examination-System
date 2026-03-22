using Examination_System_Blazor.Components;
using Examination_System_Blazor.Data;
using Examination_System_Blazor.Models;
using Examination_System_Blazor.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examination_System_Blazor
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.AddScoped<SubjectService>();
            builder.Services.AddScoped<ExamService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                await DbSeeder.SeedRolesAndAdminAsync(scope.ServiceProvider);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            // Login
            app.MapPost("/api/login", async (
                [FromForm] string email,
                [FromForm] string password,
                SignInManager<ApplicationUser> signInManager) =>
            {
                var result = await signInManager.PasswordSignInAsync(email, password, false, false);
                if (result.Succeeded)
                    return Results.Redirect("/");
                return Results.Redirect("/login?error=Invalid email or password");
            }).DisableAntiforgery();

            // Register
            app.MapPost("/api/register", async (
                [FromForm] string fullName,
                [FromForm] string email,
                [FromForm] string password,
                UserManager<ApplicationUser> userManager,
                SignInManager<ApplicationUser> signInManager) =>
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Student");
                    await signInManager.SignInAsync(user, false);
                    return Results.Redirect("/");
                }
                var errors = Uri.EscapeDataString(string.Join(", ", result.Errors.Select(e => e.Description)));
                return Results.Redirect($"/register?error={errors}");
            }).DisableAntiforgery();

            // Logout
            app.MapPost("/api/logout", async (SignInManager<ApplicationUser> signInManager) =>
            {
                await signInManager.SignOutAsync();
                return Results.Redirect("/login");
            }).DisableAntiforgery();

            app.Run();
        }
    }
}