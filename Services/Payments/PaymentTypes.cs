namespace Acme.Services.Payments;

public record PaymentRequest(
    string AccountId,
    decimal Amount,
    string Currency,
    string IdempotencyKey);

public record LedgerEvent(string AccountId, decimal Amount, string ExternalId);

public record Result(bool Success, string? Id = null, string? Error = null)
{
    public static Result Ok(string? id = null, bool existing = false)
        => new(true, id);

    public static Result Reject(string reason) => new(false, Error: reason);
    public static Result Fail(string error) => new(false, Error: error);
}
