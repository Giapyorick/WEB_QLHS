using Giap1.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var con = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DoAn1Context>(options => options.UseSqlServer(con));
/*builder.Services.AddIdentity<TblUser, IdentityRole>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
})
*/

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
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
app.UseSession();
app.UseRouting();
app.Use(async (context, next) =>
{
    var path = context.Request.Path;

    if (context.Session == null)
    {
        await next();
        return;
    }

    if (path.StartsWithSegments("/Admin") && !path.StartsWithSegments("/Admin/LoginAdmin"))
    {
        if (context.Session.GetInt32("UserID") == null)
        {
            context.Response.Redirect("/Admin/LoginAdmin");
            return;
        }
    }
    else if (path.StartsWithSegments("/User") && !path.StartsWithSegments("/User/UserLogin"))
    {
        if (context.Session.GetInt32("SUserID") == null)
        {
            context.Response.Redirect("/User/UserLogin");
            return;
        }
    }

    await next();
});

app.UseAuthorization();
app.MapControllerRoute(
     name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
