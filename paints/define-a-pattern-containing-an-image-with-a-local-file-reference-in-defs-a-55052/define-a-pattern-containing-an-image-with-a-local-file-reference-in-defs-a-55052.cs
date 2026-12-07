// Task: Define a pattern containing an image with a local file reference in defs, apply it to a rectangle
//       fill, and save SVG with its local resources.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument doc = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svg = doc.RootElement;
            svg.SetAttribute("width", "400");
            svg.SetAttribute("height", "300");

            // ------------------------------------------------------------
            // 1. Create <defs> container
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)doc.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Define a <pattern> that contains an <image>
            // ------------------------------------------------------------
            SVGPatternElement pattern = (SVGPatternElement)doc.CreateElementNS(SvgNamespace, "pattern");
            pattern.Id = "imgPattern";
            pattern.SetAttribute("width", "100");
            pattern.SetAttribute("height", "100");
            pattern.SetAttribute("patternUnits", "userSpaceOnUse");
            defs.AppendChild(pattern);

            // <image> element referencing a local PNG file
            Element image = doc.CreateElementNS(SvgNamespace, "image");
            image.SetAttribute("href", "image.png"); // local file reference
            image.SetAttribute("width", "100");
            image.SetAttribute("height", "100");
            pattern.AppendChild(image);

            // ------------------------------------------------------------
            // 3. Create a rectangle that uses the pattern as its fill
            // ------------------------------------------------------------
            SVGRectElement rect = (SVGRectElement)doc.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 300;
            rect.Height.BaseVal.Value = 200;
            rect.SetAttribute("fill", "url(#imgPattern)");
            svg.AppendChild(rect);

            // ------------------------------------------------------------
            // 4. Save the SVG document
            // ------------------------------------------------------------
            string outputDir = Directory.GetCurrentDirectory();
            string outputPath = Path.Combine(outputDir, "output.svg");
            doc.Save(outputPath);

            Console.WriteLine("Saved output.svg with local resources.");
        }
    }
}
