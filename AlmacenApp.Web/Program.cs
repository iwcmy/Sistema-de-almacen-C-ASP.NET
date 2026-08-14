using Microsoft.EntityFrameworkCore;
using AlmacenApp.Data.Context;
using AlmacenApp.Domain.Interfaces;
using AlmacenApp.Data.Repositories;
using AlmacenApp.Application.Interfaces;
using AlmacenApp.Application.Services;
using System.Globalization;


var builder = WebApplication.CreateBuilder(args);

// Problemas con comas al editar
var supportedCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = supportedCulture;
CultureInfo.DefaultThreadCurrentUICulture = supportedCulture;

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AlmacenDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AlmacenConnection")));

builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductoService, ProductoService>();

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

var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US")
    .AddSupportedUICultures("en-US");

app.UseRequestLocalization(localizationOptions);

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
