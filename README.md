# Destination

**Download:** [railroadermods.com/mod/destination](https://railroadermods.com/mod/destination) (virus-scanned releases), or install and keep it updated with the [Switchyard mod manager](https://github.com/jamesplotts/switchyard).

Source: https://github.com/jamesplotts/destination
Download: https://github.com/jamesplotts/destination/releases
Mod Catalog: https://jamesplotts.github.io/railroader-mods/#mod=destination

A Railroader mod for the 0.6 built-in mod loader. It adds **Destination** to a car's right-click menu. Pick it and the camera jumps to where that car is bound.

- **Where it looks:** the destination on the car's waybill. The game also fills that in from the car's **When Empty** / **When Loaded** choice, and when you send a car to be sold. If the car has no waybill, the menu uses its **Repair Destination**.
- **A destination that's another car,** such as a work car's "coupled to" destination, makes the camera follow that car.
- **A car with no destination** gets no Destination item, so the menu stays as the game made it.

## Install

1. In Railroader, turn on **Preferences > Features > Experimental > Allow Unsafe DLL Mods**, then restart the game.
2. Unzip into `Documents\Railroader\Mods\`. You should end up with `Mods\Destination\` holding Info.json, Destination.dll and 0Harmony.dll.
3. On the main menu, open **Mods** and enable Destination.

On Linux with Proton, the Mods folder is inside the game's prefix: `steamapps/compatdata/1683150/pfx/drive_c/users/steamuser/Documents/Railroader/Mods/`.

Includes Harmony by Andreas Pardeike (MIT).
