// Task: Load an SVG, build a filter chain where <feColorMatrix type="hueRotate"> precedes
//       <feComponentTransfer>, apply to a group, and save; ensure a complete filter in defs is referenced by
//       a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace constant used for element creation
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Load the existing SVG file (must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> section (if not already present) and add it
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Build a filter with id "myFilter"
            // ------------------------------------------------------------
            var filterBuilder = new SVGFilterElementBuilder()
                .Id("myFilter"); // set filter id

            // Build the filter element and add it to <defs>
            SVGFilterElement filter = filterBuilder.Build(document);
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 3. Add <feColorMatrix type="hueRotate"> primitive
            // ------------------------------------------------------------
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "120"); // rotate hue by 120°
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 4. Add <feComponentTransfer> primitive with a simple function
            // ------------------------------------------------------------
            // Create the <feComponentTransfer> element
            var feComponentTransfer = (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");

            // Create a child <feFuncR> element (using the concrete class that exists in the API)
            var feFuncR = (SVGFEFuncRElement)document.CreateElementNS(SvgNamespace, "feFuncR");
            feFuncR.SetAttribute("type", "linear");
            feFuncR.SetAttribute("slope", "0.8"); // reduce red channel intensity

            // Append the function element to the component transfer primitive
            feComponentTransfer.AppendChild(feFuncR);

            // Append the component transfer primitive to the filter (after the color matrix)
            filter.AppendChild(feComponentTransfer);

            // ------------------------------------------------------------
            // 5. Create a visible group that uses the filter
            // ------------------------------------------------------------
            SVGGElement filteredGroup = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            filteredGroup.SetAttribute("filter", "url(#myFilter)");

            // Add a simple rectangle so the filter effect is visible
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "red");
            filteredGroup.AppendChild(rect);

            // Append the group to the root <svg>
            svgRoot.AppendChild(filteredGroup);

            // ------------------------------------------------------------
            // 6. Save the modified SVG
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
