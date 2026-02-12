using DemoDoiTuong;
using DemoDoiTuong.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Blazored.TextEditor;
using Blazored.Toast;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredToast();

// Configure HttpClient to point to API
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri("https://localhost:5000/") 
});

// Register DoiTuongService
builder.Services.AddScoped<IDoiTuongService, DoiTuongService>();
builder.Services.AddScoped<IMinioService, MinioService>();

await builder.Build().RunAsync();
