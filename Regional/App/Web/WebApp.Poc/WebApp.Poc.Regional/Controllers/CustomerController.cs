using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApp.Poc.BL.Interface;
using WebApp.Poc.Common.Models;

namespace WebApp.Poc.Regional.Controllers
{
    public class CustomerController : Controller
    {
        public ICustomerService _customerService { get; set; }
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var profile = await _customerService.GetProfileAsync("C001", ct);
            return profile is null ? NotFound() : View(profile);
        }
    }
}
