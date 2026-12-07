// Task: Load an SVG, embed a font, configure fallback to a local font and render to PDF; first save the
//       outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a local
//       PDF file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Ensure a real font file is available for the @font-face rule.
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFont = Path.Combine(fontsFolder, "arial.ttf");
        string targetFont = "myfont.ttf";

        if (File.Exists(sourceFont) && !File.Exists(targetFont))
        {
            File.Copy(sourceFont, targetFont, true);
        }

        // Load the original SVG file.
        using (var document = new SVGDocument("input.svg"))
        {
            // Create a <style> element that defines a custom font and a fallback list.
            var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            style.TextContent =
                "@font-face { font-family: 'MyFont'; src: url('myfont.ttf'); } " +
                "text { font-family: 'MyFont', Arial, sans-serif; }";

            // Append the style element to the root of the SVG.
            document.RootElement.AppendChild(style);

            // Save the SVG with text converted to paths (vectorized text).
            var svgOptions = new SVGSaveOptions { VectorizeText = true };
            const string outlinedPath = "outlined.svg";
            document.Save(outlinedPath, svgOptions);
            Console.WriteLine($"Saved {outlinedPath}");
        }

        // Load the outlined SVG (text already converted to paths).
        using (var outlinedDocument = new SVGDocument("outlined.svg"))
        {
            // Convert the outlined SVG to PDF.
            var pdfOptions = new PdfSaveOptions();
            Converter.ConvertSVG(outlinedDocument, pdfOptions, "output.pdf");
            Console.WriteLine("Saved output.pdf");
        }
    }
}
