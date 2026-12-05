using Microsoft.AspNetCore.Mvc;
using WebApp.Poc.BL.Interface;
using WebApp.Poc.SG.Models.Order;

namespace WebApp.Poc.SG.Controllers
{
    [Route("Order")]
    public class SgOrderController : Controller
    {
        public IOrderService _orderService { get; set; }
        private const string AmendView = "~/Views/Order/Amend.cshtml";
        public SgOrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("Amend/{id}")]
        public async Task<IActionResult> Amend(string id, CancellationToken ct)
        {
            var order = await _orderService.GetOrderAsync(id, ct);
            if (order is null) return NotFound();

            return View(AmendView, new AmendOrder
            {
                OrderId = order.OrderId,
                FundName = order.FundName,
                CurrentAmount = order.Amount,
                NewAmount = order.Amount
            });
        }

        [HttpPost("Amend/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Amend(string id, AmendOrder vm, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(AmendView, vm);

            await _orderService.AmendAsync(id, vm.NewAmount, ct);
            TempData["Message"] = $"Order {id} amended to {vm.NewAmount:N2}.";
            return RedirectToAction("Details", "Order", new { id });   // back to the regional page
        }
    }
}
