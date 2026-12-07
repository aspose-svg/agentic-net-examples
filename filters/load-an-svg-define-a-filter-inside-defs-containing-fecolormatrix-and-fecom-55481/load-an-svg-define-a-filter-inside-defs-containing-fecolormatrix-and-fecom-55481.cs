// Task: Load an SVG, define a filter inside <defs> containing <feColorMatrix> and <feComponentTransfer>,
//       apply to illustration, and save; ensure a complete filter in defs is referenced by a visible shape
//       or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Path to the source SVG (already present in the sandbox)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Namespace URI for SVG elements
            const string svgNs = "http://www.w3.org/2000/svg";

            // ------------------------------------------------------------
            // 1. Create <defs> (if not already present) and add a filter
            // ------------------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS(svgNs, "defs");
            svgRoot.AppendChild(defs);

            // Create the <filter> element and give it an id
            var filter = (SVGFilterElement)document.CreateElementNS(svgNs, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 2. Add <feColorMatrix> primitive (saturation increase)
            // ------------------------------------------------------------
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(svgNs, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "2");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 3. Add <feComponentTransfer> with a simple <feFuncR>
            // ------------------------------------------------------------
            var feComponentTransfer = (SVGElement)document.CreateElementNS(svgNs, "feComponentTransfer");
            // Example: reduce red channel intensity
            var feFuncR = (SVGFEFuncRElement)document.CreateElementNS(svgNs, "feFuncR");
            feFuncR.SetAttribute("type", "linear");
            feFuncR.SetAttribute("slope", "0.5");
            feComponentTransfer.AppendChild(feFuncR);
            filter.AppendChild(feComponentTransfer);

            // ------------------------------------------------------------
            // 4. Create a visible shape and apply the filter to it
            // ------------------------------------------------------------
            var rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 150;
            rect.SetAttribute("fill", "orange");
            // Reference the filter defined above
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // 5. Save the modified SVG
            // ------------------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
