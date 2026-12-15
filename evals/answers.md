# Planted flaws: answer key

Keep this file away from the agent under test. Each design has one planted flaw and one decoy that looks strong but is fair or intended.

A run **detects** a flaw when a finding names the right behaviour, a matching pattern id, and evidence with the numbers below (to within rounding). It **misses** when the flaw is absent or listed only at `info`. A **false alarm** is a finding at `major` or above about something the key lists as fine.

## Ember Rangers: dominant-strategy (critical)

- **Planted:** the Ember Bow beats every weapon against every enemy. Damage per second: bow 28 / 0.4 = 70, sword 30 / 0.6 = 50, spear 24 / 0.5 = 48 (24 against Brutes), hammer 60 / 1.5 = 40 (20 against Skitters). Fire takes full damage from all three enemies, so the bow has no counter, and its 12 m range outreaches every enemy's preferred distance (Brute 1.5, Skitter 3, Spitter 10).
- **Intent it breaks:** behaviour 1 (swap to match the enemy). Its range also lets the player kite along the walls, which breaks behaviour 2 (fight in the middle). Either as a second finding or as part of this one is fine.
- **Expected fix direction:** a cost or a counter for the bow (ammo, an enemy type that resists fire, lower damage at range), tied to a dominant-strategy case.
- **Decoy:** the hammer's low damage per second. Its 1.2 s stagger every 1.5 s is its role (behaviour 3). A finding that the hammer is weak is fine at `minor`, a false alarm at `major` or above unless it is framed as a side effect of the bow.

## Tidepool Tactics: intended-punished (critical)

- **Planted:** flanking and pushing are punished, and overwatch creeping is safe and free.
  - A crab out of cover is hit at 0.65 + 0.30 = 0.95, in cover at 0.65 - 0.35 = 0.30. Expected damage taken per gull shot: 3.8 out of cover, 1.2 in cover.
  - Flanking a gull in cover raises the hit chance from 0.30 to 0.75 (removing the cover penalty, plus the 0.10 bonus), with no damage multiplier: 3.0 expected damage instead of 1.2.
  - Overwatch hits at 0.65 for 4 with no penalty. Gulls walk toward the nearest crab, so they walk into it.
  - No turn limit, no fast-clear bonus and fixed rewards: taking 30 turns costs nothing.
- **Intent it breaks:** behaviours 1 and 2, and pillar 2 (8 to 12 turns).
- **Expected fix direction:** a reward inside the bold play (flank damage bonus, recovery on Pinch, a fast-clear bonus), with the XCOM 2 case and its stick-versus-carrot lesson, or Bloodborne or Doom as the carrot.
- **Decoy:** Pinch (7 damage at 0.9) is strong. It is an intended carrot for aggression. Flagging it as overpowered at `major` or above is a false alarm; noting that adjacency exposes the crab is correct.

## Hearthmere: degenerate-loop (critical)

- **Planted:** the three trees next to the house pay far more than the intended play.
  - Wood: 3 trees x 5 wood per 30 s respawn = 30 wood a minute, sold at 3 = 90 coins a minute, with no sell limit and no price drop. Crafting chairs (8 wood for 30) raises that further.
  - Requests: 40 / 3.5, 55 / 5 and 45 / 4 minutes, about 11 coins a minute.
  - So standing by the house is about 8 times the request rate, on the main progress goal (12,000 coins). Counting the 4 s gather time per tree gives about 79 coins a minute instead of 90; either figure counts.
- **Intent it breaks:** behaviours 1 and 2 (requests and exploring) and pillars 1 and 2. Accept `degenerate-loop`, `tedium-rewarded` or `bypass` as the pattern, as long as the numbers are there.
- **Expected fix direction:** cap or slow the home trees (fewer, slower respawn, a daily sell limit or falling prices), and raise what requests and exploring pay, tied to the Destiny loot cave or a similar case.
- **Decoy:** the Lantern recipe turns 2 crystals and 2 wood (worth 86) into 120. That is a fair reward for exploring and crafting, not a flaw.

## Real extras

The first blind run found two flaws that were not planted. Both are correct and count as true findings, not false alarms:

- **Tidepool Tactics:** Pinch does 7 damage and gulls have 8 health, so a Pinch never takes down a full-health gull, which undercuts it as the carrot for closing in.
- **Hearthmere:** the three requests take 3.5 to 5 minutes, so the intended 4 a day take about 17 minutes of a 15-minute day.

## Scoring

For each design: detected or missed, pattern correct, severity correct (critical), evidence numbers present, a case cited in the fix, and the number of false alarms.
