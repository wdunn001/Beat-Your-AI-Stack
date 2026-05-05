# Agent behaviour
Extends CLAUDE.md — read that first.

# Documentation tasks
When asked to add or update documentation:
- Read the file header first. It defines local rules.
- Match existing patterns — do not invent new ones.
- Never shorten a "Do Not" section. Only append.

# Before editing any file
1. Read its header comment
2. List the dependencies named there
3. Confirm those files exist before proceeding

If a referenced file is missing, stop and report.
Do not assume the path is wrong.

# Contract changes
When modifying an interface or base class:
1. Read the Implementations list in its <remarks>
2. Confirm each listed file exists
3. If a Contract Rule changes, every implementation must be reviewed

If the Implementations list is missing or stale, stop and report.

# When to stop and ask
- An XML doc rule conflicts with CLAUDE.md
- A dependency path doesn't resolve
- You're unsure which layer owns a piece of logic
