// Task: Set result attribute of feGaussianBlur to 'blurOut' for later use, and save SVG; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Namespace for SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Build <defs> and a filter containing <feGaussianBlur>
            // ------------------------------------------------------------
            // <defs>
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="myBlurFilter">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "myBlurFilter");
            defs.AppendChild(filter);

            // <feGaussianBlur in="SourceGraphic" stdDeviation="4" result="blurOut"/>
            SVGFEGaussianBlurElement feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.SetAttribute("in", "SourceGraphic");
            feBlur.SetAttribute("stdDeviation", "4");
            // Set the required result attribute
            feBlur.SetAttribute("result", "blurOut");
            filter.AppendChild(feBlur);

            // ------------------------------------------------------------
            // 2. Add a visible shape that references the filter
            // ------------------------------------------------------------
            // <rect x="20" y="20" width="200" height="150" fill="red" filter="url(#myBlurFilter)"/>
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "red");
            rect.SetAttribute("filter", "url(#myBlurFilter)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // 3. Save the modified SVG
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
