using Note.Web.Filters;
using Note.Web.Handlers;
using Note.Web.Helper;
using Note.Web.Middleware;
using Note.Web.Services;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<JwtAuthenticationHandler>();
builder.Services.AddScoped<JwtTokenHelper>();
builder.Services.AddScoped<AuthFilter>();
builder.Services.AddScoped<ApiClient>();
builder.Services.AddHttpClient<ApiClient>(client =>
{
    client.BaseAddress =
    new Uri(
    builder.Configuration["ApiSettings:BaseUrl"]);
})
.AddHttpMessageHandler<JwtAuthenticationHandler>();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.UseMiddleware<MvcExceptionMiddleware>();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"
);
app.Run();