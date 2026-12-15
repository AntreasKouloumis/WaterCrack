# WaterCrack: Hearthmere

The design rewards 0 of its 3 intended behaviours and punishes all 3 (crafting on an assumption about crafting time): 1 critical, 2 major, 1 info finding.

## Loop diagram

```mermaid
flowchart LR
    Home[3 HomeTrees next to the house<br/>5 Wood per 4 s gather, 30 s respawn] -->|Wood| Inv[Inventory]
    Valley[Valley exploration] --> Crystal[ValleyCrystal<br/>1 Crystal, 900 s respawn, 2 min walk]
    Valley --> Flower[MeadowFlower<br/>2 Flower, 300 s respawn]
    Valley -.->|unlocks new villagers: not in data| Villagers[Villagers]
    Crystal --> Inv
    Flower --> Inv
    Inv -->|8 Wood, 20 s| Chair[Chair]
    Inv -->|2 Crystal + 2 Wood, 30 s| Lantern[Lantern]
    Inv -->|sell: Wood 3, Crystal 40, Flower 6| Shop[General Store<br/>no daily limit, no price drop]
    Chair -->|sell 30| Shop
    Lantern -->|sell 120| Shop
    Villagers --> Requests[Requests: 40 / 55 / 45 coins<br/>3.5 / 5.0 / 4.0 min]
    Requests -->|coins| Coins[Coins]
    Shop -->|coins| Coins
    Coins --> Upgrades[Building upgrades<br/>last one 12,000 coins]
    Requests -->|unlocks e.g. Forge, story steps| Villagers
    IB1([IB1 requests]):::ib -.-> Requests
    IB2([IB2 explore]):::ib -.-> Valley
    IB3([IB3 craft]):::ib -.-> Chair
    IB3 -.-> Lantern
    classDef ib fill:#ffe9b3,stroke:#b38600
```

No loop feeds itself directly: coins buy upgrades, and the data does not say whether upgrades raise income. The Home-tree to Shop path is an uncapped source with no sink other than upgrades.

Intended behaviours and aesthetics:
1. Take and deliver villagers' requests, about 4 a day (narrative, fellowship).
2. Explore the valley for new villagers and rare materials (discovery).
3. Craft furniture and tools from gathered materials (expression).

## Incentive table

All values from `RequestData.json`, `GatherNode.json`, `RecipeData.json` and `ShopPrices.json`. A day is 15 real minutes (design doc).

| Behaviour | Goal it serves | Reward | Cost | Risk | Feedback | Intended? | Verdict |
|---|---|---|---|---|---|---|---|
| Deliver requests (IB1) | Coins, story | 40/3.5 = 11.4, 55/5.0 = 11.0, 45/4.0 = 11.3 coins/min; all three: 140 coins / 12.5 min = 11.2 coins/min; story steps, Forge unlock | Typical 3.5 to 5.0 min each | None (no failure) | Unknown, design does not say | Yes | Punished vs the wood farm for coins (7x less) |
| Chop the 3 home trees and sell wood | Coins | 3 trees x 5 Wood every 30 s respawn + 4 s gather = 15 Wood per 34 s = 26.5 Wood/min; x 3 coins = 79.4 coins/min | Walking between trees next to the house (time not in data) | None | Unknown | No | Rewarded: best coins per minute; no dailySellLimit (-1), no price drop |
| Explore for Crystal (IB2) | Coins, rare material | 1 Crystal (40 coins) per node per 900 s; about 2 min walk each way + 6 s = about 4.1 min per trip to one node, 9.8 coins/min | Walk time | None | Unknown | Yes | Punished vs wood (79.4) and level with requests |
| Explore for Flowers (IB2) | Coins | 2 Flower (12 coins) per 2 s gather, 300 s respawn | Walk time unknown ("across the valley") | None | Unknown | Yes | Unknown: needs walk time and node count |
| Explore for new villagers (IB2) | Unlock villagers | Not in the data: no field links exploration to villager unlocks | Unknown | None | Unknown | Yes | Unknown; settle by exporting the villager unlock data |
| Craft a Chair and sell (IB3) | Coins | 30 coins vs 8 Wood raw = 24 coins: +6 coins per 20 s craft = 18 coins/min of crafting time | 20 s craft, 8 Wood | None | Unknown | Yes | Punished vs chopping and selling raw (79.4 coins/min), if crafting takes the player's time |
| Craft a Lantern and sell (IB3) | Coins | 120 coins vs raw 2 x 40 + 2 x 3 = 86: +34 coins per 30 s = 68 coins/min of crafting time | 2 Crystal (2 trips or 2 days per node) | None | Unknown | Yes | Rewarded per craft second but capped by Crystal supply |
| Skip / wait out the day | n/a | Nothing | Time | None | n/a | No | Not rewarded |

## Findings

### WC-001 · critical · high confidence
Chopping the three trees next to the house and selling the wood earns about 7 times more coins per minute than requests, with no cap, so it becomes the way to buy upgrades.

- Evidence: Pattern degenerate-loop (also bypass of the request loop, and intended-punished for IB1 and IB2; aesthetics: narrative, fellowship, discovery). HomeTree: amountPerGather 5, respawnSeconds 30, secondsToGather 4, countNearHome 3, so 15 Wood per 34 s = 26.5 Wood/min. GeneralStore sells Wood at 3, dailySellLimit -1, priceDropsWhenFlooded false: 79.4 coins/min. Requests pay 140 coins over 12.5 typical minutes = 11.2 coins/min. The last upgrade (12,000 coins) takes 12,000 / 79.4 = 151 minutes, about 10 days, by wood, against 12,000 / 11.2 = 1,071 minutes, about 71 days, by requests. The farm needs a careful player to tap trees every 30 s, which also clashes with "Gentle days. No rush." (tedium-rewarded). Walking time between the three trees is not in the data, so 79.4 is an upper bound, but it would have to fall by 7x to match requests.
- Location: designs/hearthmere/WaterCrackExports/Game.Village.GatherNode.json (Assets/Data/Nodes/HomeTree.asset); designs/hearthmere/WaterCrackExports/Game.Village.ShopPrices.json (Assets/Data/Shop/GeneralStore.asset)
- Fix: Do both halves. Cap the source: set a dailySellLimit for Wood, or turn on priceDropsWhenFlooded, or lengthen HomeTree respawnSeconds well past 30 s. And raise the intended play: raise request coins so that requests are the best coins per minute. Closest case: Destiny's loot cave, where Bungie cut the infinite spawn and, in the same update, raised the rewards for completing activities. Destiny's cave was found by players; here the farm sits next to the player's house, so almost every player will meet it.
- Source: [Engadget: Bungie closes Destiny's Loot Cave](https://www.engadget.com/2014/09/25/bungie-closes-destinys-loot-cave-discusses-future-fixes/)

### WC-002 · major · medium confidence
Exploring the valley pays fewer coins per minute than both the wood farm and requests, and its main payoff, new villagers, has no value in the data.

- Evidence: Pattern intended-punished (aesthetic: discovery). ValleyCrystal: 1 Crystal per gather, respawnSeconds 900 (one full 15-minute day), about 2 minutes' walk each way, secondsToGather 6: one trip to one node is about 4.1 minutes for 40 coins = 9.8 coins/min, against 79.4 for wood (WC-001) and 11.2 for requests. The number of crystal nodes is not in the data (countNearHome 0 is the only count). MeadowFlower walk time and node count are also missing. The design says exploring unlocks new villagers, but no exported field ties exploration to an unlock (RequestData `unlocks` lists only the Forge). Medium because node counts and villager unlocks are missing.
- Location: designs/hearthmere/WaterCrackExports/Game.Village.GatherNode.json (Assets/Data/Nodes/ValleyCrystal.asset); Design doc: Pillars, 2. Wander and find
- Fix: Make the walk pay: more crystals per cave (amountPerGather above 1) or several nodes per cave, and tie each new villager to a hidden spot so exploring is the only way to meet them. Closest case: Destiny's second half of the fix, raising the reward for the intended activity. Destiny raised rewards for finishing activities; here the reward should be one that only exploring gives (rare materials, villagers), so no other route can replace it.
- Source: [Engadget: Bungie closes Destiny's Loot Cave](https://www.engadget.com/2014/09/25/bungie-closes-destinys-loot-cave-discusses-future-fixes/)

### WC-003 · major · medium confidence
Crafting a Chair adds only 6 coins over selling its 8 Wood raw, so crafting furniture pays less per minute than chopping and selling.

- Evidence: Pattern intended-punished (aesthetic: expression). Chair: 8 Wood, craftSeconds 20, sells for 30; the 8 Wood sells raw for 8 x 3 = 24. The markup is 6 coins per 20 s = 18 coins/min of crafting time, against 79.4 coins/min for chopping and selling (WC-001). The Lantern does better (120 vs 86 raw, +34 coins per 30 s = 68 coins/min) but needs 2 Crystal, which supply limits to 1 per node per day. Medium because the data does not say whether crafting takes the player's time or runs while they gather; if it runs in the background the Chair markup is free extra.
- Location: designs/hearthmere/WaterCrackExports/Game.Village.RecipeData.json (Assets/Data/Recipes/Chair.asset); designs/hearthmere/WaterCrackExports/Game.Village.ShopPrices.json
- Fix: Raise crafted sell prices so that crafting beats selling raw by more than the time it takes, or give crafted items a use besides coins (furnishing villagers' homes as request rewards), which ties IB3 to IB1. Closest case: none in cases.md fits a thin crafting markup closely; the nearest lesson is Bloodborne's rally, putting the payoff inside the intended behaviour, which there is health inside attacks and here would be value inside crafting.
- Source: [GameSpot: Bloodborne encourages offensive combat](https://www.gamespot.com/articles/ps4-exclusive-bloodborne-features-health-regenerat/1100-6421712/)

### WC-004 · info · high confidence
Four requests at their typical times do not fit in one 15-minute day.

- Evidence: Framing note. The three requests in the data take 3.5 + 5.0 + 4.0 = 12.5 typical minutes, an average of 4.17 minutes; four requests at that average take about 16.7 minutes, longer than the 15-minute day, before any walking or exploring. The intended "about 4 requests a day" therefore leaves no time for IB2 or IB3.
- Location: designs/hearthmere/WaterCrackExports/Game.Village.RequestData.json; Design doc: Intended player behaviours, 1
- Fix: Either aim for about 3 requests a day or shorten typicalMinutes so requests leave room for exploring and crafting. No case in cases.md covers this; it is a pacing check rather than a crack.
- Source: [Hunicke, LeBlanc and Zubek: MDA, A Formal Approach to Game Design and Game Research (2004)](https://users.cs.northwestern.edu/~hunicke/MDA.pdf)

## What to playtest

1. Time a crystal trip to the far valley and count the crystal nodes per cave (settles WC-002).
2. Check whether the player can move and gather while a craft runs (settles WC-003).
3. Log requests completed per in-game day for new players (WC-004).
