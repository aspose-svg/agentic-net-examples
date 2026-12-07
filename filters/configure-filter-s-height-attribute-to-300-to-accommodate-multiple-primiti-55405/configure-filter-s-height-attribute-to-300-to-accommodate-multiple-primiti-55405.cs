// Task: Configure filter's height attribute to 300% to accommodate multiple primitives, and save SVG; ensure
//       a complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path for the resulting SVG file
        const string outputPath = "output.svg";

        // Create an empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement root = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> container
            // ------------------------------------------------------------
            Element defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            root.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Create a <filter> with height set to 300%
            // ------------------------------------------------------------
            Element filter = document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.SetAttribute("id", "myFilter");
            filter.SetAttribute("x", "0%");
            filter.SetAttribute("y", "0%");
            filter.SetAttribute("width", "100%");
            // Height attribute configured to 300% as required
            filter.SetAttribute("height", "300%");
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 3. Add filter primitives (Gaussian blur, offset, blend)
            // ------------------------------------------------------------
            // feGaussianBlur
            Element feBlur = document.CreateElementNS("http://www.w3.org/2000/svg", "feGaussianBlur");
            feBlur.SetAttribute("in", "SourceGraphic");
            feBlur.SetAttribute("stdDeviation", "4");
            filter.AppendChild(feBlur);

            // feOffset
            Element feOffset = document.CreateElementNS("http://www.w3.org/2000/svg", "feOffset");
            feOffset.SetAttribute("dx", "5");
            feOffset.SetAttribute("dy", "5");
            feOffset.SetAttribute("result", "offsetBlur");
            filter.AppendChild(feOffset);

            // feBlend
            Element feBlend = document.CreateElementNS("http://www.w3.org/2000/svg", "feBlend");
            feBlend.SetAttribute("in", "SourceGraphic");
            feBlend.SetAttribute("in2", "offsetBlur");
            feBlend.SetAttribute("mode", "normal");
            filter.AppendChild(feBlend);

            // ------------------------------------------------------------
            // 4. Create a visible shape that references the filter
            // ------------------------------------------------------------
            Element rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "150");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            root.AppendChild(rect);

            // ------------------------------------------------------------
            // 5. Save the SVG document
            // ------------------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
