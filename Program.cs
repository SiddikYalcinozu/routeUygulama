using Microsoft.EntityFrameworkCore;
// Veri sınıfının olduğu klasörü projeye tanıtıyoruz:
using routeUygulama.data; 

var builder = WebApplication.CreateBuilder(args);

// HATA BURADAYDI: AppDbContext yerine senin dosya adın olan RouteDbContex yazıldı.
builder.Services.AddDbContext<RouteDbContex>(options =>
    options.UseSqlite("Data Source=veritabani.db"));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Haber}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();