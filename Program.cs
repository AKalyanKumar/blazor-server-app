        using Microsoft.EntityFrameworkCore;
        using BlazorServerApp.Data;

        var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    // seed if empty
    if (!db.Employees.Any())
    {
        db.Employees.AddRange(new []
        {
            new Models.Employee { FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", Title = "Developer" },
            new Models.Employee { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", Title = "Designer" }
        });
        db.SaveChanges();
    }
}

app.Run();
