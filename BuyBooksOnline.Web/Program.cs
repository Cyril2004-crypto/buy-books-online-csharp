using BuyBooksOnline.Web.Components;
using BuyBooksOnline.Web.Data;
using BuyBooksOnline.Web.Services;
using BuyBooksOnline.Web.Patterns.Structural;
using BuyBooksOnline.Web.Patterns.Behavioral;
using BuyBooksOnline.Web.Models;
using BuyBooksOnline.Web.Patterns.Creational;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register HttpClient for DI
builder.Services.AddHttpClient();

// Register repositories and services
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IFirebaseAuthService, FirebaseAuthService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

// Register session state service for cart and user info
builder.Services.AddScoped<SessionStateService>();

// Minimal CatalogService for decorator pattern
builder.Services.AddScoped<ICatalogService>(sp =>
{
    var repo = sp.GetRequiredService<IBookRepository>();
    return new DiscountedCatalogDecorator(new CatalogService(repo), discountPercent: 10);
});

// Register builder and strategies
builder.Services.AddScoped<IOrderBuilder, OrderBuilder>();
builder.Services.AddScoped<IShippingStrategy, StandardShippingStrategy>();
builder.Services.AddScoped<StandardShippingStrategy>();
builder.Services.AddScoped<ExpressShippingStrategy>();
builder.Services.AddScoped<StudentDiscountStrategy>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

/// <summary>
/// Minimal catalog service implementation for decorator pattern.
/// </summary>
public class CatalogService : ICatalogService
{
    private readonly IBookRepository _repo;
    public CatalogService(IBookRepository repo) => _repo = repo;

    public Task<IEnumerable<Book>> GetBooksAsync() => _repo.GetAllAsync();
}
