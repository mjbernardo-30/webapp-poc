using WebApp.Poc.Common.Models.Order;

namespace WebApp.Poc.BL.Interface
{
    public interface IOrderService
    {
        Task<IReadOnlyList<OrderSummary>> GetOrdersAsync(string customerId, CancellationToken ct);
        Task<OrderSummary> GetOrderAsync(string orderId, CancellationToken ct);
        Task AmendAsync(string orderId, decimal newAmount, CancellationToken ct);
    }
}
