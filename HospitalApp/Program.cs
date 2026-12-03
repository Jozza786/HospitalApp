using HospitalApp.Components;
using HospitalApp.Data;
using HospitalApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Q2: register the EF Core DbContext with the SQL Server provider.
// AddDbContextFactory is the recommended pattern for Blazor Server: every
// database operation receives a fresh, short-lived context from the factory.
// (The context type itself is also registered as a scoped service.)
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HospitalDb")));

// Q4: service/repository layer exposed through Dependency Injection.
builder.Services.AddScoped<IHospitalService, HospitalService>();

var app = builder.Build();

// Q2: Code-First - apply pending migrations and seed sample data at startup.
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    using var db = factory.CreateDbContext();
    DbSeeder.Initialize(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
