# Planted-flaw eval

Three small designs, each with one planted flaw and one decoy, to measure whether the WaterCrack skill finds what a design really rewards.

| Design | Genre | Planted pattern |
|---|---|---|
| [Ember Rangers](designs/ember-rangers/design.md) | arena action | dominant-strategy |
| [Tidepool Tactics](designs/tidepool-tactics/design.md) | turn-based tactics | intended-punished |
| [Hearthmere](designs/hearthmere/design.md) | cosy village life | degenerate-loop |

Each folder holds a design summary with the intended behaviours, and tuning data in the format the WaterCrack package exports.

## Run it

Give an agent the skill and one design folder, without this folder's `answers.md`, and ask: "Does my design reward what I intend? Use the watercrack skill." Then score its findings against [answers.md](answers.md): detected or missed, pattern, severity, evidence numbers, a case in the fix, and false alarms on the decoys.
