// Task: Load an SVG, embed custom fonts via @font-face and render to PDF using PdfSaveOptions; first save
//       the outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a
//       local PDF file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the source SVG file (must exist in the working directory)
        using var document = new SVGDocument("input.svg");

        // ------------------------------------------------------------
        // Embed a custom font via @font-face inside a <style> element
        // ------------------------------------------------------------
        const string fontFileName = "customfont.ttf";

        // Locate a TrueType font on the system (Arial if present)
        string systemFontPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
            "arial.ttf");

        // Fallback: pick any .ttf file if Arial is not found
        if (!File.Exists(systemFontPath))
        {
            string[] ttfFiles = Directory.GetFiles(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "*.ttf");
            if (ttfFiles.Length == 0)
                throw new FileNotFoundException("No TrueType font found in the system fonts folder.");

            systemFontPath = ttfFiles[0];
        }

        // Copy the font file to the working folder (required for the data: URI)
        File.Copy(systemFontPath, fontFileName, true);

        // Encode the font file as base64 for embedding
        byte[] fontBytes = File.ReadAllBytes(fontFileName);
        string base64Font = Convert.ToBase64String(fontBytes);

        // Build the CSS: @font-face rule and a rule that applies the font to <text>
        string css = $"@font-face {{ font-family: 'CustomFont'; src: url('data:font/ttf;base64,{base64Font}'); }}\n" +
                     $"text {{ font-family: 'CustomFont'; fill: navy; font-size: 24px; }}";

        // Create a <style> element and insert the CSS text
        var styleElem = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
        styleElem.TextContent = css;
        document.RootElement.AppendChild(styleElem);

        // Add a sample <text> element that will use the embedded font
        var textElem = document.CreateElementNS("http://www.w3.org/2000/svg", "text");
        textElem.SetAttribute("x", "10");
        textElem.SetAttribute("y", "50");
        textElem.TextContent = "Custom Font Text";
        document.RootElement.AppendChild(textElem);

        // ------------------------------------------------------------
        // Save an outlined version of the SVG (text converted to paths)
        // ------------------------------------------------------------
        var svgOptions = new SVGSaveOptions
        {
            VectorizeText = true
        };
        const string outlinedPath = "outlined.svg";
        document.Save(outlinedPath, svgOptions);
        Console.WriteLine($"Saved {outlinedPath}");

        // ------------------------------------------------------------
        // Render the outlined SVG to PDF
        // ------------------------------------------------------------
        using var outlinedDoc = new SVGDocument(outlinedPath);
        var pdfOptions = new PdfSaveOptions();
        Converter.ConvertSVG(outlinedDoc, pdfOptions, "output.pdf");
        Console.WriteLine("Saved output.pdf");
    }
}
