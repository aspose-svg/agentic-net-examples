# Output Files Not Included

The example [`load-an-svg-embed-a-font-configure-fallback-to-a-local-font-and-render-to-55067.cs`](../load-an-svg-embed-a-font-configure-fallback-to-a-local-font-and-render-to-55067.cs) produced these files, but they are not in this repository:

| File | Why it is not included |
|------|------------------------|
| `myfont.ttf` | a font file; fonts copied from Windows may not be redistributed |
| `outlined_files/myfont.ttf` | a font file; fonts copied from Windows may not be redistributed |

The code itself is complete. Run the example and it creates the missing files with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Load an SVG, embed a font, configure fallback to a local font and render to PDF; first save the outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a local PDF file.
