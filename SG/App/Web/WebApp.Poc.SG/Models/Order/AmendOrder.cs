using System.ComponentModel.DataAnnotations;

namespace WebApp.Poc.SG.Models.Order
{
    public sealed class AmendOrder
    {
        public string OrderId { get; set; } = string.Empty;
        public string FundName { get; set; } = string.Empty;
        public decimal CurrentAmount { get; set; }

        [Display(Name = "New amount")]
        [Range(typeof(decimal), "100", "1000000", ErrorMessage = "Amount must be between 100.00 and 1,000,000.00")]
        public decimal NewAmount { get; set; }
    }
}
