# Color Presets Table

A lightweight Editor Window built with **UI Toolkit** (`MultiColumnListView`) for browsing, searching, sorting, and copying all 157 static `UnityEngine.Color` presets.

## Features

- **All 157 Static Color Presets**: Displays every `Color` preset with alpha-checkerboard swatches and interactive `ColorField` pickers.
- **Sortable Multi-Column Table**: Sort by Name, Hex (`#RRGGBBAA`), Float `RGBA(...)`, `Color32` (`0–255`), Hue, Saturation, or Brightness.
- **Instant Search**: Filter live by color name, hex value, or RGBA components.
- **One-Click Copy**: Copy `Color.<name>` (with automatic `new Color(...)` fallback for internal presets like `yellowNice`), `#RRGGBBAA` hex codes, or `new Color(...)` constructors directly to the clipboard.
- **Zero Dependencies**: Single self-contained `#if UNITY_EDITOR` script using native Unity 6 UI Toolkit APIs.

## Preview

![window.png](./Images/window.png)

## Installation

- **`Package Manager > Install package from git URL.. >`** [`https://github.com/zurfer/com.cayaware.color_presets_window.git`](https://github.com/zurfer/com.cayaware.color_presets_window.git)

## Usage

Open the window from the Unity Editor top menu:

- **`Tools > Cayaware > Color Presets Table`**

### Controls
- **Search bar**: Filter rows by name, hex, or float values.
- **Column headers**: Click any column header to sort ascending/descending; use **Reset Sort** to restore alphabetical order.
- **Row selection**: Click any row to inspect full C# code snippets in the bottom detail bar.
- **`C#` / `Hex` buttons & Right-click menu**: Copy formatted color values to your clipboard.

## Trademarks & Non-Affiliation

This project is an independent tool and is **not affiliated with, endorsed by, or sponsored by Unity Technologies or its subsidiaries**.

“Unity,” the Unity logo, and all related names, logos, product and service names, designs, and slogans are trademarks or registered trademarks of Unity Technologies or its subsidiaries in the United States and/or other jurisdictions.

The word “Unity” is used in this project only descriptively, to identify compatibility with the Unity engine. It is not used as the name of this project and does not imply endorsement or affiliation. This project does not use the Unity logo.

All other product names and trademarks are the property of their respective owners.

## Requirements

- **Unity 6** (`6000.0+`)

## License
- **MIT**