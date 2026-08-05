using Microsoft.EntityFrameworkCore;
using PaginationSolution.Components;
using PaginationSolution.Data;
using PaginationSolution.Interfaces;
using PaginationSolution.Services;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

/////////////////

builder.Services.AddDbContextFactory<TaxiDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TaxiDbConnection")));

//last update
builder.Services.AddScoped<ITripsService, TripService>();

//To test these EF Core developer diagnostic tools, you need to
//trigger scenarios where an unapplied EF Core migration or a database exception occurs.
builder.Services.AddDatabaseDeveloperPageExceptionFilter(); 


/////////////////

var app = builder.Build(); 

//auto-migration code
// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider.GetRequiredService<TaxiDb>();
//     await context.Database.MigrateAsync();
// }

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
} else
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}

{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
