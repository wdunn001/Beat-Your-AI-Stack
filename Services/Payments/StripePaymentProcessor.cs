using System.Collections.Generic;
using System.Threading.Tasks;
using Acme.Data;
using Acme.Infrastructure.Stripe;

namespace Acme.Services.Payments;

/// <summary>
/// Stripe-backed implementation of IPaymentProcessor.
/// </summary>
/// <remarks>
/// Contract: Services/Payments/IPaymentProcessor.cs
///
/// Implementation Notes:
/// - Idempotency enforced via Stripe-Idempotency-Key header
/// - Retries handled by Polly policy registered in DI
/// - Accepts optional metadata dict via params overload for Stripe-specific tags
///
/// Dependencies:
/// - Services/Payments/IPaymentProcessor.cs
/// - Infrastructure/Stripe/StripeClient.cs
/// - Data/LedgerRepository.cs
///
/// Do Not:
/// - Move retry logic into this class
/// - Use the metadata overload for ledger-relevant data
/// </remarks>
public class StripePaymentProcessor : IPaymentProcessor
{
    private readonly StripeClient _stripe;
    private readonly LedgerRepository _ledger;

    public StripePaymentProcessor(StripeClient stripe, LedgerRepository ledger)
    {
        _stripe = stripe;
        _ledger = ledger;
    }

    /// <summary>
    /// Contract entry point — delegates to the metadata overload with no tags.
    /// </summary>
    /// <remarks>
    /// Contract Rules: see IPaymentProcessor.cs. Do not restate here.
    /// </remarks>
    public Task<Result> ProcessPaymentAsync(PaymentRequest request)
        => ProcessPaymentAsync(request, metadata: null);

    /// <summary>
    /// Stripe-specific overload that forwards arbitrary tags to the Charge API.
    /// </summary>
    /// <remarks>
    /// Implementation Notes:
    /// - metadata is sent as Stripe tags only; never read by ledger code
    /// - idempotency comes from request.IdempotencyKey via the Stripe header
    ///
    /// Dependencies:
    /// - Infrastructure/Stripe/StripeClient.cs
    /// - Data/LedgerRepository.cs
    ///
    /// Do Not:
    /// - Place ledger-relevant data in metadata
    /// - Catch StripeException here; let the Polly policy in DI handle retries
    /// </remarks>
    public async Task<Result> ProcessPaymentAsync(
        PaymentRequest request,
        IReadOnlyDictionary<string, string>? metadata)
    {
        if (await _ledger.IsBalanceStaleAsync(request.AccountId))
            return Result.Reject("stale_balance");

        var charge = await _stripe.ChargeAsync(
            idempotencyKey: request.IdempotencyKey,
            amount: request.Amount,
            currency: request.Currency,
            metadata: metadata);

        if (!charge.Succeeded)
            return Result.Fail(charge.Error);

        await _ledger.EmitAsync(new LedgerEvent(
            request.AccountId, request.Amount, charge.Id));

        return Result.Ok(charge.Id);
    }
}
