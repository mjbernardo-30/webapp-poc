namespace WebApp.Poc.Common.Models.Order
{
    public sealed record OrderSummary(
    string OrderId,
    DateOnly TradeDate,
    string FundName,
    string Type,
    decimal Amount,
    string Status);
}
