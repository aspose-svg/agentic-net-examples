// Task: Adjust flood-opacity attribute on feDropShadow for semi‑transparent shadow on rectangle, then save;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    // SVG namespace constant used for CreateElementNS calls
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element and set basic size attributes
            SVGSVGElement svgRoot = document.RootElement;
            svgRoot.SetAttribute("width", "200");
            svgRoot.SetAttribute("height", "200");

            // ---------- Create <defs> and a filter with feDropShadow ----------
            // <defs>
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

            // <feDropShadow dx="5" dy="5" stdDeviation="3" flood-color="black" flood-opacity="0.5" />
            SVGFEDropShadowElement dropShadow = (SVGFEDropShadowElement)document.CreateElementNS(SvgNamespace, "feDropShadow");
            dropShadow.SetAttribute("dx", "5");
            dropShadow.SetAttribute("dy", "5");
            dropShadow.SetAttribute("stdDeviation", "3");
            dropShadow.SetAttribute("flood-color", "black");
            // Adjust flood-opacity for a semi‑transparent shadow
            dropShadow.SetAttribute("flood-opacity", "0.5");
            filter.AppendChild(dropShadow);

            // ---------- Create a rectangle that uses the filter ----------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 40;
            rect.Y.BaseVal.Value = 40;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 120;
            rect.SetAttribute("fill", "#ffa500"); // orange fill
            // Reference the filter defined above
            rect.SetAttribute("filter", "url(#shadow)");
            svgRoot.AppendChild(rect);

            // Save the resulting SVG
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
