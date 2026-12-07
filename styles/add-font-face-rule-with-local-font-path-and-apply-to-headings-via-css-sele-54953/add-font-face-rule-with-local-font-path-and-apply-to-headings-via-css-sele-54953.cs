// Task: Add @font-face rule with local font path and apply to headings via CSS selector, then save SVG.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // ----- Prepare a real font file -------------------------------------------------
        // Copy a system font (arial.ttf) to the working folder and read its bytes.
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFontPath = Path.Combine(fontsFolder, "arial.ttf");
        string localFontPath = "arial.ttf";

        // Copy the font file (overwrite if it already exists).
        File.Copy(sourceFontPath, localFontPath, true);

        // Convert the font file to a base64 data URI.
        byte[] fontBytes = File.ReadAllBytes(localFontPath);
        string base64Font = Convert.ToBase64String(fontBytes);
        string dataUri = $"data:font/ttf;base64,{base64Font}";

        // ----- Create a new SVG document -----------------------------------------------
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> element with width/height and a <style> block that
            // defines the @font-face rule and a rule for headings (text.heading).
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400)
                .Height(200)
                .AddStyle(s => s
                    // @font-face rule using the embedded font data.
                    .AddRule("@font-face",
                        $"font-family: 'MyFont'; src: url('{dataUri}');")
                    // Heading rule – applies the custom font and styling.
                    .AddRule("text.heading",
                        "font-family: 'MyFont'; fill: navy; font-size: 24px;"))
                .Build(document.RootElement);

            // ----- Add a heading text element -----------------------------------------
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            SVGTextElement heading = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            heading.SetAttribute("x", "20");
            heading.SetAttribute("y", "60");
            // Set the class attribute to match the CSS selector.
            heading.SetAttribute("class", "heading");
            heading.TextContent = "Sample Heading";

            // Append the heading to the SVG root.
            svg.AppendChild(heading);

            // ----- Add a visible path element -----------------------------------------
            SVGPathElement path = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            path.SetAttribute("d", "M 10 200 Q 25 110 180 200 T 300 250");
            path.SetAttribute("stroke", "red");
            path.SetAttribute("fill", "none");
            path.SetAttribute("stroke-width", "2");

            // Append the path to the SVG root.
            svg.AppendChild(path);

            // ----- Save the SVG --------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
