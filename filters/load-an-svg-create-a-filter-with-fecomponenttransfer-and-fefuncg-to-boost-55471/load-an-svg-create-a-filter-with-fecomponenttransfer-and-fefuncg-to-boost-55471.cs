// Task: Load an SVG, create a filter with <feComponentTransfer> and <feFuncG> to boost intensity, apply to
//       ellipse, and save; nest linear channel functions inside feComponentTransfer: feFuncG slope 1.2
//       intercept 0; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> if it does not exist and add the filter there
            // ------------------------------------------------------------
            // Try to find an existing <defs>; if none, create a new one.
            SVGDefsElement defs = (SVGDefsElement)svgRoot.GetElementById("defs");
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                svgRoot.AppendChild(defs);
            }

            // ------------------------------------------------------------
            // 2. Build the filter with <feComponentTransfer> and <feFuncG>
            // ------------------------------------------------------------
            // <filter id="boostGreen">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "boostGreen";
            defs.AppendChild(filter);

            // <feComponentTransfer>
            SVGFEComponentTransferElement componentTransfer = (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(componentTransfer);

            // <feFuncG type="linear" slope="1.2" intercept="0">
            SVGFEFuncGElement funcG = (SVGFEFuncGElement)document.CreateElementNS(SvgNamespace, "feFuncG");
            funcG.SetAttribute("type", "linear");
            funcG.SetAttribute("slope", "1.2");
            funcG.SetAttribute("intercept", "0");
            componentTransfer.AppendChild(funcG);

            // ------------------------------------------------------------
            // 3. Locate the ellipse to which the filter will be applied
            // ------------------------------------------------------------
            // Assuming the ellipse has id="ellipse1" as described in the input file.
            SVGEllipseElement ellipse = (SVGEllipseElement)svgRoot.GetElementById("ellipse1");
            if (ellipse == null)
                throw new InvalidOperationException("Ellipse with id 'ellipse1' not found.");

            // Apply the filter to the ellipse
            ellipse.SetAttribute("filter", "url(#boostGreen)");

            // ------------------------------------------------------------
            // 4. Save the modified SVG
            // ------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
