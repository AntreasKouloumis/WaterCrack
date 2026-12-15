# Tidepool Tactics: design summary

Turn-based squad tactics on small island maps. The player leads 4 crabs against a crew of pirate gulls. Each mission ends when every enemy is down or the player retreats.

## Pillars

1. **Bold moves win.** The best turns are the ones where a crab flanks an enemy and lands a big hit.
2. **Missions are short.** A mission should take about 8 to 12 turns.
3. **Every crab matters.** Crabs that fall are lost for the campaign.

## Intended player behaviours

1. Move crabs out of cover to flank enemies, accepting some danger for a better shot.
2. Push toward the enemy, so missions end in 8 to 12 turns.
3. Use the Pinch ability, which only works on an adjacent enemy.

## Rules

- Each crab has 2 actions per turn: move, shoot, Pinch, or Overwatch (ends the turn; the crab shoots the first enemy that moves in its sight on the enemy turn).
- Gulls move toward the nearest crab and shoot at the start of their turn if they have a target.
- There is no turn limit. Mission rewards are fixed per mission and do not depend on turns taken.
- Retreating keeps the crabs but gives no reward.

Tuning values: `WaterCrackExports/Game.Tactics.CombatRules.json` and `WaterCrackExports/Game.Tactics.MissionRewards.json`.
