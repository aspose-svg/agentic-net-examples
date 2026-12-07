# Output Files Not Included

The example [`use-a-custom-resourcehandler-to-embed-font-files-when-saving-the-svg-to-a-54722.cs`](../use-a-custom-resourcehandler-to-embed-font-files-when-saving-the-svg-to-a-54722.cs) produced these files, but they are not in this repository:

| File | Why it is not included |
|------|------------------------|
| `f.ttf` | a font file; fonts copied from Windows may not be redistributed |
| `output.svg` | it contains a font (base64 data in `@font-face`), so publishing it would redistribute the font |

The code itself is complete. Run the example and it creates the missing files with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Use a custom ResourceHandler to embed font files when saving the SVG to a memory stream; write the resulting stream bytes to a local SVG file.
