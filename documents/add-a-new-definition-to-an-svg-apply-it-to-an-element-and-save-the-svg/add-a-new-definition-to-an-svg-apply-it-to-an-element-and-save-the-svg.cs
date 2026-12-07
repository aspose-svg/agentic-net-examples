// Task: Add a new definition to an SVG, apply it to an element, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace constant used for element creation.
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Path for the output SVG file.
        string outputPath = "output.svg";

        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Access the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // -----------------------------------------------------------------
            // 1. Create a <defs> container and add it to the root.
            // -----------------------------------------------------------------
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // -----------------------------------------------------------------
            // 2. Create a new linear gradient definition.
            // -----------------------------------------------------------------
            Element gradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            gradient.SetAttribute("id", "myGradient");
            gradient.SetAttribute("x1", "0%");
            gradient.SetAttribute("y1", "0%");
            gradient.SetAttribute("x2", "100%");
            gradient.SetAttribute("y2", "0%");

            // First color stop.
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "#ff0000"); // red

            // Second color stop.
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "#0000ff"); // blue

            // Assemble the gradient.
            gradient.AppendChild(stop1);
            gradient.AppendChild(stop2);
            defs.AppendChild(gradient);

            // -----------------------------------------------------------------
            // 3. Create a rectangle that uses the new gradient as its fill.
            // -----------------------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "url(#myGradient)");

            // Add the rectangle to the SVG.
            svgRoot.AppendChild(rect);

            // -----------------------------------------------------------------
            // 4. Save the SVG document.
            // -----------------------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
