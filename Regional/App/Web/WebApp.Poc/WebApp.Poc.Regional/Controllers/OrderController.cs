using Microsoft.AspNetCore.Mvc;
using WebApp.Poc.BL.Interface;

namespace WebApp.Poc.Regional.Controllers
{
    public class OrderController : Controller
    {
        public IOrderService _orderService { get; set; }
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index(string customerId = "C001", CancellationToken ct = default)
        => View(await _orderService.GetOrdersAsync(customerId, ct));

        public async Task<IActionResult> Details(string id, CancellationToken ct)
        {
            var order = await _orderService.GetOrderAsync(id, ct);
            return order is null ? NotFound() : View(order);
        }
    }
}