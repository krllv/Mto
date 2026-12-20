using Mto.Front;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHttpClient("api", client =>
    client.BaseAddress = new Uri(builder.Configuration["ApiUrl"] ?? "http://127.0.0.1:5187/api/"));
var app = builder.Build();
app.MapStaticAssets();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

