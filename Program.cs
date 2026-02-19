using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    //.MinimumLevel.Verbose()
    .MinimumLevel.Information()
    //suppress microsoft logs
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.System", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .WriteTo.Seq("http://localhost:5341")
    .CreateLogger();

builder.Host.UseSerilog();


Log.Information("Application {App} ", "DemoProject");
Log.Information("User Id  {UserId} ", 123);
Log.Debug("This is a debug message");
Log.Error("This is an error message");
Log.Warning("This is a critical message");


try
{
    Log.Information("Hello from Serilog + SEQ at {UtcNow}", DateTime.UtcNow);
    Log.Information("Order {OrderId} created for user {CustomerId} {CustomerName} with {total} at {CreatedAt}", 11, 22, "Bruce", 11111.78, DateTime.UtcNow);
    Log.Information("Order {OrderId} created for user {CustomerId} {CustomerName} with {total} at {CreatedAt}", 55555, 88888888, "Peter", 666.66, DateTime.UtcNow);
}
catch (Exception ex)
{

    Log.Warning(ex, "An error occurred while processing the order");
}


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
