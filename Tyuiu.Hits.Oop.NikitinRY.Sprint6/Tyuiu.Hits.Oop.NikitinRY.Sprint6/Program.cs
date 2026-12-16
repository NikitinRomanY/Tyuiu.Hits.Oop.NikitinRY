using Tyuiu.Hits.Oop.NikitinRY.Sprint6.Components;
using Tyuiu.Hits.Oop.NikitinRY.Sprint6.Services;

namespace Tyuiu.Hits.Oop.NikitinRY.Sprint6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

            // Регистрируем сервис товарного учёта
            builder.Services.AddSingleton<IInventoryService, InventoryService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
