// Task: Load an SVG, insert a <feFuncG> into a <feComponentTransfer> filter to enhance green intensity, then
//       save; nest linear channel functions inside feComponentTransfer: feFuncG slope 1.2 intercept 0;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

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

            // Find an existing <defs> element; create one if it does not exist
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = document.CreateElementNS(SvgNamespace, "defs");
                svgRoot.AppendChild(defs);
            }

            // Create a new <filter> element with an id
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "enhanceGreen";
            defs.AppendChild(filter);

            // Create <feComponentTransfer> and add it to the filter
            SVGFEComponentTransferElement componentTransfer =
                (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(componentTransfer);

            // Create <feFuncG> with linear function (slope 1.2, intercept 0)
            SVGFEFuncGElement feFuncG = (SVGFEFuncGElement)document.CreateElementNS(SvgNamespace, "feFuncG");
            feFuncG.SetAttribute("type", "linear");
            feFuncG.SetAttribute("slope", "1.2");
            feFuncG.SetAttribute("intercept", "0");
            componentTransfer.AppendChild(feFuncG);

            // Add a visible shape (a rectangle) that references the filter
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "150");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "steelblue");
            rect.SetAttribute("filter", "url(#enhanceGreen)");
            svgRoot.AppendChild(rect);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
