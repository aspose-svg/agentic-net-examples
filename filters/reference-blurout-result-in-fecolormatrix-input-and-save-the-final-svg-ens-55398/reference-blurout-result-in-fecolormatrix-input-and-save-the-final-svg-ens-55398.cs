// Task: Reference 'blurOut' result in feColorMatrix input, and save the final SVG; ensure a complete filter
//       in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace constant used for element creation.
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Reference to the root <svg> element.
            var svgRoot = document.RootElement;

            // Set basic canvas size (optional, but helpful for viewing).
            svgRoot.SetAttribute("width", "200");
            svgRoot.SetAttribute("height", "200");

            // ------------------------------------------------------------
            // 1. Create <defs> container and add it to the root.
            // ------------------------------------------------------------
            var defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Build a filter that first blurs the source graphic and then
            //    feeds the blurred result ("blurOut") into a color matrix.
            // ------------------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";                     // <filter id="myFilter">
            // Extend the filter region to avoid clipping of the blurred output.
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // ---- feGaussianBlur primitive (produces "blurOut") ----
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";         // input is the original graphic
            blur.Result.BaseVal = "blurOut";            // name of the output of this primitive
            blur.SetStdDeviation(5, 5);                 // moderate blur
            filter.AppendChild(blur);

            // ---- feColorMatrix primitive (takes "blurOut" as input) ----
            var colorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            colorMatrix.In1.BaseVal = "blurOut";        // use the blurred result
            colorMatrix.SetAttribute("type", "saturate");
            colorMatrix.SetAttribute("values", "2");   // increase saturation
            filter.AppendChild(colorMatrix);

            // ------------------------------------------------------------
            // 3. Add a visible shape that references the filter.
            // ------------------------------------------------------------
            var rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "160");
            rect.SetAttribute("height", "160");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)"); // apply the filter
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // 4. Save the resulting SVG.
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
