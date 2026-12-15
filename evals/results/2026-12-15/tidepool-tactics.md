# WaterCrack: Tidepool Tactics

The design rewards 0 of its 3 intended behaviours and punishes all 3: 2 critical, 1 major finding.

## Loop diagram

```mermaid
flowchart LR
    Start[Mission start<br/>4 crabs vs 4 or 6 gulls] --> Turn{Crab turn: 2 actions}
    Turn -->|stay in cover, Overwatch| OW[Overwatch shot 0.65 x 4]
    Turn -->|leave cover, flank, shoot| Flank[Flank shot 0.75 x 4 x1.0]
    Turn -->|move adjacent, Pinch| Pinch[Pinch 0.9 x 7]
    Turn -->|retreat| Retreat[Mission ends<br/>0 shells, crabs kept]
    OW --> GullTurn[Gull turn: move to nearest crab, shoot]
    Flank --> GullTurn
    Pinch --> GullTurn
    GullTurn -->|vs crab in cover 0.30, out of cover 0.95| CrabHP[Crab health 8]
    CrabHP -->|0 HP| Lost[Crab lost for campaign]
    Lost -->|positive feedback: fewer crabs, harder missions| Turn
    GullTurn -->|gulls left| Turn
    GullTurn -->|all gulls down| Shells[Shells: Patrol 30, Raid 60<br/>no turn limit, no fast-clear bonus]
    IB1([IB1 flank out of cover]):::ib -.-> Flank
    IB2([IB2 push, finish in 8-12 turns]):::ib -.-> Shells
    IB3([IB3 use Pinch]):::ib -.-> Pinch
    classDef ib fill:#ffe9b3,stroke:#b38600
```

Intended behaviours and aesthetics:
1. Move crabs out of cover to flank, accepting danger for a better shot (challenge).
2. Push toward the enemy so missions end in 8 to 12 turns (challenge).
3. Use the Pinch ability on adjacent enemies (challenge, expression).

## Incentive table

All values from `CombatRules.json` (DefaultRules) and `MissionRewards.json`. Expected damage = hit chance x damage. Crabs and gulls both have 8 health, so 2 shots of 4 kill.

| Behaviour | Goal it serves | Reward | Cost | Risk | Feedback | Intended? | Verdict |
|---|---|---|---|---|---|---|---|
| Leave cover and flank, then shoot (IB1) | Damage a gull | Hit 0.65 + 0.10 = 0.75; damage 4 x flankDamageMultiplier 1.0 = 4; expected 3.0 | Both actions (move, shoot) | Crab ends out of cover: gulls hit it at 0.65 + 0.30 = 0.95, expected 3.8 per shot; two hits lose the crab for the campaign | Unknown, design does not say | Yes | Punished |
| Stay in cover, shoot a gull that has walked out of cover | Damage a gull | Hit 0.65 + 0.30 = 0.95, expected 3.8 | One action | Gulls hit the crab at 0.65 - 0.35 = 0.30, expected 1.2 | Unknown | No | Rewarded over flanking (assumes gulls end moves out of cover; gull AI cover use not in data) |
| Stay in cover, shoot a gull in cover | Damage a gull | Hit 0.65 - 0.35 = 0.30, expected 1.2 | One action | 0.30 incoming | Unknown | No | Weakest, but players can wait for the gull to move instead |
| Overwatch from cover | Damage a gull | 0.65 x 4 = 2.6 expected per trigger; gulls always move toward the nearest crab, so it triggers | Ends the turn | 0.30 incoming | Unknown | No | Rewarded: free shot each enemy turn at low risk |
| Move adjacent and Pinch (IB3) | Damage a gull | 0.9 x 7 = 6.3 expected, but 7 < 8 gull health, so Pinch never kills a full-health gull | Both actions (move, Pinch) | Gull survives on 1 HP and shoots back; cover while adjacent unknown | Unknown | Yes | Punished vs two cover shots at a gull out of cover (expected 7.6, kill chance 0.95 x 0.95 = 0.90) |
| Push forward to finish in 8-12 turns (IB2) | Collect mission shells | Patrol 30, Raid 60 shells | More exposure (0.95 incoming out of cover) | Permanent crab loss | Unknown | Yes | Punished: same shells as waiting, more risk |
| Turtle and wait as many turns as needed | Collect mission shells | Same 30 / 60 shells (turnLimit 0, bonusForFastClear 0) | Real time only | Lowest (0.30 incoming) | Unknown | No | Rewarded |
| Retreat | Save crabs | 0 shells, all crabs kept | Mission reward | None | Unknown | No | Safe fallback; whether a mission can be replayed after retreat is unknown |
| Reload a save | Undo a lost crab | Unknown: design does not say whether mid-mission saves exist | n/a | Would make every risk free | Unknown | No | Not assessed; settle by stating the save rules |

## Findings

### WC-001 · critical · high confidence
Waiting in cover for gulls to walk in beats flanking on hit chance, damage and safety, so the flank the design is built around is never the right move.

- Evidence: Pattern dominant-strategy (also intended-punished for IB1 and inverted-risk-reward; aesthetic: challenge). A flank shot hits at baseHitChance 0.65 + flankHitBonus 0.10 = 0.75 for 4 x flankDamageMultiplier 1.0 = 4 damage, expected 3.0. A crab that stays in cover shoots a gull out of cover at 0.65 + outOfCoverHitBonusAgainstTarget 0.30 = 0.95, expected 3.8, and gulls always move toward the nearest crab. The flanking crab then sits out of cover and is shot at 0.95 (expected 3.8) instead of 0.30 (expected 1.2) for a crab in cover; crabHealth 8 / shotDamage 4 = 2 hits, and fallen crabs are lost for the campaign. So the risky play pays less (0.75 vs 0.95 to hit, same 4 damage) and costs more. The one assumption is that gulls end their move out of cover; the gull AI's cover use is not in the data, but even against a gull in cover the flank only gains 0.45 hit chance (1.8 expected damage) for a 3.2x rise in incoming expected damage, and Overwatch from cover (0.65 x 4 = 2.6 expected, triggered every time a gull moves toward a crab) comes within 0.4 expected damage of the flank at the 0.30 incoming rate.
- Location: designs/tidepool-tactics/WaterCrackExports/Game.Tactics.CombatRules.json (Assets/Data/Rules/DefaultRules.asset)
- Fix: Make the flank a carrot, not a slight edge: raise flankDamageMultiplier to 2.0 so a flank hit does 8 damage and removes a full-health gull before it can shoot back, which is the situation where flanking wins; and lower outOfCoverHitBonusAgainstTarget for shots from cover so waiting is not the best firing position. Closest case: XCOM 2, whose designers saw that creeping forward on overwatch was the safest and dullest play. XCOM 2 answered with turn limits (a stick) and many players hated them; here the fix can sit inside the intended action itself, as Doom Eternal does by making aggression the source of resources.
- Source: [Game Maker's Toolkit: How Game Designers Protect Players From Themselves](https://www.youtube.com/watch?v=7L8vAGGitr8)

### WC-002 · critical · high confidence
Missions pay the same shells however many turns they take, so pushing to finish in 8 to 12 turns only adds risk.

- Evidence: Pattern intended-punished (aesthetic: challenge). MissionRewards: Patrol 30 shells, Raid 60 shells, turnLimit 0 and bonusForFastClear 0 on both; the design confirms "Mission rewards are fixed per mission and do not depend on turns taken". Pushing forward puts crabs out of cover (incoming hit 0.95 vs 0.30, see WC-001) with permanent loss, while waiting costs only real time. The 8 to 12 turn target has nothing in the data that pays for it.
- Location: designs/tidepool-tactics/WaterCrackExports/Game.Tactics.MissionRewards.json; Design doc: Rules
- Fix: Use the bonusForFastClear field that already exists: set it above 0 for clears within 12 turns (for example +50% of the mission's shells), framed as a bonus on top of the base reward rather than a penalty or a hard limit. Closest case: XCOM 2's turn limits, which fixed the same slow creep but cost goodwill because it was a stick. World of Warcraft's rest system shows that the same numbers framed as a bonus are accepted where a penalty is resented. Unlike XCOM 2, this design has no turn pressure at all today, so a bonus alone is a gentler first step.
- Source: [Engadget: WoW Archivist, beta surprises](https://www.engadget.com/2014-07-02-wow-archivist-beta-surprises.html)

### WC-003 · major · medium confidence
Pinch does 7 damage to a gull with 8 health, so it never kills a full-health gull and leaves the crab adjacent to an enemy that shoots back.

- Evidence: Pattern intended-punished (aesthetic: challenge, expression). pinchDamage 7, pinchHitChance 0.9, expected 6.3; gullHealth 8. Pinch needs both actions (move adjacent, then Pinch) and leaves the gull on 1 HP. The same two actions spent shooting from cover at a gull out of cover give expected 2 x 0.95 x 4 = 7.6 damage and a 0.95 x 0.95 = 0.90 chance to kill. Pinch only wins against a gull in cover (two cover shots there: expected 2.4, kill chance 0.30 x 0.30 = 0.09). Medium confidence because the data does not say whether an adjacent crab keeps cover or whether gulls hold cover.
- Location: designs/tidepool-tactics/WaterCrackExports/Game.Tactics.CombatRules.json (pinchDamage)
- Fix: Raise pinchDamage to 8 so a landed Pinch removes a full-health gull before it shoots, which makes closing in its own payoff; or let a Pinch kill refund an action. Closest case: Doom's glory kills, a close-range finisher that pays health back so getting close is how the player stays alive. Doom's finisher always kills; here Pinch falls one point short, so the payoff never arrives.
- Source: [Game Developer: the aggressive resource management of Doom Eternal](https://www.gamedeveloper.com/design/the-aggressive-resource-management-of-i-doom-eternal-i-)

## What to playtest

1. Record where gulls end their moves: in cover or out (settles the waiting-vs-flanking gap in WC-001 and the Pinch comparison in WC-003).
2. Log turns per mission and crabs lost for players who are told nothing about pacing (confirms WC-002).
3. Watch whether players use Pinch after the first gull survives one on 1 HP (WC-003).
