using BlazorWebAppNew.Components;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebAppNew
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddDbContextFactory<Data.EmployeeDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //AddScoped: Lifetime services are created once per client request (connection).
            builder.Services.AddScoped<Repository.IRepository, Repository.Repository>();

            //AddTransient: Lifetime services are created each time they are requested. This lifetime is suitable for lightweight, stateless services.
            //builder.Services.AddTransient<Repository.IRepository, Repository.Repository>();

            //AddSingleton: Lifetime services are created the first time they are requested and then every subsequent request will use the same instance.
            //builder.Services.AddSingleton<Repository.IRepository, Repository.Repository>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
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
        }
    }
}
