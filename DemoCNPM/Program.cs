using DemoCNPM.Hubs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Login"; // Ðý?ng d?n n?u chýa ðãng nh?p
        options.AccessDeniedPath = "/Login/AccessDenied"; // Ðý?ng d?n n?u sai quy?n (ví d?: Nhân viên vào trang Admin)
    });
var connectionString = builder.Configuration.GetConnectionString("MyDbContext");

// 2. Ðãng k? DbContext v?i SQL Server
builder.Services.AddDbContext<DemoCNPM.Data.MyDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        // 3. Fix l?i "Transient Failure" ? ?nh 2 c?a b?n
        sqlOptions.EnableRetryOnFailure();
    }));
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache(); // Ðãng k? b? nh? ð?m
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Th?i gian h?t h?n session
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddSignalR();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// ...
app.MapHub<DashboardHub>("/dashboardHub");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthentication(); // Xác th?c danh tính (Ai ðang ðãng nh?p?)
app.UseAuthorization();  // Phân quy?n (H? ðý?c làm g??)

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
