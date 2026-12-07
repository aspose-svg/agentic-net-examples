# Output Files Not Included

The example [`load-an-svg-embed-custom-fonts-via-font-face-and-render-to-pdf-using-pdfsa-55090.cs`](../load-an-svg-embed-custom-fonts-via-font-face-and-render-to-pdf-using-pdfsa-55090.cs) produced these files, but they are not in this repository:

| File | Why it is not included |
|------|------------------------|
| `customfont.ttf` | a font file; fonts copied from Windows may not be redistributed |
| `outlined.svg` | it contains a font (base64 data in `@font-face`), so publishing it would redistribute the font |

The code itself is complete. Run the example and it creates the missing files with the fonts on your computer (on Windows, from the Windows Fonts folder; on Linux or macOS, change the font path in the code to a font you have).

Task: Load an SVG, embed custom fonts via @font-face and render to PDF using PdfSaveOptions; first save the outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a local PDF file.
