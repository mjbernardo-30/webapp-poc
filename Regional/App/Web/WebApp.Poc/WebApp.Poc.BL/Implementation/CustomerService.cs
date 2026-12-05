using WebApp.Poc.BL.Interface;
using WebApp.Poc.Common.Models.Customer;

namespace WebApp.Poc.BL.Implementation
{
    public class CustomerService : ICustomerService
    {
        public async Task<CustomerProfile> GetProfileAsync(string customerId, CancellationToken ct)
        {
            await Task.Delay(200, ct);
            return new CustomerProfile(customerId, "Tan Wei Ming", "Privilege", "Moderate");
        }
    }
}
