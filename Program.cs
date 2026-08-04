using Microsoft.EntityFrameworkCore;
using PaginationSolution.Components;
using PaginationSolution.Data;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

/////////////////

builder.Services.AddDbContextFactory<TaxiDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TaxiDbConnection")));

//To test these EF Core developer diagnostic tools, you need to
//trigger scenarios where an unapplied EF Core migration or a database exception occurs.
builder.Services.AddDatabaseDeveloperPageExceptionFilter(); 


/////////////////

var app = builder.Build(); 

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
