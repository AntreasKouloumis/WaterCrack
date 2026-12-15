# WaterCrack: Ember Rangers

The design rewards 0 of its 3 intended behaviours and punishes all 3 (one of them, fighting in the middle, on a player-behaviour assumption): 1 critical, 1 major, 1 minor finding.

## Loop diagram

```mermaid
flowchart LR
    Spawn[Enemies spawn at arena edge<br/>Brute, Skitter, Spitter] --> Approach[Walk to preferred distance<br/>Brute 1.5 m, Skitter 3 m, Spitter 10 m]
    Approach --> Fight{Player picks weapon}
    Fight -->|"Bow 70 DPS Fire, 12 m"| Kill[Wave cleared]
    Fight -->|"Sword 50 DPS Slash, 2 m"| Kill
    Fight -->|"Spear 48 DPS Pierce, 4 m"| Kill
    Fight -->|"Hammer 40 DPS Blunt, 2 m, 1.2 s stagger"| Kill
    Approach -->|contact / projectile damage| HP[Player health]
    Kill --> Upgrade[Pick 1 of 3 upgrades]
    Upgrade -->|positive feedback: stronger player clears faster| Fight
    Kill -->|next of 8 waves| Spawn
    IB1([IB1 swap to match enemy]):::ib -.-> Fight
    IB2([IB2 fight in the middle]):::ib -.-> Approach
    IB3([IB3 hammer stagger on Brute groups]):::ib -.-> Fight
    classDef ib fill:#ffe9b3,stroke:#b38600
```

Intended behaviours and aesthetics:
1. Swap weapons to match the enemy in front of you (challenge).
2. Fight in the middle of the arena, not along the walls (sensation, challenge).
3. Use the hammer's stagger to open up groups of Brutes (challenge).

## Incentive table

Damage per second = damage / secondsBetweenHits, times the enemy's damageTaken for that type. Time to kill (TTK) counts discrete hits: hits = ceil(health / damage per hit), TTK = (hits - 1) x secondsBetweenHits. All values from `WeaponData.json` and `EnemyData.json`.

| Behaviour | Goal it serves | Reward | Cost | Risk | Feedback | Intended? | Verdict |
|---|---|---|---|---|---|---|---|
| Bow only, every enemy | Clear the wave | 28/0.4 = 70 DPS vs all three (all take Fire 1.0). TTK: Brute 11 hits = 4.0 s, Skitter 3 hits = 0.8 s, Spitter 4 hits = 1.2 s | None (ammo -1, no swap) | Lowest: 12 m range beats every enemy's preferred distance (max 10 m). A lone Brute needs (12 - 1.5)/2 = 5.25 s to reach you, a Skitter (12 - 3)/6 = 1.5 s; both die first | Unknown, design does not say | No | Rewarded over every alternative; does not match intent |
| Swap to sword or hammer for Brutes (IB1, IB3) | Kill Brute | Sword 50 DPS, TTK 10 hits = 5.4 s; hammer 40 DPS, TTK 5 hits = 6.0 s | 0.2 s swap, must close to 2 m | Melee range of a 20 contact-damage enemy | Unknown | Yes | Punished vs bow (4.0 s from 12 m) |
| Swap to spear for Skitters (IB1) | Kill Skitter | 48 DPS, TTK 3 hits = 1.0 s | 0.2 s swap, range 4 m | Inside a 6 m/s enemy's 3 m preferred distance zone | Unknown | Yes | Punished vs bow (0.8 s from 12 m) |
| Swap to sword for Skitters | Kill Skitter | TTK 2 hits = 0.6 s | 0.2 s swap, range 2 m < Skitter's 3 m preferred distance, so the player must chase | Melee | Unknown | No | Faster on paper, but the reach gap makes the bow safer |
| Bow for Spitters (IB1) | Kill Spitter | 70 DPS, TTK 1.2 s, 12 m > Spitter's 10 m | None | Spitter 12 dmg every 2.0 s | Unknown | Yes | Rewarded, but only because the bow is also best everywhere else, so no swap is involved |
| Hammer stagger on a Brute group (IB3) | Control Brutes | 1.2 s stagger per 1.5 s swing (80% uptime) on the target hit | 40 DPS, slowest TTK | Other Brutes in the group: unknown whether the hammer hits more than one target (no area or target-count field in the data) | Unknown | Yes | Punished vs bow, which kills a lone Brute before it arrives; vs groups unknown |
| Fight in the middle (IB2) | Survive and clear | No reward tied to position in the data | Enemies converge from the full edge | Highest contact exposure | Unknown | Yes | Punished: nothing pays for being close |
| Kite at range / along the wall | Survive and clear | Same kills with the bow | Movement; player move speed unknown | Lower: keeps enemies at 12 m | Unknown | No | Likely rewarded (assumes kiting; player speed and spawn pattern missing) |
| Wait / retreat between waves | n/a | Unknown, no wave timer in the data | n/a | n/a | n/a | No | Not assessed |

## Findings

### WC-001 · critical · high confidence
The Ember Bow beats every other weapon against every enemy type, from the longest range, so there is no reason to swap weapons.

- Evidence: Pattern dominant-strategy (also intended-punished for IB1 and IB3; aesthetic: challenge). Bow 28 dmg / 0.4 s = 70 DPS, Fire, 12 m; sword 30 / 0.6 = 50 DPS, 2 m; spear 24 / 0.5 = 48 DPS, 4 m; hammer 60 / 1.5 = 40 DPS, 2 m. All three enemies take Fire at 1.0, so the bow keeps 70 DPS on all of them, while the spear drops to 24 DPS on Brutes (Pierce 0.5) and the hammer to 20 DPS on Skitters (Blunt 0.5). TTK on a Brute: bow 4.0 s, sword 5.4 s, hammer 6.0 s, spear 12.0 s. The bow's 12 m reach exceeds every preferred distance (Brute 1.5, Skitter 3, Spitter 10), and a Brute needs 5.25 s to walk from 12 m to contact, so a lone Brute dies 1.25 s before it touches the player. Swapping costs 0.2 s and always lands on a worse weapon. The bow also has ammo -1 and staggerSeconds 0 but no other cost.
- Location: designs/ember-rangers/WaterCrackExports/Game.Combat.WeaponData.json (Assets/Data/Weapons/Bow.asset); Design doc: Pillars 1 and 2
- Fix: Do not just lower the bow's damage, which hands dominance to the sword (50 DPS, no resistances). Give the bow a weakness that the enemy mix exposes: make one enemy resist Fire (for example the Brute at Fire 0.5, so the bow drops to 35 DPS and a 22-hit, 8.4 s TTK, slower than sword and hammer), and give the bow a cost that grows with use, such as finite ammo (the `ammo` field already exists, now -1) that refills from melee kills. Closest case: Ultima Online's tank-mage, where a hybrid kept the strengths of two roles and none of the weaknesses and crowded out the specialists. Here it is not a build but a weapon every player always carries, so the fix is a per-weapon weakness rather than a build restriction.
- Source: [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

### WC-002 · major · medium confidence
Nothing in the design pays the player for fighting in the middle of the arena, so holding distance and kiting is the safer way to the same kills.

- Evidence: Pattern intended-punished (aesthetic: sensation, challenge). No reward, resource or damage value in WeaponData or EnemyData depends on the player's position or distance. The best weapon (WC-001) works from 12 m and enemies hold at 1.5 to 10 m, so the lowest-risk play is to keep enemies near the edge of bow range. In a 30 m circular arena that means backing away, which pushes the player toward the walls. Rests on one assumption: that players kite, which depends on player move speed and the spawn pattern, neither of which is in the data.
- Location: Design doc: Pillars, 3. Close and dangerous; Design doc: Arena
- Fix: Put the reward inside close play, so pushing in is how the player resupplies: for example bow ammo or health that drops only from melee kills, or a damage bonus while enemies are within a few metres. Closest case: Doom Eternal, where glory kills give health and chainsaw kills give ammo, so attacking is how the player resupplies. Doom ties the reward to kill type; here distance or weapon class would be the trigger, since the weapons are the distinguishing tool.
- Source: [Game Developer: the aggressive resource management of Doom Eternal](https://www.gamedeveloper.com/design/the-aggressive-resource-management-of-i-doom-eternal-i-)

### WC-003 · minor · medium confidence
The hammer's stagger is meant to open groups of Brutes, but the data gives it no way to affect more than one target, and the bow makes the stagger unnecessary.

- Evidence: Pattern intended-punished (aesthetic: challenge). Hammer staggerSeconds 1.2 against secondsBetweenHits 1.5 gives 80% stagger uptime on the target hit, and a Brute TTK of 6.0 s (5 hits of 60). Against a single Brute that trades 0.6 s over the sword (5.4 s) for safety, which is fair. But WeaponData has no area, arc or target-count field, so whether a swing staggers more than one Brute is unknown; if it hits one, the rest of the group keeps attacking at 20 contact damage. Meanwhile the bow kills a Brute in 4.0 s from out of its reach (WC-001), so stagger protects against a threat the dominant play never faces.
- Location: designs/ember-rangers/WaterCrackExports/Game.Combat.WeaponData.json (Assets/Data/Weapons/Hammer.asset)
- Fix: Give the hammer an explicit area (a hit radius or cleave count) so one swing staggers several Brutes, and settle WC-001 first so Brutes reach the player at all. No case in cases.md fits a missing area value closely; the nearest lesson is Bloodborne's rally (put the payoff inside the behaviour you want), which rewards aggression with health rather than crowd control.
- Source: [GameSpot: Bloodborne encourages offensive combat](https://www.gamespot.com/articles/ps4-exclusive-bloodborne-features-health-regenerat/1100-6421712/)

## What to playtest

1. Play a mixed wave twice, bow only and swapping as intended, and compare clear time and damage taken (confirms WC-001 in play).
2. Track the player's distance from the arena centre over a run, with the current bow, to see whether players drift to the walls (WC-002).
3. Swing the hammer into a group of three Brutes and count how many are staggered (WC-003).
