// Task: Define a linearGradient with multiple stops, reference it in shape fills, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // SVG namespace constant.
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Get the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // -----------------------------------------------------------------
            // 1. Create <defs> container for reusable definitions.
            // -----------------------------------------------------------------
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            root.AppendChild(defs);

            // -----------------------------------------------------------------
            // 2. Define a linear gradient with multiple color stops.
            // -----------------------------------------------------------------
            Element linearGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "myGradient");
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            // First stop (red at 0%)
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            linearGradient.AppendChild(stop1);

            // Second stop (green at 50%)
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "50%");
            stop2.SetAttribute("stop-color", "green");
            linearGradient.AppendChild(stop2);

            // Third stop (blue at 100%)
            Element stop3 = document.CreateElementNS(SvgNamespace, "stop");
            stop3.SetAttribute("offset", "100%");
            stop3.SetAttribute("stop-color", "blue");
            linearGradient.AppendChild(stop3);

            // Add the gradient to <defs>.
            defs.AppendChild(linearGradient);

            // -----------------------------------------------------------------
            // 3. Create a rectangle that uses the gradient as its fill.
            // -----------------------------------------------------------------
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "url(#myGradient)");
            root.AppendChild(rect);

            // -----------------------------------------------------------------
            // 4. Save the SVG document.
            // -----------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
