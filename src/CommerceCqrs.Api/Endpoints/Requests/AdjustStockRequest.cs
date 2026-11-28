namespace CommerceCqrs.Api.Endpoints.Requests;

public sealed record AdjustStockRequest(int QuantityDelta, string Reason);
