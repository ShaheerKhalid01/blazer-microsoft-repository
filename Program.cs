using EventEase; // if you have namespaces for services
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Register your custom services
builder.Services.AddScoped<UserSession>();
builder.Services.AddSingleton<AttendanceService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Configure framework asset serving
var webRootProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "wwwroot"));
var nugetFrameworkProvider = new PhysicalFileProvider(Path.Combine(Environment.GetEnvironmentVariable("USERPROFILE"), ".nuget", "packages", "microsoft.aspnetcore.app.internal.assets", "10.0.3", "_framework"));

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = nugetFrameworkProvider,
    RequestPath = "/_framework",
    ServeUnknownFileTypes = true,
    DefaultContentType = "application/javascript"
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = webRootProvider
});

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
