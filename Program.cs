using COMP2139.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));
builder.Services.AddOutputCache(options => options.AddPolicy("RecentProjectComments", policy => policy
    .SetVaryByQuery("projectId").Expire(TimeSpan.FromSeconds(20)).Tag("project-comments")));

// lab 3 - database connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
  ?? throw new InvalidOperationException("DefaultConnection is missing.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseSerilogRequestLogging();
app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
app.UseRouting();

app.UseAuthorization();
app.UseOutputCache();
app.MapControllerRoute(
    name: "areas", pattern: "{area:exists}/{controller=Project}/{action=Index}/{id?}");
app.MapControllerRoute(name:"default", pattern:"{controller=Home}/{action=Index}/{id?}");

if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("DemoData:Enabled"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await DemoData.EnsureSeededAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
}

app.Run();
