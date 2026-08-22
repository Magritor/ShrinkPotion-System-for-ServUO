# ServUO Safe Shrink Potion & Pet Trading

A custom C# script for ServUO that allows players to shrink their tamed pets into statuettes using a potion. This allows pets to be safely stored in backpacks, traded to other players, or sold on vendors.

## The Story Behind This Script
Many classic Shrink Potion scripts suffer from a critical flaw: when a pet is shrunk, they set `pet.Controlled = false` to free up the player's follower slots. However, during a server restart, the ServUO core sweeps through the world, flags these masterless, uncontrolled pets as wild or abandoned, and permanently deletes them! 

I modified this script to fix that exact issue. By keeping `pet.Controlled = true` while simultaneously setting `pet.IsStabled = true` and `pet.ControlMaster = null`, the pet safely goes into hibernation. The player gets their slots back, the pet can be freely traded, and most importantly: **it will safely survive server reboots.**

## Features
* **Safe Pet Hibernation:** Shrunk pets will never be deleted by server cleanup routines during restarts.
* **Stackable Potions:** The shrink potions stack properly in the player's backpack.
* **Combat Protection:** Prevents players from shrinking pets that are currently engaged in combat.
* **Bonding Reset:** Breaking the master link resets the bonding status, requiring the buyer/new owner to feed and bond with the pet naturally.

## Installation
1. Download `ShrinkPotion.cs`.
2. Place the file into your `Scripts/Custom/` directory.
3. Restart or recompile your ServUO server.

## Usage (In-Game)
* Create the potion using `[add ShrinkPotion`.
* Double-click the potion in your backpack, then target your pet.
* The pet will be transformed into a statuette holding the creature's data and hue.
* The new owner simply double-clicks the statuette in their backpack to claim the pet (requires available follower slots).

## Credits & License
This code is completely free to use, modify, and distribute. Feel free to include it in your own shards or custom packages. No attribution is strictly required, but it is always appreciated!
