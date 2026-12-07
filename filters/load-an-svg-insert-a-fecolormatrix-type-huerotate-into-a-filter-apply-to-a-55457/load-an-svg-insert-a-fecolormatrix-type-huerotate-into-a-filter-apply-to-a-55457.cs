// Task: Load an SVG, insert a <feColorMatrix type="hueRotate"> into a filter, apply to a rectangle, and
//       save; use feColorMatrix type hueRotate and values 45; ensure a complete filter in defs is referenced
//       by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace URI used for element creation
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Load the existing SVG file (must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> container (if not already present)
            // ------------------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Create a <filter> element with an ID
            // ------------------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "hueRotate45");
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 3. Create <feColorMatrix> primitive (type hueRotate, values 45)
            // ------------------------------------------------------------
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "45");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 4. Create a visible rectangle and apply the filter
            // ------------------------------------------------------------
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;      // X position
            rect.Y.BaseVal.Value = 20;      // Y position
            rect.Width.BaseVal.Value = 200; // Width
            rect.Height.BaseVal.Value = 100; // Height
            rect.SetAttribute("fill", "#ff0000"); // Red fill to see hue rotation
            rect.SetAttribute("filter", "url(#hueRotate45)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // 5. Save the modified SVG
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
