// Task: Create a filter containing only feGaussianBlur primitive, apply to line element, and save SVG;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;
            svgRoot.SetAttribute("width", "400");
            svgRoot.SetAttribute("height", "300");

            // ---------- Create <defs> ----------
            var defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ---------- Create <filter> ----------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "blurFilter");
            // Expand the filter region to avoid clipping.
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // ---------- Add <feGaussianBlur> primitive ----------
            var feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.In1.BaseVal = "SourceGraphic";
            feBlur.SetStdDeviation(4f, 4f);
            filter.AppendChild(feBlur);

            // ---------- Create a visible <line> and apply the filter ----------
            var line = (SVGLineElement)document.CreateElementNS(SvgNamespace, "line");
            line.SetAttribute("x1", "50");
            line.SetAttribute("y1", "50");
            line.SetAttribute("x2", "350");
            line.SetAttribute("y2", "250");
            line.SetAttribute("stroke", "black");
            line.SetAttribute("stroke-width", "2");
            line.SetAttribute("filter", "url(#blurFilter)");
            svgRoot.AppendChild(line);

            // Save the resulting SVG.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
