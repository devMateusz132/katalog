# Katalog

## Złamane reguły przy sprawdzaniu świeżą sesją

- Przy pierwszym sprawdzeniu: **0**
- Przy ostatnim sprawdzeniu (po przepisaniu reguł): **0**

## Plik z zasadami projektu w moim edytorze (Claude Code)

Źródło: [How Claude remembers your project — Claude Code Docs](https://code.claude.com/docs/en/memory#agents-md), stan na **2026-12-15**.

- **Nazwa:** `CLAUDE.md`.
- **Gdzie musi leżeć:** w folderze, w którym uruchamiasz Claude Code, albo w folderze nad nim (`./CLAUDE.md` lub `./.claude/CLAUDE.md`).
- **Czy czyta `AGENTS.md`:** tak, od wersji v2.1.277, gdy w projekcie nie ma `CLAUDE.md`; w pozostałych przypadkach przez import `@AGENTS.md` w `CLAUDE.md`.

Porównanie: GitHub Copilot w VS Code czyta `.github/copilot-instructions.md` albo `AGENTS.md` z głównego folderu repozytorium ([dokumentacja](https://code.visualstudio.com/docs/agent-customization/custom-instructions), 2026-12-15). Wspólny plik to `AGENTS.md`.
