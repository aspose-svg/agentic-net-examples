// Task: Load an SVG, combine <feColorMatrix type="saturate"> with <feFuncG> in one filter, apply to a
//       polygon, and save; nest linear channel functions inside feComponentTransfer: feFuncG slope 1.2
//       intercept 0; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file.
        using (var document = new SVGDocument("input.svg"))
        {
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Root <svg> element.
            var svgRoot = document.RootElement;

            // Create <defs> container and add it to the root.
            var defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a <filter> element with an id.
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "combinedFilter";
            defs.AppendChild(filter);

            // ---- feColorMatrix (saturate) ----
            var feColorMatrix = document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "1.5"); // increase saturation
            filter.AppendChild(feColorMatrix);

            // ---- feComponentTransfer with nested feFuncG ----
            var feComponentTransfer = document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(feComponentTransfer);

            var feFuncG = document.CreateElementNS(SvgNamespace, "feFuncG");
            feFuncG.SetAttribute("type", "linear");
            feFuncG.SetAttribute("slope", "1.2");
            feFuncG.SetAttribute("intercept", "0");
            feComponentTransfer.AppendChild(feFuncG);

            // Create a visible polygon and reference the filter.
            var polygon = (SVGPolygonElement)document.CreateElementNS(SvgNamespace, "polygon");
            polygon.SetAttribute("id", "myPolygon");
            polygon.SetAttribute("points", "200,10 250,190 160,210");
            polygon.SetAttribute("fill", "lightblue");
            polygon.SetAttribute("stroke", "#222222");
            polygon.SetAttribute("stroke-width", "2");
            polygon.SetAttribute("filter", "url(#combinedFilter)");
            svgRoot.AppendChild(polygon);

            // Save the modified SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
