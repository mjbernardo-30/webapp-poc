using Microsoft.Extensions.DependencyInjection.Extensions;
using WebApp.Poc.BL.Interface;

namespace WebApp.Poc.SG
{
    public static class SgSpecificProperties
    {
        public static IServiceCollection AddSgOverrides(this IServiceCollection services)
        {
            services.Replace(ServiceDescriptor.Scoped<IOrderService, BL.SG.Implementation.OrderService>());
            return services;
        }
    }
}
