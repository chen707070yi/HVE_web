using _02HJ212Server.Components;
using _02HJ212Server.Data;
using _02HJ212Server.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Environment.EnvironmentName = "Development";  // 强制设为开发环境

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 注册解析器（作用域）
builder.Services.AddScoped<HJ212Parser>();

//注册 TCP 服务器（单例）
builder.Services.AddSingleton<TcpServer>();

//构建app
var app = builder.Build();

//获取 TcpServer 服务器实例并启动
var tcpPort = builder.Configuration.GetValue<int>("TcpServer:Port", 8011);
var tcpServer = app.Services.GetRequiredService<TcpServer>();
tcpServer.Start(tcpPort);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
