// Task: Load an SVG, add a filter with <feComponentTransfer> <feFuncB> to invert channel, apply to a
//       rectangle, and save; nest linear channel functions inside feComponentTransfer: feFuncB slope -1
//       intercept 1; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -------------------------------------------------
            // 1. Create <defs> and add it to the root element
            // -------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // -------------------------------------------------
            // 2. Create a <filter> element with an id
            // -------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "invertBlue";
            defs.AppendChild(filter);

            // -------------------------------------------------
            // 3. Create <feComponentTransfer> and add it to the filter
            // -------------------------------------------------
            SVGFEComponentTransferElement componentTransfer =
                (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(componentTransfer);

            // -------------------------------------------------
            // 4. Create <feFuncB> with linear inversion (slope=-1, intercept=1)
            // -------------------------------------------------
            SVGFEFuncBElement funcB = (SVGFEFuncBElement)document.CreateElementNS(SvgNamespace, "feFuncB");
            funcB.SetAttribute("type", "linear");
            funcB.SetAttribute("slope", "-1");
            funcB.SetAttribute("intercept", "1");
            componentTransfer.AppendChild(funcB);

            // -------------------------------------------------
            // 5. Create a visible <rect> that uses the filter
            // -------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "#88CCFF");               // any fill colour
            rect.SetAttribute("stroke", "#000000");
            rect.SetAttribute("stroke-width", "2");
            rect.SetAttribute("filter", "url(#invertBlue)");
            svgRoot.AppendChild(rect);

            // -------------------------------------------------
            // 6. Save the modified SVG
            // -------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
