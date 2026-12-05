using WebApp.Poc.Common.Models.Order;

namespace WebApp.Poc.BL.SG.Implementation
{
    public class OrderService : BL.Implementation.OrderService
    {
        public override async Task<IReadOnlyList<OrderSummary>> GetOrdersAsync(string customerId, CancellationToken ct)
        {
            var orders = await base.GetOrdersAsync(customerId, ct);   // reuse regional logic

            return orders
                .Select((o, i) => i == 0 ? o with { FundName = "SG overridden" } : o)
                .ToList();
        }
    }
}
