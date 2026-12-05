using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebApp.Poc.BL.Implementation;
using WebApp.Poc.BL.Interface;

namespace WebApp.Poc.Regional
{
    public static class RegionalSetup
    {
        public static IServiceCollection AddRegional(this IServiceCollection services)
        {
            // Add Regional services Singleton, Transient, Scoped
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IOrderService, OrderService>();

            services.AddControllersWithViews();
            return services;
        }

        public static WebApplication UseRegionalPipeline(this WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler(errorApp => errorApp.Run(async ctx =>
                {
                    ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await ctx.Response.WriteAsync("Something went wrong.");
                }));
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.MapControllers();
            app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
            return app;
        }
    }
}
