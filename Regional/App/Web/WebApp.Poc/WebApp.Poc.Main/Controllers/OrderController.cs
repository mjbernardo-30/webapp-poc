using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApp.Poc.Common.Models;
using WebApp.Poc.Main.Helpers;

namespace WebApp.Poc.Main.Controllers
{
    public class OrderController : Controller
    {
        private readonly string _country;
        public OrderController(IOptions<CountryOptions> options)
        {
            _country = options.Value.CountryCode;
        }

        public IActionResult Index()
        {
            return Json(new { country = _country, endpoint = "Index", scope = "Regional" });
        }

        [CountrySpecific("SG")]
        public IActionResult TestSg()
        {
            return Json(new { country = _country, endpoint = "Index", scope = "SG" });
        }

        [CountrySpecific("TH")]
        public IActionResult TestTh()
        {
            return Json(new { country = _country, endpoint = "Index", scope = "TH" });
        }
    }
}
