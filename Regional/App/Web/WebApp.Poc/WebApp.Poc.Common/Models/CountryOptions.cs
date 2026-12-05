namespace WebApp.Poc.Common.Models
{
    public sealed class CountryOptions
    {
        public string CountryCode { get; set; } = string.Empty;
        public string[] SupportedCountries { get; set; } = [];
    }
}
