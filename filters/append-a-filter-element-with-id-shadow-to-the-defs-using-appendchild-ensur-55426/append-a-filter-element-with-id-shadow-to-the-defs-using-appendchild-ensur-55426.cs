// Task: Append a <filter> element with id 'shadow' to the <defs> using AppendChild; ensure a complete filter
//       in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Namespace for SVG elements.
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) which already contains a root <svg> element.
        using (var document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element.
            var svgRoot = document.RootElement;

            // Create a <defs> element and add it to the root.
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a <filter> element with id="shadow".
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "shadow");
            // Optional: define filter region.
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");

            // Append the filter to the <defs> using AppendChild (as required).
            defs.AppendChild(filter);

            // Create a <feDropShadow> primitive and configure it.
            var feDropShadow = (SVGFEDropShadowElement)document.CreateElementNS(SvgNamespace, "feDropShadow");
            feDropShadow.In1.BaseVal = "SourceAlpha";
            feDropShadow.Dx.BaseVal = 2;   // horizontal offset
            feDropShadow.Dy.BaseVal = 2;   // vertical offset
            feDropShadow.SetStdDeviation(2f, 2f); // blur radius
            feDropShadow.SetAttribute("flood-color", "#000000");
            feDropShadow.SetAttribute("flood-opacity", "0.5");

            // Append the primitive to the filter.
            filter.AppendChild(feDropShadow);

            // Create a visible rectangle that uses the filter.
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "50");
            rect.SetAttribute("y", "50");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "#ffa500"); // orange fill
            rect.SetAttribute("filter", "url(#shadow)");

            // Append the rectangle to the root so it becomes visible.
            svgRoot.AppendChild(rect);

            // Save the modified SVG.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
