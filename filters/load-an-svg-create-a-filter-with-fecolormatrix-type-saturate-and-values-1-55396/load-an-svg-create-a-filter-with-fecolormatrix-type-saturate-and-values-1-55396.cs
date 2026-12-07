// Task: Load an SVG, create a filter with feColorMatrix type saturate and values 1.2, apply it to a visible
//       rectangle, and save; ensure a complete filter in defs is referenced by a visible shape or a locally
//       sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> container (if not already present)
            // ------------------------------------------------------------
            var defsElement = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgElement.AppendChild(defsElement);

            // ------------------------------------------------------------
            // 2. Build the filter with <feColorMatrix> (saturate = 1.2)
            // ------------------------------------------------------------
            var filterElement = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filterElement.Id = "saturationFilter";               // filter id
            defsElement.AppendChild(filterElement);

            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";         // input source
            feColorMatrix.SetAttribute("type", "saturate");      // saturate operation
            feColorMatrix.SetAttribute("values", "1.2");         // increase saturation by 20%
            filterElement.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 3. Create a visible rectangle and reference the filter
            // ------------------------------------------------------------
            var rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = 20;    // position
            rectElement.Y.BaseVal.Value = 20;
            rectElement.Width.BaseVal.Value = 200;   // size
            rectElement.Height.BaseVal.Value = 100;
            rectElement.SetAttribute("fill", "#ff8800"); // orange fill
            rectElement.SetAttribute("stroke", "#222222");
            rectElement.SetAttribute("stroke-width", "2");
            // Apply the filter defined above
            rectElement.SetAttribute("filter", "url(#saturationFilter)");
            svgElement.AppendChild(rectElement);

            // ------------------------------------------------------------
            // 4. Save the modified SVG
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
