---
name: watercrack
description: Audits a game design for what it actually rewards and punishes, and where that differs from the play the designer intended (dominant strategies, farms, punished intent, tedium, bypasses), with fixes tied to documented cases. Use when the user shares a game design doc, a mechanic or economy, tuning data, or a Unity project and asks whether the design works, what players will really do, or how to balance it. Also use to check a design made by another LudoGrade tool.
---

# WaterCrack

Players find the play that pays best for the least risk and effort, and they keep doing it even when it bores them. Water finds a crack. WaterCrack maps what a design rewards and punishes, compares that to what the designer intended, and reports each gap with evidence, a fix and the documented case behind it. Report in the LudoGrade findings format.

WaterCrack predicts from the design, the data and the code. It does not replace a playtest. Every number in a finding comes from the user's design, data or code, never from invention.

## What you need

- **The design.** A design doc, a pitch, a description in chat, or the project itself. If it is a Unity project, read the scripts that run the core loop.
- **The intended behaviours.** What should a good player do, moment to moment and across a session? This is the yardstick for everything else. If the user has not said, ask. If they cannot say, draft the list from the design's stated goals and ask them to confirm it before you go on.
- **The tuning data.** The numbers: rewards, costs, cooldowns, drop rates, spawn rates, prices. In a Unity project, values often live in ScriptableObjects. The WaterCrack package exports every asset of chosen types to JSON (see Step 1). JSON or CSV the user gives works too, and so do values read from code.

If the design is only a sketch with no numbers, say so in the opening line: findings will be about structure, and confidence stays at `medium` or below.

## Step 1: Collect the inputs

1. Read the design. Note its core loop: the action players repeat most, and what it earns.
2. Write the intended behaviours as a numbered list. For each one, name the MDA aesthetic it serves (challenge, discovery, expression, fellowship, fantasy, narrative, sensation, submission), as defined in [references/failure-patterns.md](references/failure-patterns.md).
3. Get the tuning data.
   - **In Unity, with the project open:** ask the user to open **Window > Analysis > WaterCrack**, tick the ScriptableObject types that hold tuning data, and press **Export**. The files land in `WaterCrackExports/`.
   - **With the project closed:** run `scripts/export-tuning.ps1` (Windows) or `scripts/export-tuning.sh` (macOS, Linux) with the project path and the type names. Batch mode fails while the project is open in the Editor.
   - **Otherwise:** read the values from the files or code the user points to.

## Step 2: Map the loops

Draw the economy as a Mermaid flowchart: where each resource comes from (sources), where it goes (sinks), what converts one into another, and the feedback loops between them. Mark a loop that feeds itself (more of X gives more X) as positive feedback, and a loop that slows the leader as negative feedback. Mark where each intended behaviour sits on the diagram.

Keep it to the systems that matter for the intended behaviours. A large game gets one diagram for the core loop first; add others only when a finding needs them.

## Step 3: Build the incentive table

One row per behaviour a player can choose. Include every intended behaviour and every alternative that reaches the same goal. Always consider the usual alternatives: wait, retreat, repeat the same action, farm one spot, reload, buy, skip, hand the task to a system.

| Behaviour | Goal it serves | Reward | Cost | Risk | Feedback | Intended? | Verdict |
|---|---|---|---|---|---|---|---|

- **Reward, cost, risk:** what and how much, from the data or code. Give the reward per minute when the data has both the amount and the time it takes, and show the arithmetic. Count the whole cycle: action time, cooldown or respawn, and travel when the data gives it; state any assumption. In a turn-based design, where waiting costs no time, compare per action or per turn instead, using expected values (chance times amount). If a value is not in the data, write `unknown` and say what would settle it. Never invent a tuning value.
- **Risk:** what the player can lose and whether they can undo it (reload, free retry, safe fallback). An undoable risk counts as no risk.
- **Feedback:** does the game show the player the result of doing this, at the moment they do it?
- **Verdict:** `rewarded` or `punished` compared to the alternatives for the same goal, then whether that matches the intent.

## Step 4: Check the patterns

Run the **Detect** test of every pattern in [references/failure-patterns.md](references/failure-patterns.md) against the table, the diagram and the data: dominant-strategy, degenerate-loop, intended-punished, tedium-rewarded, inverted-risk-reward, bypass and silent-atom. A behaviour can trip more than one pattern; report it under the one that explains the root cause and mention the others in the evidence.

Not every crack is a flaw. If an exploit takes skill, is fun to pull off, or is something players opt into, it can be a feature (the Super Mario Bros. shell trick in [references/cases.md](references/cases.md)). Report it at `info`, or leave it out.

## Step 5: Write the findings

One finding per root cause. Use the findings format in [references/findings-format.md](references/findings-format.md). WaterCrack ids are `WC-001`, `WC-002` and so on, and `version` is the WaterCrack version, `0.1.0`. Start each `evidence` with the pattern id and the aesthetic at stake, for example `Pattern: dominant-strategy. Aesthetic: challenge.`, since the format has no field for them. `location` is the file and line, the asset path, or the design doc section, as `path:line` or `path` or `Design doc: <section>`; join several with `; `. When you write the findings to a file, write the JSON object with `tool`, `version`, `target` and `findings`.

**Severity**, by how much of the game the gap changes:

- `critical`: it hits the core loop. A dominant strategy or a farm on the core loop, or an intended core behaviour that the design punishes. Most players will play a different game from the one designed.
- `major`: it hits a secondary system, a phase of the game, or the players who optimise: a bypass, a tedious chore that careful players will do, a dominant option within one choice.
- `minor`: a small edge that only heavy optimisers will find, or a cost that stays small.
- `info`: a crack that is fine as it is, or a framing note.

Within a severity, sort by how often a player meets it: core loop first.

**Confidence:**

- `high`: the table shows it with numbers from the data or code, and the arithmetic is in the evidence.
- `medium`: it rests on one assumption about how players behave, or on a value that is missing from the data.
- `low`: a lead only: the design is vague on this point, or it is a `silent-atom` with no playtest data.

**Evidence** is the table row and the numbers, with where they come from. Never invent a value as evidence. **Fix** names the change (a value, a rule, a new cost or reward); a fix may propose new values, as long as it says they are proposals to test. It names the closest case from [references/cases.md](references/cases.md), and says how this design differs from that case. If no case fits, say so and keep the finding at `medium` confidence or below. **Source** is the source of that case. With no fitting case, use the source of the pattern; for an `info` note with no pattern, use the source the note rests on.

## Step 6: Present the result

1. One line: how many intended behaviours the design rewards, how many it punishes, and the number of findings by severity. A behaviour counts as punished when any alternative for the same goal pays more for the same or less risk.
2. The loop diagram.
3. The incentive table.
4. The findings, in the Markdown form of the findings format, sorted as above.
5. **What to playtest:** up to three short checks that would confirm or rule out the `medium` and `low` findings, such as "time how long the first boss takes with and without the shield build".

Offer to apply the fixes. When you change tuning data or code, change only what the finding names, and keep the old values in the evidence so the user can compare.

## When another tool hands you a design

Rogueliter, Incrementalist and Vivarist end by handing their design to WaterCrack. Take the design and the intended behaviours they state as the inputs, skip the questions in Step 1 that they already answer, and run Steps 2 to 6.

## Limits

- WaterCrack predicts what players will do from the design. Playtest data, when there is some, beats any finding here.
- It reads numbers; it does not simulate the game. For economies with many interacting loops, suggest modelling them in a tool built for it, such as Machinations.
- It judges incentives, not difficulty, feel or performance. JuicePack covers feel and HitchHunt covers frame spikes.
