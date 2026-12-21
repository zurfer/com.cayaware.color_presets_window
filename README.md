# Unity 6 Color Presets Table

A lightweight Unity 6 Editor Window built with **UI Toolkit** (`MultiColumnListView`) for browsing, searching, sorting, and copying all 157 static `UnityEngine.Color` presets.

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

## Requirements

- **Unity 6** (`6000.0+`)
