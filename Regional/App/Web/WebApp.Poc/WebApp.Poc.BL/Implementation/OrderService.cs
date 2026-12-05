using WebApp.Poc.BL.Interface;
using WebApp.Poc.Common.Models.Order;

namespace WebApp.Poc.BL.Implementation
{
    public class OrderService : IOrderService
    {
        protected OrderSummary[] Orders =
        [
            new("ORD-1001", new DateOnly(2026, 11, 20), "Global Equity Fund", "Buy",    10_000m, "Completed"),
            new("ORD-1002", new DateOnly(2026, 11, 28), "Asia Bond Fund",     "Sell",    2_500m, "Pending"),
            new("ORD-1003", new DateOnly(2026, 12, 02), "Tech Growth Fund",   "Switch",  5_000m, "Processing"),
        ];

        public virtual async Task<IReadOnlyList<OrderSummary>> GetOrdersAsync(string customerId, CancellationToken ct)
        {
            await Task.Delay(200, ct);
            return Orders;
        }

        public async Task<OrderSummary> GetOrderAsync(string orderId, CancellationToken ct)
        {
            await Task.Delay(100, ct);
            return Orders.FirstOrDefault(o => string.Equals(o.OrderId, orderId, StringComparison.OrdinalIgnoreCase));
        }

        public async Task AmendAsync(string orderId, decimal newAmount, CancellationToken ct)
        {
            await Task.Delay(200, ct);
        }
    }
}
