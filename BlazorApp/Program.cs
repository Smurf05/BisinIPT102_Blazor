using BlazorApp.Components;
using IPT102BisInDomain.Commands;
using IPT102BisInDomain.Queries;
using IPT102BisInFramework.Commands;
using IPT102BisInFramework.Queries;
using IPT102BisInRepository.Interfaces;
using IPT102BisInRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register Repository with connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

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
