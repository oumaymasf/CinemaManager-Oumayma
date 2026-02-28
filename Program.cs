using CinemaManager_Oumayma.Models.Cinema;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//  CORRECTION : Le nom de la chaîne de connexion doit correspondre à appsettings.json
builder.Services.AddDbContext<CinemaDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("Data")
    //                                        ^^^^^^^^ Change "Data" en "CinemaCS"
    ));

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

//  MODIFICATION : Démarrer sur ProducersController au lieu de Home
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Producers}/{action=Index}/{id?}")
    //                   ^^^^^^^^^ Change Home en Producers
    .WithStaticAssets();

app.Run();