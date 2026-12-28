[h1]Quasimorph Recycle Hotkey[/h1]


[h1]Important X Key[/h1]

This mod and the game both have the X key mapped and it is recommended to change one of the keys to a different key.

The game's key is at Options -> Keybindings -> Switch Page (Inspect).
This mod's key is at Mods -> Recycle and Amputate QoL -> "Recycle and take current page key"

They can both be set to X, but pressing the key will will switch the inspect page [i]and[/i] run the "take-all then recycle".  Which can be confusing.

A workaround is being researched for better compatibility with how the game handles keys.

[h1]Docs[/h1]

All functionality is configurable.

This mod can optionally let the player use amputation weapons directly from their inventory, without needing to equip them. This feature is disabled by default.

Note - To disable any hotkey, set the value to None in the settings.

Corpse screen:
[list]
[*]Hotkey for the recycle button.  Z by default.
[*]Hotkey to amputate all limbs.  A by default.
[*]Hotkey to take all items, and then recycle the rest.  X by default.
[*]Do not recycle certain items.  By default the items are: Ammo, Mine, Grenade, RepairKit, Parts.
[/list]

Containers in a Raid:
[list]
[*]Hotkey to recycle all items.  Z by default.  Excludes drop pod, shuttle, and quest storages.
[/list]

Optional and disabled by default:
[list]
[*]Allow amputations weapons in inventory to be used instead of needing to equip them.
[list]
[*]This will [i]always[/i] try to use a bone first.  Even if an amputation weapon is in hand.
[/list]
[*]Do not require a weapon to amputate.
[*]Automatically recycle items and amputate all limbs when the recycle hotkey is pressed.
[*]Do not automatically close the corpse window if there is more than one tab.  Ex, the corpse and floor items.
[/list]

Supports MCM which allows the user to edit the configuration from the Mods button on the main page.

See the Configuration section below for the options.

[h1]Filtering Out Items[/h1]

Use the mod "I Don't Want That! (Filter pickup items)" to avoid picking up items that are not wanted after recycle/amputation.  For example: legs, hands, flesh, more meat than is inventory, etc.

[h1]Configuration[/h1]

This mod can either be configured via the MCM's Mod button on the main menu, or directly in the config file.
Currently some values can only be edited in the config file.

The configuration file will be created on the first game run and can be found at [i]%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\QM_RecycleHotKey\config.json[/i].
[table]
[tr]
[td]Key
[/td]
[td]Default
[/td]
[td]Description
[/td]
[/tr]
[tr]
[td]RecycleCurrentPageKey
[/td]
[td]Z
[/td]
[td]Invokes the recycle/dismember action for the current page
[/td]
[/tr]
[tr]
[td]AmputateKey
[/td]
[td]A
[/td]
[td]Amputates all of the corpse's parts
[/td]
[/tr]
[tr]
[td]TakeAndRecycleCurrentPageKey
[/td]
[td]X
[/td]
[td]Invokes take action and then the recycle action
[/td]
[/tr]
[tr]
[td]RecycleAlsoAmputates
[/td]
[td]false
[/td]
[td]If true, will also amputate when the recycling hotkey is pressed
[/td]
[/tr]
[tr]
[td]AmputateWithoutWeapon
[/td]
[td]false
[/td]
[td]If true, will execute the amputation action without requiring or using a weapon that can amputate.
[/td]
[/tr]
[tr]
[td]AllowAmputationWeaponFromInventory
[/td]
[td]false
[/td]
[td]If enabled, will allow amputation weapons to be used from the inventory instead of requiring them to be equipped.  If 'Amputate Without Weapon' is enabled, this option is ignored. The weapon priority is: bone knife in backpack, then in hand.  Then any amputation in backpack, then in hand ordered by lowest price.  Ties for cost are upper left to lower right in backpack
[/td]
[/tr]
[tr]
[td]DoNotRecycleSpecialItems
[/td]
[td]true
[/td]
[td]If true, will not recycle items in the [i]DoNotRecycleItems[/i] list.
[/td]
[/tr]
[tr]
[td]DoNotRecycleItems
[/td]
[td]Ammo, Mine, Grenade, RepairKit, Parts
[/td]
[td]The categories to not recycle. * See the
[/td]
[/tr]
[tr]
[td]DoNoCloseWindowOnEmpty
[/td]
[td]false
[/td]
[td](See the DoNoCloseWindowOnEmpty Option section). If true, will prevent the game from automatically closing the corpse window if there is more than one tab."
[/td]
[/tr]
[/table]

To configure different hotkeys, valid key names can be found at the bottom of https://docs.unity3d.com/ScriptReference/KeyCode.html

There are some oddities such as the number 1 is actually Alpha1.

[h2]DoNoCloseWindowOnEmpty Option[/h2]

By default, the game will automatically close the corpse dialog if there was only one tab (one corpse, no piles around, etc.) and the corpse is completely empty when the Take All command is executed.  Normally the game doesn't include any tabs that were created by dropping items while that dialog is open.

Note:  At the time of writing, there is a bug where the game's "tab count" is incorrect and will always close the dialog if the current corpse tab is empty on "Take All".  A bug has been filed with the developers.

[h2]Recycle Items Keys[/h2]

This is a list of the current classes of items that can be used in the DoNotRecycleSpecialItems setting.
[code]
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
[/code]

[h1]Support[/h1]

If you enjoy my mods and want to buy me a coffee check out my [url=https://ko-fi.com/nbkredspy71915]Ko-Fi[/url] page.
Thanks!

[h1]Source Code[/h1]

Source code is available on GitHub at https://github.com/NBKRedSpy/QM_RecycleHotKey

[h1]Change Log[/h1]

See the CHANGELOG.md at https://github.com/NBKRedSpy/QM_RecycleHotKey/blob/main/CHANGELOG.md

[h1]Tags[/h1]

Disassemble, recycle, amputate, floor, ground, containers, storage, pile
