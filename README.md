# Quasimorph Recycle Hotkey

![thumbnail icon](media/thumbnail.png)

# Important X Key
This mod and the game both have the X key mapped and it is recommended to change one of the keys to a different key.

The game's key is at Options -> Keybindings -> Switch Page (Inspect).
This mod's key is at Mods -> Recycle and Amputate QoL -> "Recycle and take current page key"

They can both be set to X, but pressing the key will will switch the inspect page *and* run the "take-all then recycle".  Which can be confusing.

A workaround is being researched for better compatibility with how the game handles keys.

# Docs
All functionality is configurable. 

This mod can optionally let the player use amputation weapons directly from their inventory, without needing to equip them. This feature is disabled by default.

Note - To disable any hotkey, set the value to None in the settings.

Corpse screen:
* Hotkey for the recycle button.  Z by default.
* Hotkey to amputate all limbs.  A by default.
* Hotkey to take all items, and then recycle the rest.  X by default.
* Do not recycle certain items.  By default the items are: Ammo, Mine, Grenade, RepairKit, Parts.  

Containers in a Raid:
* Hotkey to recycle all items.  Z by default.  Excludes drop pod, shuttle, and quest storages.

Optional and disabled by default:
* Allow amputations weapons in inventory to be used instead of needing to equip them.
    * This will *always* try to use a bone first.  Even if an amputation weapon is in hand.
* Do not require a weapon to amputate.
* Automatically recycle items and amputate all limbs when the recycle hotkey is pressed.
* Do not automatically close the corpse window if there is more than one tab.  Ex, the corpse and floor items.

Supports MCM which allows the user to edit the configuration from the Mods button on the main page.

See the [Configuration](#configuration) section below for the options.  

# Filtering Out Items
Use the mod "I Don't Want That! (Filter pickup items)" to avoid picking up items that are not wanted after recycle/amputation.  For example: legs, hands, flesh, more meat than is inventory, etc.

# Configuration

This mod can either be configured via the MCM's Mod button on the main menu, or directly in the config file.
Currently some values can only be edited in the config file.

The configuration file will be created on the first game run and can be found at `%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\QM_RecycleHotKey\config.json`.

|Key|Default|Description|
|--|--|--|
|RecycleCurrentPageKey|Z|Invokes the recycle/dismember action for the current page|
|AmputateKey|A|Amputates all of the corpse's parts|
|TakeAndRecycleCurrentPageKey|X|Invokes take action and then the recycle action|
|RecycleAlsoAmputates|false|If true, will also amputate when the recycling hotkey is pressed|
|AmputateWithoutWeapon|false|If true, will execute the amputation action without requiring or using a weapon that can amputate.|
|AllowAmputationWeaponFromInventory|false| If enabled, will allow amputation weapons to be used from the inventory instead of requiring them to be equipped.  If 'Amputate Without Weapon' is enabled, this option is ignored. The weapon priority is: bone knife in backpack, then in hand.  Then any amputation in backpack, then in hand ordered by lowest price.  Ties for cost are upper left to lower right in backpack|
|DoNotRecycleSpecialItems|true|If true, will not recycle items in the `DoNotRecycleItems` list.|
|DoNotRecycleItems|Ammo, Mine, Grenade, RepairKit, Parts|The categories to not recycle. * See the |
|DoNoCloseWindowOnEmpty|false|(See the [DoNoCloseWindowOnEmpty Option section](#donoclosewindowonempty-option)). If true, will prevent the game from automatically closing the corpse window if there is more than one tab."

To configure different hotkeys, valid key names can be found at the bottom of https://docs.unity3d.com/ScriptReference/KeyCode.html

There are some oddities such as the number 1 is actually Alpha1.

## DoNoCloseWindowOnEmpty Option
By default, the game will automatically close the corpse dialog if there was only one tab (one corpse, no piles around, etc.) and the corpse is completely empty when the Take All command is executed.  Normally the game doesn't include any tabs that were created by dropping items while that dialog is open.

Note:  At the time of writing, there is a bug where the game's "tab count" is incorrect and will always close the dialog if the current corpse tab is empty on "Take All".  A bug has been filed with the developers.

## Recycle Items Keys
This is a list of the current classes of items that can be used in the DoNotRecycleSpecialItems setting.

```
Weapon
ThrowableWeapon
Helmet
Armor
Leggings
Boots
Backpack
Vest
Ammo
Food
Drink
Alcohol
Pills
Syringe
Medpack
Dressing
Parts
RepairKit
MilitaryBarter
ScienceBarter
IndustrialBarter
ValuableBarter
Turret
Cyborg
Mine
Grenade
QuasiArtefact
QuasiPact
QuasiOrgan
Data
Blueprint
Organ
QuestItem
BioAug
CyberneticAug
QuasiAug
```
# Support
If you enjoy my mods and want to buy me a coffee check out my [Ko-Fi](https://ko-fi.com/nbkredspy71915) page.
Thanks!

# Source Code
Source code is available on GitHub at https://github.com/NBKRedSpy/QM_RecycleHotKey

# Change Log
See the CHANGELOG.md at https://github.com/NBKRedSpy/QM_RecycleHotKey/blob/main/CHANGELOG.md

# Tags
Disassemble, recycle, amputate, floor, ground, containers, storage, pile
