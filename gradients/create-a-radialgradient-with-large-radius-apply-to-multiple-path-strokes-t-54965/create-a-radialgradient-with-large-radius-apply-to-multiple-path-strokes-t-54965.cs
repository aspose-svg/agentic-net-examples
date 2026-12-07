// Task: Create a radialGradient with large radius, apply to multiple path strokes, then save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svg = document.RootElement;

            // <defs> container for definitions
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // Create a radial gradient with a large radius and userSpaceOnUse units
            SVGRadialGradientElement radial = (SVGRadialGradientElement)document.CreateElementNS(SvgNamespace, "radialGradient");
            radial.Id = "LargeRadial";
            radial.SetAttribute("gradientUnits", "userSpaceOnUse");
            radial.Cx.BaseVal.ValueAsString = "150";
            radial.Cy.BaseVal.ValueAsString = "150";
            radial.R.BaseVal.ValueAsString = "200";
            // Optional focal point (same as center)
            radial.Fx.BaseVal.ValueAsString = "150";
            radial.Fy.BaseVal.ValueAsString = "150";
            defs.AppendChild(radial);

            // Add gradient stops
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            radial.AppendChild(stop1);

            SVGStopElement stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "50%");
            stop2.SetAttribute("stop-color", "green");
            radial.AppendChild(stop2);

            SVGStopElement stop3 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop3.SetAttribute("offset", "100%");
            stop3.SetAttribute("stop-color", "blue");
            radial.AppendChild(stop3);

            // First path using the gradient for its stroke
            SVGPathElement path1 = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            path1.SetAttribute("d", "M 50 150 L 250 150");
            path1.SetAttribute("stroke", "url(#LargeRadial)");
            path1.SetAttribute("stroke-width", "8");
            path1.SetAttribute("fill", "none");
            svg.AppendChild(path1);

            // Second path using the same gradient for its stroke
            SVGPathElement path2 = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            path2.SetAttribute("d", "M 50 200 C 150 100 250 300 350 200");
            path2.SetAttribute("stroke", "url(#LargeRadial)");
            path2.SetAttribute("stroke-width", "8");
            path2.SetAttribute("fill", "none");
            svg.AppendChild(path2);

            // Save the SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
