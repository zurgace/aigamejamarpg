# Branch guideline

This is a guideline, not a hard rule.

Most work should be committed straight to `main`. That keeps the project from accumulating extra branches.

REX MODE works mainly on `main`. Elf (The Nose Knows) uses `the-nose-branch`.

- `main` is set up with Cursor plus Grok 4.7 and Opus 5.6.
- `claude-mode` is for Claude Code (Opus 5.6) work, and the Project coordinator works there until Grok 5 lands on the account.
- Once Grok 5 lands, Grok 5 is the main orchestrator.
- `google-mode` is for the anti-gravity Gemini Neon account.
- `grunt-mode` is for the local LLM, treated as the grunt worker.
- Elf uses `the-nose-branch`. Most other work still prefers `main`, as the earlier guideline says.
- Going forward, Grok's work uses `claude-mode` until Grok 5 is available on the account.
- Keep exactly five branches: `the-nose-branch`, `grunt-mode`, `google-mode`, `claude-mode`, and `main`. No other branches. This is a guideline, not a hard rule.
