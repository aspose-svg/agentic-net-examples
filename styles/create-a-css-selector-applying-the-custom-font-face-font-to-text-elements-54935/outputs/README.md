# Output Files Not Included

The example [`create-a-css-selector-applying-the-custom-font-face-font-to-text-elements-54935.cs`](../create-a-css-selector-applying-the-custom-font-face-font-to-text-elements-54935.cs) produced these files, but they are not in this repository:

| File | Why it is not included |
|------|------------------------|
| `customfont.ttf` | a font file; fonts copied from Windows may not be redistributed |
| `output.svg` | it contains a font (base64 data in `@font-face`), so publishing it would redistribute the font |

The code itself is complete. Run the example and it creates the missing files with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Create a CSS selector applying the custom @font-face font to text elements, then save SVG.
