# <img src="docs/icon.png" alt="" width="48" align="top"> K's Kirukal

**Draw on one monitor. Keep working on the others.**

[![Watch the 72-second video: how to use K's Kirukal](docs/video.jpg)](https://www.youtube.com/watch?v=eLVPmr0T8SY)

▶ **[Watch how it works](https://www.youtube.com/watch?v=eLVPmr0T8SY)** (72 seconds)

I record stock analysis on one monitor and run OBS on another. The free drawing tools I tried covered every monitor at once, so even a quick click in OBS meant leaving drawing mode and coming back. So I made my own.

K's Kirukal draws on **one monitor at a time**, and you choose which. Your other monitors keep working normally while you draw. To draw on a different one, click the monitor button on the toolbar.

Use it to draw, highlight and write on top of anything on your Windows screen: explaining charts, teaching, presenting or recording videos. It works just as well with a single monitor. Your screen stays live underneath, so you can switch back to the mouse, scroll your chart, and carry on drawing.

![Drawing on a chart](docs/chart.png)

**[Download the latest version](https://github.com/kaeswar/ks-kirukal/releases/latest)**

## Requirements

- 64-bit Windows 10 or 11
- [.NET 11 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/11.0), free from Microsoft

## Install

1. Install the **.NET 11 Desktop Runtime**. On the Microsoft page, find **.NET Desktop Runtime** and choose the Windows **x64** installer. Skip this if you already have it.
2. Download `KsKirukal.exe` from the [latest release](https://github.com/kaeswar/ks-kirukal/releases/latest).
3. Move it to any folder you like and double-click it. There is no setup.

Windows may show an "unknown publisher" warning the first time, because the app is not code-signed. Click **More info**, then **Run anyway**.

To open it quickly later, right-click the file and pin it to the taskbar. To uninstall, exit the app and delete the file.

## How to use

The app starts in mouse mode, so your screen works normally. Pick a tool to start drawing, and press `Esc` to go back to the mouse.

![Toolbar](docs/toolbar.png)

| No. | Button | What it does |
|---|---|---|
| 1 | Mouse | Use your screen normally; drawings stay visible |
| 2 | Pen | Draw freehand |
| 3 | Highlighter | Mark an area with see-through color |
| 4 | Line | Drag to draw a straight line |
| 5 | Arrow | Drag towards the point you want to show |
| 6 | Rectangle | Drag from corner to corner |
| 7 | Text | Click and type; choose the font and size in the second row |
| 8 | Eraser | Removes a whole stroke, shape or text |
| 9 | Colors | Red, green, blue, yellow, white, black |
| 10 | Thickness | Thin, medium, thick |
| 11, 12 | Undo, Redo | Step back or forward |
| 13 | Clear | Removes all drawings |
| 14 | Board | Switches between white board, black board and off |
| 15 | Monitor | Moves to your next monitor |
| 16 | Hide | Hides the toolbar and drawings |
| 17 | Support | Shows the UPI details |
| 18 | Exit | Closes the app |

Drag the dots at the left end to move the toolbar.

### Shortcuts

| Keys | Action |
|---|---|
| `Ctrl+Alt+D` | Switch between drawing and mouse |
| `Ctrl+Alt+C` | Clear all |
| `Ctrl+Alt+H` | Hide or show everything |
| `Esc` | Finish typing, or go back to the mouse |
| `Ctrl+Z` / `Ctrl+Y` | Undo / redo while drawing |

### Whiteboard

![Whiteboard with text](docs/whiteboard.png)

The board turns off when you go back to the mouse, so you never click on something hidden behind it.

### Recording with OBS

Add a **Display Capture** source for the monitor you are drawing on. Window Capture will not show the drawings.

### Good to know

- Drawings stay fixed to the screen. They do not move when you scroll the page or chart underneath.
- Drawings are not saved when you exit.

## Support

K's Kirukal is free to use, and every feature works without paying. If you find it useful, you can support it with any amount through UPI: **kaeswar@okicici**

<img src="docs/donate.png" alt="UPI QR code for kaeswar@okicici" width="300">

## Build from source

Install the .NET 11 SDK, then run:

```
dotnet publish -c Release -o publish
```

The app is written in C# with WPF. It uses [QRCoder](https://github.com/Shane32/QRCoder) for the QR code; see [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

## License

Copyright (C) 2026 Venkateswaran Ponnusamy

K's Kirukal is licensed under the [GNU General Public License v3.0](LICENSE). You may use, change and share it. If you distribute a changed version, you must share its source code under the same license. It comes with no warranty.
