using GuestRegistration.Business.Interfaces;
using GuestRegistration.Business.Services;
using GuestRegistration.DAL.Data;
using GuestRegistration.DAL.Interfaces;
using GuestRegistration.Mvc.Authentication;
using GuestRegistration.Mvc.Mapping;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
string connection = builder.Configuration["GUEST_DB_CONNECTION"] ?? builder.Configuration.GetConnectionString("GuestDatabase")
    ?? throw new InvalidOperationException("Задайте ConnectionStrings:GuestDatabase.");
builder.Services.AddControllersWithViews(options => options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddSingleton(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
builder.Services.AddSingleton<IDataSessionFactory, DataSessionFactory>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddSingleton<ISecretHasher, Pbkdf2SecretHasher>();
builder.Services.AddSingleton<IAccountValidator, AccountValidator>();
// Every HTTP request has its own user state. Desktop singletons must not be shared between web users.
builder.Services.AddScoped<UserSession>();
builder.Services.AddScoped<WebSessionStore>();
builder.Services.AddScoped<IRememberedSessionStore>(provider => provider.GetRequiredService<WebSessionStore>());
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<SessionCookieEvents>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "GuestRegistration.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.EventsType = typeof(SessionCookieEvents);
});
builder.Services.AddAuthorization();
builder.Services.AddAutoMapper(configuration => configuration.AddProfile<WebMappingProfile>());
var app = builder.Build();
app.UseExceptionHandler("/Home/Error");
if (!app.Environment.IsDevelopment()) { app.UseHsts(); app.UseHttpsRedirection(); }
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Lifetime.ApplicationStarted.Register(() =>
{
    foreach (string address in app.Urls) Console.WriteLine($"Guest Registration: {address}");
});
app.Run();

public partial class Program { }
