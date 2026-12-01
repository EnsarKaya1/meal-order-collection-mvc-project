var builder = WebApplication.CreateBuilder(args);

// Enable MVC controllers and views in the application
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure default MVC routing pattern: /Controller/Action/id
app.MapDefaultControllerRoute();

app.Run();
