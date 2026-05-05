using System.Threading.Tasks;
using Acme.Data;
using Acme.Infrastructure.Ach;

namespace Acme.Services.Payments;

/// <summary>
/// ACH-backed implementation of IPaymentProcessor.
/// </summary>
/// <remarks>
/// Contract: Services/Payments/IPaymentProcessor.cs
///
/// Implementation Notes:
/// - Idempotency enforced via (AccountId, IdempotencyKey) uniqueness in AchSubmissions
/// - Settlement is asynchronous; ProcessPaymentAsync returns once the file is queued
/// - NACHA file batching handled by AchClient, not this class
///
/// Dependencies:
/// - Services/Payments/IPaymentProcessor.cs
/// - Infrastructure/Ach/AchClient.cs
/// - Data/LedgerRepository.cs
///
/// Do Not:
/// - Block on settlement here (move to a background worker if needed)
/// - Skip the duplicate-submission check, even for "retry" calls
/// </remarks>
public class AchPaymentProcessor : IPaymentProcessor
{
    private readonly AchClient _ach;
    private readonly LedgerRepository _ledger;

    public AchPaymentProcessor(AchClient ach, LedgerRepository ledger)
    {
        _ach = ach;
        _ledger = ledger;
    }

    /// <summary>
    /// Queues an ACH submission and emits a ledger event once it is accepted.
    /// </summary>
    /// <remarks>
    /// Implementation Notes:
    /// - Returns once the file is queued; settlement happens out-of-band
    /// - Duplicate submissions are short-circuited via AchClient.IsDuplicateAsync
    ///
    /// Dependencies:
    /// - Infrastructure/Ach/AchClient.cs
    /// - Data/LedgerRepository.cs
    ///
    /// Do Not:
    /// - Block on settlement here
    /// - Skip the duplicate check, even on caller-driven retries
    /// </remarks>
    public async Task<Result> ProcessPaymentAsync(PaymentRequest request)
    {
        if (await _ledger.IsBalanceStaleAsync(request.AccountId))
            return Result.Reject("stale_balance");

        if (await _ach.IsDuplicateAsync(request.AccountId, request.IdempotencyKey))
            return Result.Ok(existing: true);

        var submission = await _ach.QueueAsync(
            accountId: request.AccountId,
            amount: request.Amount,
            idempotencyKey: request.IdempotencyKey);

        await _ledger.EmitAsync(new LedgerEvent(
            request.AccountId, request.Amount, submission.Id));

        return Result.Ok(submission.Id);
    }
}
