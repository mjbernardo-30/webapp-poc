namespace WebApp.Poc.Common.Models.Customer
{
    public sealed record CustomerProfile(
    string CustomerId,
    string Name,
    string Segment,
    string RiskProfile);
}
