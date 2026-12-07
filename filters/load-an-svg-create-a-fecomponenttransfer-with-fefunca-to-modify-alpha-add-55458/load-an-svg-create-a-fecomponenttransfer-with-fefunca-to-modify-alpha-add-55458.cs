// Task: Load an SVG, create a <feComponentTransfer> with <feFuncA> to modify alpha, add to filter, and save;
//       nest linear channel functions inside feComponentTransfer: feFuncA slope 0.5 intercept 0; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> (or reuse existing one) and add a new filter
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="alphaMod">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "alphaMod";
            defs.AppendChild(filter);

            // <feComponentTransfer>
            SVGFEComponentTransferElement componentTransfer = (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(componentTransfer);

            // <feFuncA type="linear" slope="0.5" intercept="0">
            SVGFEFuncAElement funcA = (SVGFEFuncAElement)document.CreateElementNS(SvgNamespace, "feFuncA");
            funcA.SetAttribute("type", "linear");
            funcA.SetAttribute("slope", "0.5");
            funcA.SetAttribute("intercept", "0");
            componentTransfer.AppendChild(funcA);

            // ------------------------------------------------------------
            // 2. Create a visible shape that references the filter
            // ------------------------------------------------------------
            // <rect x="20" y="20" width="200" height="100" fill="steelblue" filter="url(#alphaMod)" />
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "steelblue");
            rect.SetAttribute("filter", "url(#alphaMod)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // 3. Save the modified SVG
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
