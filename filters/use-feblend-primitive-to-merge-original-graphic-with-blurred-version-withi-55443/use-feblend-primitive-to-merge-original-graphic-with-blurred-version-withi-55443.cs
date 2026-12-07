// Task: Use feBlend primitive to merge original graphic with blurred version within a filter; use feBlend in
//       and in2 attributes, never in1; ensure a complete filter in defs is referenced by a visible shape or
//       a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string svgNs = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement root = document.RootElement;
            root.SetAttribute("width", "400");
            root.SetAttribute("height", "300");

            // Create <defs> container
            Element defs = document.CreateElementNS(svgNs, "defs");
            root.AppendChild(defs);

            // Create <filter> element with expanded region to avoid clipping
            Element filter = document.CreateElementNS(svgNs, "filter");
            filter.SetAttribute("id", "blurBlend");
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // Add <feGaussianBlur> primitive (blur the source graphic)
            Element feBlur = document.CreateElementNS(svgNs, "feGaussianBlur");
            feBlur.SetAttribute("in", "SourceGraphic");
            feBlur.SetAttribute("stdDeviation", "5");
            feBlur.SetAttribute("result", "blur");
            filter.AppendChild(feBlur);

            // Add <feBlend> primitive (merge original with blurred version)
            Element feBlend = document.CreateElementNS(svgNs, "feBlend");
            feBlend.SetAttribute("in", "SourceGraphic");
            feBlend.SetAttribute("in2", "blur");
            feBlend.SetAttribute("mode", "normal");
            filter.AppendChild(feBlend);

            // Create a visible shape that uses the filter
            Element rect = document.CreateElementNS(svgNs, "rect");
            rect.SetAttribute("x", "50");
            rect.SetAttribute("y", "50");
            rect.SetAttribute("width", "300");
            rect.SetAttribute("height", "200");
            rect.SetAttribute("fill", "#ffa500");
            rect.SetAttribute("filter", "url(#blurBlend)");
            root.AppendChild(rect);

            // Save the SVG document
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
