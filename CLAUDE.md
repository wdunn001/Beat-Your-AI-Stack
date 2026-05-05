# Project context
Financial services API. Payments are the core domain.
C# / .NET. Postgres via EF Core.

# Documentation philosophy
Context lives next to code, not in external docs or this file.
Each module owns its own rules via XML doc comments.
This file sets defaults only.

# Global defaults (override locally in <remarks>)
- All public types and methods require XML doc with <remarks>
- <remarks> must include: Business / Contract Rules, Dependencies, Do Not
- Relative paths only in Dependencies
- 5–12 lines per block. More than that belongs at a higher level.

# Documentation hierarchy
Rules live at the layer they apply to. Never duplicate across layers.

- Global rules: this file, AGENTS.md, .cursor/rules
- Contract rules: on the interface or base class
- Implementation rules: on the implementing type

When documenting an interface or base class:
- Reference global rules with: "Global Rules: CLAUDE.md, AGENTS.md, .cursor/rules"
- Define Contract Rules every implementation must honor
- List known Implementations by relative path
- Use Do Not for what implementations are forbidden from doing

When documenting an implementation:
- Reference the contract with: "Contract: <relative path>"
- Document only what is specific to this implementation
- Do not restate Contract Rules
- Use Do Not for what this specific code must not do

Before editing an implementation, read its Contract first.
Before editing a contract, list its Implementations and check them.

# What NOT to document here
Module-specific rules belong in that module's file headers.
Keep this file under 60 lines.
