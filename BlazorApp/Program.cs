using BlazorApp.Components;
using BlazorApp.Services;
using IPT102BisInDomain.Commands;
using IPT102BisInDomain.Queries;
using IPT102BisInFramework.Commands;
using IPT102BisInFramework.Data;
using IPT102BisInFramework.Queries;
using IPT102BisInRepository.Interfaces;
using IPT102BisInRepository;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddScoped<AuthService>();

// Register DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<BisinDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register Repository with connection string (existing Dapper setup)
builder.Services.AddScoped<IRepository>(_ => new Repository(connectionString));

// Register CRUD services
builder.Services.AddScoped<IGetResident, GetResident>();
builder.Services.AddScoped<ICreateResident, CreateResident>();
builder.Services.AddScoped<IUpdateResident, UpdateResident>();
builder.Services.AddScoped<IDeleteResident, DeleteResident>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
