// Task: Add @font-face rule with data URI source and apply embedded font to captions via CSS, then save SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // --------- Prepare an embedded font -------------------------------------------------
        // Choose a font that exists on the system (Arial). Copy it to the working folder.
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFontPath = Path.Combine(fontsFolder, "arial.ttf");
        string localFontPath = "arial.ttf";

        if (!File.Exists(sourceFontPath))
            throw new FileNotFoundException("System font not found: " + sourceFontPath);

        // Overwrite any existing copy in the sandbox
        File.Copy(sourceFontPath, localFontPath, true);

        // Read the font bytes and create a data: URI (base64‑encoded)
        byte[] fontBytes = File.ReadAllBytes(localFontPath);
        string base64Font = Convert.ToBase64String(fontBytes);
        string dataUri = $"data:font/ttf;base64,{base64Font}";

        // Font family name to be used in CSS
        const string fontFamily = "EmbeddedArial";

        // --------- Create a new SVG document -------------------------------------------------
        using (SVGDocument document = new SVGDocument())
        {
            // The root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // --------- Add a <style> element with @font-face and a rule for <text> -------------
            // Use the SVG Builder to create the style block.
            new SVGSVGElementBuilder()
                .AddStyle(s => s
                    // Embed the font
                    .AddRule("@font-face", $"font-family: '{fontFamily}'; src: url('{dataUri}');")
                    // Apply the embedded font to all <text> elements, plus fill and size
                    .AddRule("text", $"font-family: '{fontFamily}'; fill: navy; font-size: 24px;"))
                // Apply the style to the existing root element
                .Build(svgRoot);

            // --------- Add a caption that will be styled by the CSS -------------------------
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(svgNs, "text");
            text.SetAttribute("x", "20");
            text.SetAttribute("y", "60");
            text.TextContent = "Sample Caption Using Embedded Font";
            // No inline style – the CSS rules above will style this element
            svgRoot.AppendChild(text);

            // --------- Save the SVG ---------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
