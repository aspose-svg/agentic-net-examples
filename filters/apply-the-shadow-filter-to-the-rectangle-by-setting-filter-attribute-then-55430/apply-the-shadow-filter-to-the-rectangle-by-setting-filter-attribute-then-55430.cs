// Task: Apply the 'shadow' filter to the rectangle by setting filter attribute, then save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace used for element creation
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> and a drop‑shadow filter inside it
            // ------------------------------------------------------------
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="shadow" x="-20" y="-20" width="150" height="150">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "shadow");
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // <feDropShadow dx="10" dy="10" stdDeviation="3" />
            SVGFEDropShadowElement dropShadow = (SVGFEDropShadowElement)document.CreateElementNS(SvgNamespace, "feDropShadow");
            dropShadow.SetAttribute("dx", "10");
            dropShadow.SetAttribute("dy", "10");
            dropShadow.SetAttribute("stdDeviation", "3");
            // Optional: change shadow colour
            filter.AppendChild(dropShadow);

            // ------------------------------------------------------------
            // 2. Create a rectangle that uses the filter
            // ------------------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 40;
            rect.Y.BaseVal.Value = 40;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "orange");
            // Apply the filter defined above
            rect.SetAttribute("filter", "url(#shadow)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // 3. Save the resulting SVG
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
