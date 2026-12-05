using WebApp.Poc.Common.Models.Customer;

namespace WebApp.Poc.BL.Interface
{
    public interface ICustomerService
    {
        Task<CustomerProfile> GetProfileAsync(string customerId, CancellationToken ct);
    }
}
