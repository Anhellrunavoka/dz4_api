using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


// -----------------------
// 1. Use(): общее логирование всех запросов
// -----------------------
app.UseMiddleware<RequestLoggingMiddleware>();


// -----------------------
// 2. UseWhen(): проверка API-ключа только для путей начинающихся с /api/secure
// -----------------------
app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api/secure"),
    appBuilder =>
    {
        appBuilder.UseMiddleware<ApiKeyMiddleware>();
    });


// -----------------------
// 3. Map(): отдельная ветка для административных функций
// -----------------------
app.Map("/admin", adminApp =>
{
    adminApp.UseMiddleware<AdminLoggingMiddleware>();

    adminApp.Run(async context =>
    {
        await context.Response.WriteAsync("Admin section: access granted.");
    });
});


// -----------------------
// 4. MapWhen(): обработка мобильных устройств на основе User-Agent
// -----------------------
app.MapWhen(
    context => context.Request.Headers.UserAgent.ToString().Contains("Mobile"),
    mobileApp =>
    {
        mobileApp.UseMiddleware<MobileMiddleware>();
        mobileApp.Run(async ctx =>
        {
            await ctx.Response.WriteAsync("Mobile request processed.");
        });
    });


// -----------------------
// Основной обработчик (если не попали ни в одну ветку)
// -----------------------
app.Run(async context =>
{
    await context.Response.WriteAsync("Main pipeline response.");
});

app.Run();
