// Task: Load an SVG, apply linearGradient fill with stop colors #FF0000 and #0000FF to new rectangle, then
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG (already present in the sandbox)
        const string inputPath = "input.svg";
        // Path for the resulting SVG
        const string outputPath = "output.svg";

        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // -----------------------------------------------------------------
            // 1. Create a new linear gradient definition inside <defs>
            // -----------------------------------------------------------------
            // Find (or create) the <defs> element
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // Create the <linearGradient> element
            Element gradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            const string gradientId = "myGradient";
            gradient.SetAttribute("id", gradientId);
            gradient.SetAttribute("x1", "0%");
            gradient.SetAttribute("y1", "0%");
            gradient.SetAttribute("x2", "100%");
            gradient.SetAttribute("y2", "0%");

            // First stop – red
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "#FF0000");
            gradient.AppendChild(stop1);

            // Second stop – blue
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "#0000FF");
            gradient.AppendChild(stop2);

            // Add the gradient to <defs>
            defs.AppendChild(gradient);

            // -----------------------------------------------------------------
            // 2. Create a new rectangle that uses the gradient as its fill
            // -----------------------------------------------------------------
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");      // position
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200"); // size
            rect.SetAttribute("height", "100");
            // Reference the gradient by URL
            rect.SetAttribute("fill", $"url(#{gradientId})");

            // Append the rectangle to the root <svg> element
            document.RootElement.AppendChild(rect);

            // -----------------------------------------------------------------
            // 3. Save the modified SVG
            // -----------------------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
