using FridgeManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Configuration;

var builder = WebApplication.CreateBuilder(args);


//builder.Services.AddDbContext<AppDBContext>(Options =>
//{
//    Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

//});



// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Set session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
}); var connectionString = builder.Configuration.GetConnectionString("Conn");
builder.Services.AddDbContext<AppDBContext>(options =>
options.UseSqlServer(connectionString));
//builder.Services.AddDatabaseDeveloperPageExeptionFilter();
//builder.Services.AddDbContext<AppContext>(Options=>Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")??throw));
//builder.Services.AddDbContext<>
//IServiceCollection serviceCollection = builder.Services.AddDbContext<AppContext>(Options => Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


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
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
