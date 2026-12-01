using BlazorWebCV;
using BlazorWebCV.Models;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();

var cv = builder.Configuration.GetSection("Cv").Get<CvData>()
         ?? throw new InvalidOperationException("Missing \"Cv\" section in wwwroot/appsettings.json.");
builder.Services.AddSingleton(cv);

await builder.Build().RunAsync();
