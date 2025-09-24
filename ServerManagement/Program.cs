using Microsoft.EntityFrameworkCore;
using ServerManagement.Components;
using ServerManagement.Data;
using ServerManagement.Models;
using ServerManagement.StateStore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//生命周期更短，更安全
builder.Services.AddDbContextFactory<ServerManagerContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("ServerManagement"));
});


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//隔离每个用户的数据，注册为Scoped
builder.Services.AddScoped<ContainerStorage>();
builder.Services.AddScoped<ChangShaOnlineServersStore>();
builder.Services.AddTransient<IServersEFCoreRepository,ServersEFCoreRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();//映射静态资源
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
