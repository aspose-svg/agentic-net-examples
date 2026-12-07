# Output Files Not Included

The example [`load-an-svg-add-a-style-element-whose-textcontent-contains-an-font-face-ru-54934.cs`](../load-an-svg-add-a-style-element-whose-textcontent-contains-an-font-face-ru-54934.cs) produced these files, but they are not in this repository:

| File | Why it is not included |
|------|------------------------|
| `arial.ttf` | a font file; fonts copied from Windows may not be redistributed |
| `output.svg` | it contains a font (base64 data in `@font-face`), so publishing it would redistribute the font |

The code itself is complete. Run the example and it creates the missing files with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Load an SVG, add a style element whose TextContent contains an @font-face rule referencing a local TrueType font, apply that font to visible text, and save SVG.
