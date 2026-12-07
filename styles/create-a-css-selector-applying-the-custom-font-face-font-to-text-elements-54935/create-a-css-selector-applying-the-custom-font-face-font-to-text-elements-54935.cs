// Task: Create a CSS selector applying the custom @font-face font to text elements, then save SVG.

using System;
using System.IO;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // ---------- 1. Prepare a real font file ----------
        // Try to copy a system font (e.g., Arial) into the working folder.
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFont = Path.Combine(fontsFolder, "arial.ttf");

        // If Arial is not present, pick the first .ttf file found.
        if (!File.Exists(sourceFont))
        {
            sourceFont = Directory.GetFiles(fontsFolder, "*.ttf").FirstOrDefault();
            if (sourceFont == null)
                throw new FileNotFoundException("No TrueType font file found in the system fonts folder.");
        }

        string destFont = "customfont.ttf";
        File.Copy(sourceFont, destFont, true);

        // Encode the font as a data: URI (base64).
        string fontBase64 = Convert.ToBase64String(File.ReadAllBytes(destFont));
        string fontDataUri = $"data:font/ttf;base64,{fontBase64}";

        // ---------- 2. Create a new SVG document ----------
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // ---------- 3. Add a <style> element with @font-face and a selector for <text> ----------
            // Create <style> element.
            Element styleElement = document.CreateElementNS("http://www.w3.org/2000/svg", "style");

            // CSS: define the custom font and apply it to all <text> elements.
            styleElement.InnerHTML =
$@"@font-face {{
    font-family: CustomFont;
    src: url('{fontDataUri}');
}}
text {{
    font-family: CustomFont;
    fill: navy;
    font-size: 24px;
}}";

            svgRoot.AppendChild(styleElement);

            // ---------- 4. Add a <text> element that will be styled by the CSS ----------
            SVGTextElement textElement = (SVGTextElement)document.CreateElementNS("http://www.w3.org/2000/svg", "text");
            textElement.SetAttribute("x", "10");
            textElement.SetAttribute("y", "50");
            textElement.TextContent = "Hello, custom font!";
            svgRoot.AppendChild(textElement);

            // ---------- 5. Save the SVG ----------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
