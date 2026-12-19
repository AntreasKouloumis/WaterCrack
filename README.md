<p align="center"><img src=".github/icon.png" width="96" alt="WaterCrack"></p>

# WaterCrack

Shows what your design rewards and punishes, and where that differs from what you intended.

**Design that holds water.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Takes your design, the play you intend, and your tuning data, and maps the loops as a diagram.
- Builds an incentive table: for every behaviour a player can choose, its reward, cost, risk and feedback, from your numbers.
- Flags where players will optimise the fun away: dominant strategies, farms, punished intent, rewarded tedium, inverted risk, bypasses and skills with no feedback.
- Reports each finding with a severity, the evidence, a fix tied to a documented case, and its source.

Named after Soren Johnson's column "Water Finds a Crack", on how players find and abuse any hole in a design. Also draws on Dan Cook's skill atoms, Raph Koster's atomic theory of fun, the MDA framework (Hunicke, LeBlanc and Zubek) and Adams and Dormans' work on game economies.

## Results

A fresh agent with only the skill audited three designs with one planted flaw each, without seeing the answer key.

| | |
|---|---|
| Planted flaws found | **3 of 3**, all at the right severity, with the numbers and a documented case |
| False alarms on the decoys | **0** |
| Unplanted flaws found | 2, both real |

Designs, answer key and the run: [evals](evals/README.md).

## Install

**Agent skill.** The skill is in the open [Agent Skills](https://agentskills.io) format, so it runs in any agent that reads SKILL.md files: Claude Code, Codex, Cursor, GitHub Copilot and others. Copy `skills/watercrack` into your agent's skills folder (for Claude Code: `.claude/skills/` in your project), or install it with:

```
npx skills add AntreasKouloumis/WaterCrack
```

**Unity package (optional).** Exports the tuning data in your ScriptableObjects to JSON for the skill. In Unity, open **Window > Package Manager**, click **+ > Install package from git URL...** and paste:

```
https://github.com/AntreasKouloumis/WaterCrack.git?path=/Packages/com.ludograde.watercrack
```

Requires Unity 6.0 or newer. Without it, the skill reads numbers from your files, code or design doc.

## Use

1. Write down the play you intend: what a good player should do, moment to moment and across a session.
2. **In Unity:** open **Window > Analysis > WaterCrack**, tick the ScriptableObject types that hold your numbers, and click **Export**. Or run `skills/watercrack/scripts/export-tuning.ps1` or `.sh` with the project closed.
3. **With an agent:** share the design and ask whether it rewards what you intend, or run `/watercrack` in Claude Code. You get the loop diagram, the incentive table, the findings in the shared [LudoGrade findings format](https://github.com/AntreasKouloumis/LudoGrade/blob/main/FINDINGS.md), and what to playtest.

## Sources

- [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)
- [Daniel Cook: The Chemistry of Game Design](https://www.gamedeveloper.com/design/the-chemistry-of-game-design)
- [Raph Koster: An atomic theory of fun game design](https://www.raphkoster.com/?p=4090)
- [Hunicke, LeBlanc and Zubek: MDA](https://users.cs.northwestern.edu/~hunicke/MDA.pdf)
- [Adams and Dormans: Game Mechanics, Advanced Game Design](https://www.oreilly.com/library/view/game-mechanics-advanced/9780132946728/)

The 15 documented cases, each with its own source, are in [cases.md](skills/watercrack/references/cases.md).

## License

MIT. See [LICENSE](LICENSE).
