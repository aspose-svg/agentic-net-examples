# Output Files Not Included

The example [`load-an-svg-embed-multiple-custom-fonts-via-font-face-set-svgsaveoptions-v-55068.cs`](../load-an-svg-embed-multiple-custom-fonts-via-font-face-set-svgsaveoptions-v-55068.cs) produced this file, but it is not in this repository:

| File | Why it is not included |
|------|------------------------|
| `multi_font_vectorized.svg` | it contains a font (base64 data in `@font-face`), so publishing it would redistribute the font |

The code itself is complete. Run the example and it creates the missing file with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Load an SVG, embed multiple custom fonts via @font-face, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the multi-font SVG.
