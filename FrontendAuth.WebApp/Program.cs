using FrontendAuth.WebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// 1) Todo requiere sesión por defecto (salvo [AllowAnonymous])
builder.Services.AddControllersWithViews(opts =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    opts.Filters.Add(new AuthorizeFilter(policy));
});

// 2) HttpClient a tu API (ajusta puerto si aplica)
builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7259/api/");
});

builder.Services.AddScoped<AuthService>();

// 3) Autenticación por cookies usando ESQUEMA "AuthCookie"
builder.Services.AddAuthentication("AuthCookie")
    .AddCookie("AuthCookie", options =>
    {
        options.Cookie.Name = "AuthCookie";          // nombre de la cookie
        options.LoginPath = "/Auth/Login";           // a dónde redirigir si no hay sesión
        options.AccessDeniedPath = "/Auth/Denied";   // opcional
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // <- siempre antes de UseAuthorization
app.UseAuthorization();

// 4) Ruta por defecto: ir directo al Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
