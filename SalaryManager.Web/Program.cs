using SalaryManager.Web.Components;

var builder = WebApplication.CreateBuilder(args);

var source = await SalaryManager.Web.Data.PayslipDatabase.PrepareAsync(builder.Configuration, builder.Environment);

// Add services to the container.
builder.Services.AddRazorComponents();
builder.Services.AddSingleton(source);
builder.Services.AddScoped(_ => new SalaryManager.Web.Data.PayslipRepository(source.DatabasePath));

var app = builder.Build();
// Do not retain payroll HTML in browser/proxy caches.
app.Use(async (context, next) =>
{
    context.Response.Headers.CacheControl = "no-store";
    await next();
});
if (builder.Configuration["Payslip:Source"]?.Equals("Blob", StringComparison.OrdinalIgnoreCase) == true)
    app.Lifetime.ApplicationStopped.Register(() => File.Delete(source.DatabasePath));

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>();

app.Run();
