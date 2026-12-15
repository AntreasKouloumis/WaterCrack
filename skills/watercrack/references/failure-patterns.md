# Failure patterns

The ways a design rewards something other than what its designer meant. Each pattern has an id that findings use, how to spot it in the incentive table, what it does to play, the usual fixes, and the sources behind it. The cases named here are in [cases.md](cases.md).

The rule behind all of them: players will find the play that pays best for the least risk and effort, and keep doing it even when it bores them. Soren Johnson calls this "water finds a crack", and says that, given the chance, players will optimize the fun out of a game.

## dominant-strategy: one option beats all the others

- **Detect:** In the incentive table, one behaviour has the highest reward per minute and the lowest or equal risk of all the behaviours that compete for the same choice, in every situation the design describes. Check the tuning data for an option whose numbers beat another's on every column (more damage, less cost, same cooldown). Also check where a behaviour scales and its rivals do not: a per-unit bonus with no per-unit cost makes "more units" dominant.
- **Effect:** The choice stops being a choice. Players who find it play one way, and the content built for the other options goes unused.
- **Fix:** Give the dominant option a cost that grows with use (upkeep, diminishing returns, a counter), or give the others a situation where they win. Do not just lower its number until it is worse: that moves the dominance to the next option.
- **Cases:** Infinite City Sleaze (Civilization), the tank-mage (Ultima Online), GOATS (Overwatch).
- **Sources:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/), [Adams and Dormans: Game Mechanics, Advanced Game Design, ch. 6, feedback structures](https://www.oreilly.com/library/view/game-mechanics-advanced/9780132946728/ch06.html)

## degenerate-loop: a loop that pays without playing

- **Detect:** A behaviour in the table whose reward does not depend on the skill or decision the design is about: the player repeats an input, waits, or stands in one place, and the reward keeps coming. Look in the tuning data for rewards with no cap per time window, enemies or resources that respawn without limit, and rewards that scale to the player regardless of what they did.
- **Effect:** Players farm it. Progress comes from hours spent, not from play, and everything the loop skips loses its value.
- **Fix:** Tie the reward to the intended action (completion, not kills; first clear, not repeats), cap it per time window, or remove the infinite source. Bungie closed the Destiny loot cave and, in the same update, raised the rewards for finishing activities, so the intended play paid better instead of only removing the exploit.
- **Cases:** Destiny loot cave, Morrowind skill training, Civilization III lumberjacking.
- **Sources:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/), [Engadget: Bungie closes Destiny's Loot Cave](https://www.engadget.com/2014/09/25/bungie-closes-destinys-loot-cave-discusses-future-fixes/)

## intended-punished: the play you want costs the player

- **Detect:** Take each intended behaviour from the design's own list. In the incentive table, find a safer or cheaper alternative that reaches the same goal. If the intended behaviour has more risk, more cost or less reward than that alternative, the design punishes it. Typical signs: aggression with no payoff over caution, exploring with no reward over the main path, risky play that loses resources the safe play keeps.
- **Effect:** Players drift to the safe alternative, and the game they experience is slower and duller than the one designed.
- **Fix:** Put the reward inside the intended behaviour, so doing it is how you recover or progress. Bloodborne's rally lets the player win back lost health by attacking soon after a hit, and Doom Eternal drops ammo, health and armour from specific kills, so pushing forward is how you resupply. A deadline (XCOM 2's turn limits) also works, but players resent a stick more than a carrot: World of Warcraft's beta cut experience for long sessions and players hated it, while the same numbers framed as a rested bonus were accepted.
- **Cases:** Bloodborne rally, Doom Eternal resource kills, XCOM 2 turn limits, World of Warcraft rest.
- **Sources:** [GameSpot: Bloodborne encourages offensive combat](https://www.gamespot.com/articles/ps4-exclusive-bloodborne-features-health-regenerat/1100-6421712/), [Game Developer: the aggressive resource management of Doom Eternal](https://www.gamedeveloper.com/design/the-aggressive-resource-management-of-i-doom-eternal-i-), [Game Maker's Toolkit: How Game Designers Protect Players From Themselves](https://www.youtube.com/watch?v=7L8vAGGitr8), [Engadget: WoW Archivist, beta surprises](https://www.engadget.com/2014-07-02-wow-archivist-beta-surprises.html)

## tedium-rewarded: boring busywork pays

- **Detect:** A behaviour in the table with low risk, low engagement and a small but reliable reward, often a chore repeated many times (rearranging, re-checking, micromanaging every turn) that a careful player must do to avoid losing value. Look for value that is lost unless the player acts at the right moment: waste on overflow, decay, rounding.
- **Effect:** Players who want to play well are pushed into tedious work. Johnson notes that players will trade their time for safety even when it undermines their own enjoyment.
- **Fix:** Remove the loss that makes the chore pay: carry overflow forward, automate the optimal choice, or make the chore's gain too small to matter.
- **Cases:** Civilization production overflow, Morrowind skill training.
- **Sources:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

## inverted-risk-reward: the safe option pays more

- **Detect:** In the table, sort competing behaviours by risk. If reward does not rise with risk, or a lower-risk behaviour pays the same or more, the risk is not worth taking. Include the player's ability to undo risk: a reload, a free retry or a guaranteed fallback makes every risk free.
- **Effect:** Players stop taking risks, or remove risk by other means (reloading saves), and the tension the design relies on disappears.
- **Fix:** Make reward climb with risk, and make outcomes stick. Civilization III kept the random seed in save files, so reloading did not change a combat result. Players felt cheated, and Johnson's team later made it an option, off by default.
- **Cases:** Civilization III save-scumming, XCOM 2 turn limits.
- **Sources:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

## bypass: a system skips the core loop

- **Detect:** A behaviour that delivers the core loop's reward (gear, power, progress) through a different route that never touches the core activity: a market, a shop, a gift, a skip. Compare its reward per minute to the core loop's. If the bypass wins, the core loop's reward loses its meaning.
- **Effect:** The thing the game is about stops being the way to progress. Players optimise the side system instead.
- **Fix:** Keep the core reward tied to the core activity (bind items to the finder, limit trade), or make the bypass cost more than playing. Blizzard closed Diablo III's auction houses; its former director said they really hurt the game because trading had become a bigger motivator than killing Diablo.
- **Cases:** Diablo III auction houses.
- **Sources:** [Engadget: Diablo III director says auction houses really hurt the game](https://www.engadget.com/2013/03/28/diablo-3-director-jay-wilson-auction-houses-really-hurt-game/)

## silent-atom: a skill with no feedback

- **Detect:** Use Daniel Cook's skill atom: action, simulation, feedback, then the player's updated model. For each intended behaviour, check that the game shows the result of doing it (and of not doing it). A behaviour whose payoff is invisible, delayed past the player's attention, or mixed into other numbers will not be learned. Also check the chain: a skill nothing later depends on gets abandoned (Cook's burnout).
- **Effect:** Players do not learn the behaviour you designed, or learn it and drop it because nothing after it uses it.
- **Fix:** Add clear feedback at the moment of the action, and make a later atom depend on the skill so it stays useful.
- **Cases:** none in cases.md yet; report findings of this pattern at `low` confidence unless playtest data shows it.
- **Sources:** [Daniel Cook: The Chemistry of Game Design](https://www.gamedeveloper.com/design/the-chemistry-of-game-design), [Raph Koster: An atomic theory of fun game design](https://www.raphkoster.com/?p=4090)

## Reading the aesthetics

MDA (Hunicke, LeBlanc and Zubek) separates mechanics (the rules and data), dynamics (what players do with them) and aesthetics (what they feel). A designer sets mechanics and hopes for aesthetics; players meet the aesthetics first. Every pattern above is a gap between the dynamics the mechanics produce and the ones the designer intended. Name the aesthetic the intended behaviour serves (challenge, discovery, expression and so on) in each finding, so the fix protects it.

- **Source:** [Hunicke, LeBlanc and Zubek: MDA, A Formal Approach to Game Design and Game Research (2004)](https://users.cs.northwestern.edu/~hunicke/MDA.pdf)
