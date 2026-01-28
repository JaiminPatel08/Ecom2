using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using UrbanStore.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register DbContext and repository. This is optional and non-breaking:
// - If you add the connection string to appsettings.json and want DB-enabled products, keep this.
// - If you prefer to not enable DB yet, do not add the connection string and DI will still succeed (controllers have parameterless ctors).
builder.Services.AddDbContext<UrbanStoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UrbanStoreDb")));

builder.Services.AddScoped<IProductRepository, SqlProductRepository>();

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
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();