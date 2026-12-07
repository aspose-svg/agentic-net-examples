// Task: Load an SVG, create a filter with feComponentTransfer containing feFuncG configured as linear with
//       slope 0.5, apply it to a visible shape filled with a gradient, and save; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG that already contains gradients
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            SVGSVGElement svgRoot = document.RootElement;

            // Find (or create) a <defs> element to hold definitions
            Element defs;
            var defsList = document.QuerySelectorAll("defs");
            if (defsList.Length > 0)
            {
                defs = (Element)defsList[0];
            }
            else
            {
                defs = (Element)document.CreateElementNS(SvgNamespace, "defs");
                svgRoot.AppendChild(defs);
            }

            // -----------------------------------------------------------------
            // Create a filter that modifies the green channel (linear, slope 0.5)
            // -----------------------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "greenFilter";
            defs.AppendChild(filter);

            // <feComponentTransfer>
            var feComponentTransfer = (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(feComponentTransfer);

            // <feFuncG type="linear" slope="0.5"/>
            var feFuncG = (SVGFEFuncGElement)document.CreateElementNS(SvgNamespace, "feFuncG");
            feFuncG.SetAttribute("type", "linear");
            feFuncG.SetAttribute("slope", "0.5");
            feComponentTransfer.AppendChild(feFuncG);

            // ---------------------------------------------------------------
            // Create a visible shape (rectangle) that uses an existing gradient
            // ---------------------------------------------------------------
            var rect = (Element)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            // Fill with the gradient defined in the original SVG (linearGradient1)
            rect.SetAttribute("fill", "url(#linearGradient1)");
            // Apply the filter we just created
            rect.SetAttribute("filter", "url(#greenFilter)");
            svgRoot.AppendChild(rect);

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
