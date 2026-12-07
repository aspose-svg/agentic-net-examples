// Task: Load map.svg, create linear gradient #lgNew with first stop color #111111 offset 0 via SetAttribute,
//       save map_step1.svg; create stop children at offsets 0 and 1, give them different colors, and
//       reference the gradient from a visible shape's fill before saving.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Ensure a source SVG exists; create a minimal one if it does not.
        const string sourcePath = "map.svg";
        if (!File.Exists(sourcePath))
        {
            string minimalSvg = $"<svg xmlns=\"{SvgNamespace}\" width=\"400\" height=\"300\"></svg>";
            File.WriteAllText(sourcePath, minimalSvg);
        }

        // Load the existing SVG file.
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Ensure a <defs> element exists.
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // Create a new linear gradient with id "lgNew".
            SVGLinearGradientElement gradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            gradient.SetAttribute("id", "lgNew");
            gradient.SetAttribute("x1", "0%");
            gradient.SetAttribute("y1", "0%");
            gradient.SetAttribute("x2", "100%");
            gradient.SetAttribute("y2", "0%");

            // First stop: offset 0, color #111111 (using SetAttribute as required).
            SVGStopElement firstStop = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            firstStop.SetAttribute("offset", "0%");
            firstStop.SetAttribute("stop-color", "#111111");
            gradient.AppendChild(firstStop);

            // Append the gradient to <defs>.
            defs.AppendChild(gradient);

            // Save the intermediate SVG (gradient created with first stop).
            document.Save("map_step1.svg");
            Console.WriteLine("Saved map_step1.svg");

            // Add a second stop at offset 1 with a different color.
            SVGStopElement secondStop = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            secondStop.SetAttribute("offset", "100%");
            secondStop.SetAttribute("stop-color", "#ff0000");
            gradient.AppendChild(secondStop);

            // Create a visible shape (a rectangle) that uses the new gradient as fill.
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "url(#lgNew)");
            rect.SetAttribute("stroke", "#000000");
            rect.SetAttribute("stroke-width", "2");

            // Append the rectangle to the root <svg> element.
            document.RootElement.AppendChild(rect);

            // Save the final SVG with the gradient referenced by the shape.
            document.Save("map_final.svg");
            Console.WriteLine("Saved map_final.svg");
        }
    }
}
