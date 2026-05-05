# Beat-Your-AI-Stack

A project for examples on documenting your code for humans and robots — because good documentation and structure beats tooling any day.

## The series

This repo accompanies a series of articles arguing that most of what AI tooling vendors are selling can be replaced by writing code and documentation honestly.

1. [Inline Documentation Is Beating Your AI Stack](https://www.linkedin.com/pulse/inline-documentation-beating-your-ai-stack-william-dunn-dfs2f/) — why context belongs next to code, in the file the AI is already reading.
2. [The AI Development Communication Problem](https://www.linkedin.com/pulse/ai-development-communication-problem-always-william-dunn-j620e/) — why precise communication with AI requires the kind of vocabulary only experience produces.
3. **Defined Contract Documentation Is Beating Your AI Stack** — why shared rules belong on the contract, not duplicated across implementations. *(included in this repo as `defined-contract-documentation.md`)*

## What's in here

A minimal C# / .NET payment service that demonstrates both premises working together:

- `Services/Payments/IPaymentProcessor.cs` — the contract. Defines the rules every implementation must honor and lists known implementations by relative path.
- `Services/Payments/StripePaymentProcessor.cs` — Stripe-backed implementation. Points back to the contract and documents only Stripe-specific mechanics.
- `Services/Payments/AchPaymentProcessor.cs` — ACH-backed implementation. Same pattern, different mechanics.
- `Services/Payments/PaymentTypes.cs` — the supporting record types.

Plus the three config files that hold the global rules thin by design:

- `CLAUDE.md` — project defaults and the documentation hierarchy.
- `AGENTS.md` — how an agent should behave when editing files or changing contracts.
- `.cursor/rules` — local-only rules for the editor; the real rules still live in each file's `<remarks>`.

## The throughline

Reduce what the AI has to infer. Every rule a senior engineer would infer correctly is a rule the AI will infer incorrectly often enough to matter. The fix is not bigger retrieval systems — it's writing down what would otherwise be inferred, in the place the AI is already looking.
