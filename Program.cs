using Microsoft.EntityFrameworkCore;
using NewsletterApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Register MVC support
builder.Services.AddControllersWithViews();

// Register EF Core DbContext using SQLite
builder.Services.AddDbContext<NewsletterContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? "Data Source=newsletter.db"));

// Register HttpClient (for optional AbstractAPI validation)
builder.Services.AddHttpClient();

var app = builder.Build();

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Default route -> NewsletterController->  Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Newsletter}/{action=Index}/{id?}");

app.Run();
