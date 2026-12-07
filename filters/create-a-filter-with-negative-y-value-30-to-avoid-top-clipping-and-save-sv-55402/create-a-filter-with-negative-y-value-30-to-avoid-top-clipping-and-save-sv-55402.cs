// Task: Create a filter with negative y value -30% to avoid top clipping, and save SVG; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Get the root <svg> element and set basic size attributes
            var svgRoot = document.RootElement;
            svgRoot.SetAttribute("width", "200");
            svgRoot.SetAttribute("height", "200");

            // Create a <defs> element and attach it to the root
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a <filter> element with an expanded region to avoid clipping
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");

            // Add a simple Gaussian blur primitive
            var feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.In1.BaseVal = "SourceGraphic";
            feBlur.StdDeviationX.BaseVal = 5;
            feBlur.StdDeviationY.BaseVal = 5;
            filter.AppendChild(feBlur);

            // Append the filter to the <defs> section
            defs.AppendChild(filter);

            // Create a visible rectangle that references the filter
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "160");
            rect.SetAttribute("height", "160");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // Save the SVG document
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
