using Microsoft.EntityFrameworkCore;
using GestionInscriptions.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// On n'a plus besoin de spécifier la chaîne ici
builder.Services.AddDbContext<ApplicationDbContext>();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inscriptions}/{action=Create}/{id?}");

app.Run();