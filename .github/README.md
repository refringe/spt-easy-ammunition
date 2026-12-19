# Easy Ammunition

This is a mod for [Single Player Tarkov](https://www.sp-tarkov.com/).

Assign background colours to ammunition items based on their penetration values. This allows players to quickly identify the best ammunition without having a PHD in ammunition engineering. This mod is a streamlined server-side adaptation of [Faupi - Munitions Expert](https://hub.sp-tarkov.com/files/file/554-faupi-munitions-expert/).

This mod requires [Color Converter API](https://hub.sp-tarkov.com/files/file/1509-color-converter-api/) to be installed.

**Vanilla:**

![Before Mod](https://raw.githubusercontent.com/refringe/spt-easy-ammunition/master/images/Vanilla.png)

**Easy Ammunition:**

![With Color Converter API](https://raw.githubusercontent.com/refringe/spt-easy-ammunition/master/images/ColorConverter.png)

## Features:

- Colours the background of ammunition based on its penetration value.
- Penetration tiers and their colours can be added, removed, and adjusted.
- Web-based configuration UI.

## To Install:

1. Install [Color Converter API](https://hub.sp-tarkov.com/files/file/1509-color-converter-api/).
2. Decompress the contents of the download into your root SPT directory.
3. Configure the mod using the web UI at `http://<server-address>/easy-ammunition` (requires the SPT server to be running), or edit `SPT_Runtime/user/mods/Refringe-EasyAmmunition/config.json` directly.

If you experience any problems, please [submit a detailed bug report](https://github.com/refringe/spt-easy-ammunition/issues).

## To Build Locally:

This project is built with the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

To build the project locally:

1. Clone the repository.
2. Run `dotnet build -c Release` in the project root.
3. The distributable zip will be created at `bin/Release/dist/Refringe-EasyAmmunition.zip`.
