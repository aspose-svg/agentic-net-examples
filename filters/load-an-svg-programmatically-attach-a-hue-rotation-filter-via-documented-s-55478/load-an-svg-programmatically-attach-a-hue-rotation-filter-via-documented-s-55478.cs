// Task: Load an SVG, programmatically attach a hue rotation filter via documented SVG filter element types
//       to foreground text, and save; use feColorMatrix type hueRotate and values 45; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> container (if not already present) and add it to <svg>
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Build the hue‑rotate filter inside <defs>
            // ------------------------------------------------------------
            // <filter id="hue-rotate-filter">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "hue-rotate-filter";
            defs.AppendChild(filter);

            // <feColorMatrix in="SourceGraphic" type="hueRotate" values="45">
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "45");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 3. Add a foreground <text> element and reference the filter
            // ------------------------------------------------------------
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.Style.FontSize = "2em";
            text.SetAttribute("x", "50");
            text.SetAttribute("y", "80");
            text.SetAttribute("fill", "goldenrod");
            text.TextContent = "Hue Rotated Text";
            // Apply the filter defined above
            text.SetAttribute("filter", "url(#hue-rotate-filter)");
            svgRoot.AppendChild(text);

            // ------------------------------------------------------------
            // 4. Save the modified SVG
            // ------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
