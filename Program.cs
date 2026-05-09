using Microsoft.EntityFrameworkCore;
using Hotellerie_Mariam.Models.HotellerieModels; 

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("HotellerieConnection");

// Ajouter le service DbContext au conteneur
builder.Services.AddDbContext<HotellerieDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllersWithViews();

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

app.UseAuthorization();

//app.MapControllerRoute(
  //  name: "default",
    //pattern: "{controller=Appreciations}/{action=Index}/{id?}"); // "Hotels" au lieu de "Home"


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hotels}/{action=Index}/{id?}"); // "Hotels" au lieu de "Home"

app.Run();
