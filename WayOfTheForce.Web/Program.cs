using WayOfTheForce.Web.Services;
using WayOfTheForce.Web.Data;
using WayOfTheForce.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<WayOfTheForceContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity: who the members are, and the sign-in cookie that remembers them.
// The members live in WayOfTheForceContext, in the same database as the creeds.
builder.Services.AddIdentity<ArchiveMember, IdentityRole>()
    .AddEntityFrameworkStores<WayOfTheForceContext>();

// Week 15: when anything asks for an ICreedService, hand it a CreedService.
// Scoped means one per request, the same lifetime AddDbContext gives the context
// this service holds.
builder.Services.AddScoped<ICreedService, CreedService>();


var app = builder.Build();


// Week 12: the Keeper role, and who holds it. Runs once, at startup.
using (var scope = app.Services.CreateScope())
{
    await RoleSeeder.SeedAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// People get the Missing page; programs under /api get the bare status
// (a 401 or 403 a program can read, not a page of HTML).
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/api"),
    branch => branch.UseStatusCodePagesWithReExecute("/Home/Missing"));

app.UseRouting();

// Reads the sign-in cookie on every request. Must come before UseAuthorization,
// so the lock knows who you are before it decides.
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Week 13: a minimal API. No controller — one address, one lambda.
// The context is handed to the lambda the same way a controller gets it.
app.MapGet("/api/creeds/count", async (WayOfTheForceContext db) =>
    new { count = await db.Creeds.CountAsync() });

app.Run();

// Makes the app visible to the project checks — do not remove.
public partial class Program { }
