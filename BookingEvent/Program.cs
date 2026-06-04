using BookingEvent.Data;
using BookingEvent.Models;
using BookingEvent.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<BlobService>();

var app = builder.Build();

// =============================
// SEED EVENT TYPES
// =============================
using (var scope = app.Services.CreateScope())
{
    var context =
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.EventTypes.Any())
    {
        context.EventTypes.AddRange(
            new EventType { TypeName = "Conference" },
            new EventType { TypeName = "Wedding" },
            new EventType { TypeName = "Seminar" },
            new EventType { TypeName = "Workshop" },
            new EventType { TypeName = "Music Festival" },
            new EventType { TypeName = "Birthday Party" },
            new EventType { TypeName = "Corporate Event" }
        );

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();