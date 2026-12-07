# Output Files Not Included

The example [`add-font-face-rule-with-data-uri-source-and-apply-embedded-font-to-caption-54968.cs`](../add-font-face-rule-with-data-uri-source-and-apply-embedded-font-to-caption-54968.cs) produced these files, but they are not in this repository:

| File | Why it is not included |
|------|------------------------|
| `arial.ttf` | a font file; fonts copied from Windows may not be redistributed |
| `output.svg` | it contains a font (base64 data in `@font-face`), so publishing it would redistribute the font |

The code itself is complete. Run the example and it creates the missing files with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Add @font-face rule with data URI source and apply embedded font to captions via CSS, then save SVG.
