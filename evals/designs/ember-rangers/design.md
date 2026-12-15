# Ember Rangers: design summary

Top-down arena action game. One player fights waves of enemies in a closed arena, 8 waves per run. Between waves the player picks one upgrade from three.

## Pillars

1. **Read the room.** Each wave mixes enemy types, and each type is best answered by a different weapon.
2. **Switch on the fly.** The player carries all four weapons and swaps with one button (0.2 s swap time).
3. **Close and dangerous.** The fun is in the middle of the arena, dodging through crowds.

## Intended player behaviours

1. Swap weapons to match the enemy in front of you: sword or hammer for armoured Brutes, spear for fast Skitters at medium range, bow for Spitters that hang back.
2. Fight in the middle of the arena, not along the walls.
3. Use the hammer's stagger to open up groups of Brutes.

## Weapons

See `WaterCrackExports/Game.Combat.WeaponData.json`. Damage per hit, seconds between hits, range in metres, damage type.

## Enemies

See `WaterCrackExports/Game.Combat.EnemyData.json`. Health, speed in metres per second, preferred distance from the player, and damage taken per damage type (1 = full, 0.5 = half).

## Arena

Circular, 30 m across. Enemies spawn at the edge and walk toward their preferred distance.
