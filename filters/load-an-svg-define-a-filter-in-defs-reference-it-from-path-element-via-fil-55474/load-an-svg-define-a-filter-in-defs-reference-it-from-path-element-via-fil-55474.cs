// Task: Load an SVG, define a filter in <defs>, reference it from <path> element via filter attribute, and
//       save; populate the filter with feColorMatrix type saturate, values 0.5; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create a <defs> element (if the source already has one,
            //    this will add another – acceptable for the example)
            // ------------------------------------------------------------
            SVGDefsElement defsElement = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgElement.AppendChild(defsElement);

            // ------------------------------------------------------------
            // 2. Define a <filter> with an <feColorMatrix> (saturate 0.5)
            // ------------------------------------------------------------
            SVGFilterElement filterElement = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filterElement.Id = "saturationHalf";               // filter id
            defsElement.AppendChild(filterElement);

            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";       // input source
            feColorMatrix.SetAttribute("type", "saturate");    // saturate operation
            feColorMatrix.SetAttribute("values", "0.5");       // 50 % saturation
            filterElement.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 3. Create a visible <path> that uses the filter
            // ------------------------------------------------------------
            SVGPathElement pathElement = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            // Simple rectangle path
            pathElement.SetAttribute("d", "M 50 50 L 250 50 L 250 250 L 50 250 Z");
            pathElement.SetAttribute("stroke", "black");
            pathElement.SetAttribute("fill", "none");
            pathElement.SetAttribute("stroke-width", "2");
            // Reference the filter defined above
            pathElement.SetAttribute("filter", "url(#saturationHalf)");
            svgElement.AppendChild(pathElement);

            // ------------------------------------------------------------
            // 4. Save the modified SVG
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
