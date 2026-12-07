// Task: Load a TrueType font from relative path, link it in @font-face rule, then save SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Copy a TrueType font from the system fonts folder to the
        //    working directory (named customfont.ttf).
        // ------------------------------------------------------------
        string fontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFontPath = Path.Combine(fontsDir, "arial.ttf");

        if (!File.Exists(sourceFontPath))
        {
            // Fallback: pick any .ttf file if Arial is not present.
            string[] candidates = Directory.GetFiles(fontsDir, "*.ttf");
            if (candidates.Length == 0)
                throw new FileNotFoundException("No TrueType font found in the system fonts folder.");

            sourceFontPath = candidates[0];
        }

        const string destFontFile = "customfont.ttf";
        File.Copy(sourceFontPath, destFontFile, true);

        // ------------------------------------------------------------
        // 2. Encode the font file as a Base64 data URI.
        // ------------------------------------------------------------
        byte[] fontBytes = File.ReadAllBytes(destFontFile);
        string base64Font = Convert.ToBase64String(fontBytes);
        string dataUri = $"data:font/truetype;charset=utf-8;base64,{base64Font}";

        // ------------------------------------------------------------
        // 3. Build an SVG document that declares the font via @font-face
        //    and uses it for a <text> element.
        // ------------------------------------------------------------
        using (SVGDocument document = new SVGDocument())
        {
            // Create the root <svg> element with width/height and embed styles.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(200)

                // Add a <style> element containing @font-face and a rule for <text>.
                .AddStyle(s => s
                    .AddRule("@font-face",
                        $"font-family: 'CustomFont'; src: url({dataUri}) format('truetype');")
                    .AddRule("text",
                        "font-family: 'CustomFont'; fill: navy; font-size: 24px;")
                )

                // Add a <text> element that will be styled by the CSS rule above.
                .AddText(t => t
                    .X(20).Y(60)
                    .AddContent("Hello, Aspose SVG!")
                )
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
