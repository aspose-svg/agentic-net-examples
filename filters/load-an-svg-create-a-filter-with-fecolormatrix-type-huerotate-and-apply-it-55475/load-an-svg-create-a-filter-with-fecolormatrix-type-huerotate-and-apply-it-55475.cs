// Task: Load an SVG, create a filter with <feColorMatrix type="hueRotate"> and apply it to group of shapes,
//       then save; use feColorMatrix type hueRotate and values 45; ensure a complete filter in defs is
//       referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element.
            var svgRoot = document.RootElement;

            // -----------------------------------------------------------------
            // 1. Ensure a <defs> element exists (create if missing).
            // -----------------------------------------------------------------
            var defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // -----------------------------------------------------------------
            // 2. Create a <filter> element with an id and add it to <defs>.
            // -----------------------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "hueRotateFilter";               // <filter id="hueRotateFilter">
            defs.AppendChild(filter);

            // -----------------------------------------------------------------
            // 3. Create <feColorMatrix> primitive (type=hueRotate, values=45).
            // -----------------------------------------------------------------
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic"; // in="SourceGraphic"
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "45");
            filter.AppendChild(feColorMatrix);

            // -----------------------------------------------------------------
            // 4. Create a group (<g>) that will use the filter.
            // -----------------------------------------------------------------
            var groupBuilder = new SVGGElementBuilder();
            var group = groupBuilder.Build(document);
            group.SetAttribute("filter", "url(#hueRotateFilter)");
            svgRoot.AppendChild(group);

            // -----------------------------------------------------------------
            // 5. Add a visible shape (a red rectangle) to the group.
            // -----------------------------------------------------------------
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "150");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "red");
            group.AppendChild(rect);

            // -----------------------------------------------------------------
            // 6. Save the modified SVG.
            // -----------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
