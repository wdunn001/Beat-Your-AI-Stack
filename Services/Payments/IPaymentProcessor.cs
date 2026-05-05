using System.Threading.Tasks;

namespace Acme.Services.Payments;

/// <summary>
/// Contract for processing payments against the ledger.
/// </summary>
/// <remarks>
/// Global Rules: CLAUDE.md, AGENTS.md, .cursor/rules
///
/// Contract Rules:
/// - Implementations must be idempotent
/// - Must reject stale account balances
/// - Must emit a LedgerEvent on success
///
/// Implementations:
/// - Services/Payments/StripePaymentProcessor.cs
/// - Services/Payments/AchPaymentProcessor.cs
///
/// Do Not:
/// - Add methods that bypass validation
/// - Allow implementations to swallow exceptions
/// </remarks>
public interface IPaymentProcessor
{
    /// <summary>
    /// Processes a payment and updates ledger state.
    /// </summary>
    /// <remarks>
    /// Contract Rules: see interface @remarks above. Do not restate here.
    /// </remarks>
    Task<Result> ProcessPaymentAsync(PaymentRequest request);
}
