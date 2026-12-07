// Task: Load an SVG, create a <feComponentTransfer> with <feFuncA> to increase opacity, apply to a
//       semi‑transparent circle, and save; nest linear channel functions inside feComponentTransfer: feFuncA
//       slope 1.5 intercept 0; ensure a complete filter in defs is referenced by a visible shape or a
//       locally sourced image, then save the SVG.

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
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // Create <defs> and <filter> elements
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "increaseOpacity";
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // Create <feComponentTransfer> with a linear <feFuncA>
            // ------------------------------------------------------------
            SVGFEComponentTransferElement componentTransfer =
                (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(componentTransfer);

            SVGFEFuncAElement funcA = (SVGFEFuncAElement)document.CreateElementNS(SvgNamespace, "feFuncA");
            funcA.SetAttribute("type", "linear");
            funcA.SetAttribute("slope", "1.5");
            funcA.SetAttribute("intercept", "0");
            componentTransfer.AppendChild(funcA);

            // ------------------------------------------------------------
            // Add a semi‑transparent circle that uses the filter
            // ------------------------------------------------------------
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 200;   // X position
            circle.Cy.BaseVal.Value = 150;   // Y position
            circle.R.BaseVal.Value = 50;     // Radius
            circle.SetAttribute("fill", "red");
            circle.SetAttribute("fill-opacity", "0.5"); // semi‑transparent fill
            circle.SetAttribute("filter", "url(#increaseOpacity)");
            svgRoot.AppendChild(circle);

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
