# Cases

Documented cases of designs rewarding the wrong play, and what the designers did about it. Every case names its pattern from [failure-patterns.md](failure-patterns.md), the problem, the response and its source. Tie each WaterCrack fix to the closest case, and say how the user's design differs from it.

All summaries are paraphrased. Follow the source link for the full account.

## Dominant strategies

### 1. Civilization series: Infinite City Sleaze
- **Pattern:** dominant-strategy
- **Problem:** Many bonuses applied per city, so fifty tiny cities beat five large ones, and the best play was to found settlements everywhere.
- **Response:** Civilization IV added a maintenance cost per city that grows with the total number of cities, so each new city costs more than the last.
- **Lesson:** A per-unit bonus needs a per-unit cost that scales.
- **Source:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

### 2. Ultima Online: the tank-mage
- **Pattern:** dominant-strategy
- **Problem:** A hybrid build could wear heavy armour and still cast strong damage spells, so it beat the specialised builds and crowded them out.
- **Response:** The column names the problem without describing a fix.
- **Lesson:** When a hybrid keeps both strengths and neither weakness, every specialist becomes worse than it.
- **Source:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

### 3. A Few Acres of Snow (2011): the Halifax Hammer
- **Pattern:** dominant-strategy
- **Problem:** Players found a dominant English strategy soon after release, because the game could be played for free on the web and was played very often.
- **Response:** A quick patch.
- **Lesson:** The more often a design is played, the sooner its crack is found. Plan for it before launch.
- **Source:** [Soren Johnson: When Digital Meets Physical](https://www.designer-notes.com/gd-column-22-when-digital-meets-physical/)

### 4. Overwatch (2018 to 2019): GOATS
- **Pattern:** dominant-strategy
- **Problem:** A composition of three tanks and three supports dominated high-level play and the professional league for nearly a year.
- **Response:** Repeated hero changes did not break it. Blizzard then locked teams to two of each role with Role Queue, which made the composition impossible, while saying the change was about team balance and queueing rather than the meta.
- **Lesson:** When tuning numbers cannot break a dominant combination, a structural rule can.
- **Source:** [Game Informer: Overwatch gets Role Queue](https://www.gameinformer.com/2019/07/18/overwatch-gets-role-queue-to-ensure-better-balanced-teams), [Hotspawn: Open Queue returns](https://www.hotspawn.com/?p=10707)

## Degenerate loops and tedium

### 5. Destiny (2014): the loot cave
- **Pattern:** degenerate-loop
- **Problem:** A cave respawned weak enemies without limit while players stood at a distance and shot into it. Drops scaled to the player, so it beat playing missions.
- **Response:** Bungie cut the spawn rate and, in the same update, raised the rewards for completing activities, saying hours of shooting into a dark hole was not how it wanted the game played. A second cave was closed a few weeks later.
- **Lesson:** Closing the crack is half the fix. Make the intended play pay more as well, or players find the next crack.
- **Source:** [Engadget: Bungie closes Destiny's Loot Cave](https://www.engadget.com/2014/09/25/bungie-closes-destinys-loot-cave-discusses-future-fixes/), [Engadget: another loot cave closed](https://www.engadget.com/2014/10/14/destiny-balances-weapons-shuts-down-another-loot-cave/)

### 6. Morrowind: training by repetition
- **Pattern:** degenerate-loop
- **Problem:** Skills rose with use of any kind, so running into a wall trained Athletics and jumping in place trained Acrobatics. Many players spent hours on these cheap repetitions.
- **Response:** The column names the problem without describing a fix.
- **Lesson:** Reward the use of a skill against a challenge, not the bare input.
- **Source:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

### 7. Civilization III: lumberjacking
- **Pattern:** degenerate-loop
- **Problem:** Chopping a forest gave a fixed lump of production, so the best play was to replant and chop forests across the empire, over and over.
- **Response:** The column calls the process tedious and describes no fix.
- **Lesson:** A renewable source of a one-off reward becomes a farm.
- **Source:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

### 8. Civilization series: lost overflow
- **Pattern:** tedium-rewarded
- **Problem:** Production or research beyond what an item needed was wasted, so careful players adjusted tax rates and rearranged citizens in every city, every turn, to avoid losing it.
- **Response:** Civilization IV carried the overflow into the next item, which removed the reason for the chore.
- **Lesson:** If value is lost unless the player babysits it, the design pays for babysitting.
- **Source:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

## Risk, reward and punished intent

### 9. Civilization III: reloading to reroll combat
- **Pattern:** inverted-risk-reward
- **Problem:** Players reloaded saves to undo lost battles, which made every risk free.
- **Response:** The game stored the random seed so a reload gave the same result. Fans felt cheated, so it became an option at game start, off by default.
- **Lesson:** Making outcomes stick protects risk, but players may resent losing an escape hatch. Consider letting them choose.
- **Source:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)

### 10. XCOM 2 (2016): turn limits
- **Pattern:** intended-punished
- **Problem:** In the previous game, the safest play was to creep forward with the whole squad on overwatch, which was slow and dull. The designers believed XCOM is at its best when the player takes risks.
- **Response:** Most missions got turn limits. Many players hated them and made mods to remove them, and creative director Jake Solomon said he had not expected such a strong reaction.
- **Lesson:** A stick works on behaviour but costs goodwill. Prefer a carrot inside the intended play.
- **Source:** [Game Maker's Toolkit: How Game Designers Protect Players From Themselves](https://www.youtube.com/watch?v=7L8vAGGitr8)

### 11. World of Warcraft beta (2004): rest
- **Pattern:** intended-punished
- **Problem:** To discourage marathon sessions, an early beta cut experience for characters who played too long. Players hated it.
- **Response:** Blizzard reframed the system as a rested bonus: double experience for a while after time away, then the normal rate.
- **Lesson:** The same numbers feel like a reward or a punishment depending on which side is the default.
- **Source:** [Engadget: WoW Archivist, beta surprises](https://www.engadget.com/2014-07-02-wow-archivist-beta-surprises.html)

### 12. Bloodborne (2015): rally
- **Pattern:** intended-punished (fixed by design)
- **Problem:** The designers wanted aggressive play, but a hit naturally pushes players to back off and heal.
- **Response:** After taking damage, the player can win back part of the lost health by striking an enemy within a short window, which gives counterattacks an incentive.
- **Lesson:** Put the recovery inside the behaviour you want.
- **Source:** [GameSpot: Bloodborne encourages offensive combat](https://www.gamespot.com/articles/ps4-exclusive-bloodborne-features-health-regenerat/1100-6421712/)

### 13. Doom (2016) and Doom Eternal (2020): resource kills
- **Pattern:** intended-punished (fixed by design)
- **Problem:** Shooters can reward hanging back and collecting pickups. id wanted "push forward" combat.
- **Response:** Glory kills give health and chainsaw kills give ammo. Eternal tightened the pickups in levels and added armour from setting enemies on fire, so attacking is how the player resupplies.
- **Lesson:** Scarcity plus a resource that only aggression yields turns the intended play into the safe play.
- **Source:** [Game Developer: the aggressive resource management of Doom Eternal](https://www.gamedeveloper.com/design/the-aggressive-resource-management-of-i-doom-eternal-i-)

## Bypasses

### 14. Diablo III (2012 to 2014): auction houses
- **Pattern:** bypass
- **Problem:** Gold and real-money auction houses let players buy their gear. Most players used them, and trading became a stronger motivation than the core loop of killing monsters for loot.
- **Response:** The former game director said at GDC 2013 that the auction houses really hurt the game. Blizzard closed both on 18 March 2014, alongside a loot overhaul.
- **Lesson:** If a side system delivers the core reward faster than the core loop, the core loop loses.
- **Source:** [Engadget: Diablo III director says auction houses really hurt the game](https://www.engadget.com/2013/03/28/diablo-3-director-jay-wilson-auction-houses-really-hurt-game/), [GameSpot: auction houses closing March 2014](https://www.gamespot.com/news/diablo-iii-auction-houses-closing-march-2014-6414544)

## A crack that is fine

### 15. Super Mario Bros.: the shell 1-up trick
- **Pattern:** none (intended)
- **Problem:** Bouncing a shell against a staircase gives endless extra lives.
- **Response:** Johnson treats it as a good exploit: it takes skill to pull off and rewards mastery, so nothing needed fixing.
- **Lesson:** Not every crack is a flaw. If the exploit is fun, takes skill, or players can opt out of it, report it at `info` or not at all.
- **Source:** [Soren Johnson: Water Finds a Crack](https://www.designer-notes.com/game-developer-column-17-water-finds-a-crack/)
