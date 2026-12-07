// Task: Load an SVG, use documented SVG filter element types to add a hue rotation filter to a group, and
//       save; use feColorMatrix type hueRotate and values 45; ensure a complete filter in defs is referenced
//       by a visible shape or a locally sourced image, then save the SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace used for element creation
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // -----------------------------------------------------------------
            // 1. Ensure a <defs> element exists (create if missing)
            // -----------------------------------------------------------------
            var root = document.RootElement;
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            root.AppendChild(defs);

            // -----------------------------------------------------------------
            // 2. Create a <filter> element with a hueRotate feColorMatrix
            // -----------------------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "hueRotate45");          // filter identifier
            filter.SetAttribute("x", "0");
            filter.SetAttribute("y", "0");
            filter.SetAttribute("width", "100%");
            filter.SetAttribute("height", "100%");

            // Create <feColorMatrix> primitive
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";      // input source
            feColorMatrix.SetAttribute("type", "hueRotate"); // hueRotate operation
            feColorMatrix.SetAttribute("values", "45");       // rotate by 45 degrees

            // Assemble filter
            filter.AppendChild(feColorMatrix);
            defs.AppendChild(filter);

            // -----------------------------------------------------------------
            // 3. Create a visible group that uses the filter
            // -----------------------------------------------------------------
            var group = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            group.SetAttribute("filter", "url(#hueRotate45)"); // apply the filter

            // Add a simple rectangle inside the group so the effect is visible
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "#ff6600"); // orange rectangle

            group.AppendChild(rect);
            root.AppendChild(group);

            // -----------------------------------------------------------------
            // 4. Save the modified SVG
            // -----------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
