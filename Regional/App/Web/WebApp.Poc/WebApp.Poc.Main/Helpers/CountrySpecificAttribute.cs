using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using WebApp.Poc.Common.Models;

namespace WebApp.Poc.Main.Helpers
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public sealed class CountrySpecificAttribute : Attribute, IResourceFilter
    {
        public IReadOnlyCollection<string> Countries { get; }

        public CountrySpecificAttribute(params string[] countries)
        {
            if (countries.Length == 0)
                throw new ArgumentException("Specify at least one country.", nameof(countries));

            Countries = new HashSet<string>(countries, StringComparer.OrdinalIgnoreCase);
        }

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            var services = context.HttpContext.RequestServices;
            var serverCountry = services.GetRequiredService<IOptions<CountryOptions>>().Value.CountryCode;

            if (Countries.Contains(serverCountry))
                return;

            services.GetRequiredService<ILogger<CountrySpecificAttribute>>().LogWarning(
                "Blocked {Path}: endpoint is for [{Allowed}] but this server is {Country}",
                context.HttpContext.Request.Path, string.Join(", ", Countries), serverCountry);

            context.Result = new NotFoundResult();
        }

        public void OnResourceExecuted(ResourceExecutedContext context) { }
    }
}
