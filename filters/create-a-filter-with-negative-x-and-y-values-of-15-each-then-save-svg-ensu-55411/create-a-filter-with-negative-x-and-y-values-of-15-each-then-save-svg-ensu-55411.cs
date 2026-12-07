// Task: Create a filter with negative x and y values of -15% each, then save SVG; ensure a complete filter
//       in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Output file name
        const string outputFile = "output.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Set basic size for the root <svg> element (optional but helpful)
            document.RootElement.SetAttribute("width", "200");
            document.RootElement.SetAttribute("height", "200");

            // ------------------------------------------------------------
            // 1. Create <defs> container
            // ------------------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            document.RootElement.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Create a <filter> with negative x and y (-15%)
            // ------------------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("x", "-15%");
            filter.SetAttribute("y", "-15%");
            // Width/height larger than 100% to keep the filtered content visible
            filter.SetAttribute("width", "130%");
            filter.SetAttribute("height", "130%");
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 3. Add a simple primitive (feGaussianBlur) so the filter is complete
            // ------------------------------------------------------------
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feGaussianBlur");
            blur.SetAttribute("in", "SourceGraphic");
            blur.SetAttribute("stdDeviation", "2");
            filter.AppendChild(blur);

            // ------------------------------------------------------------
            // 4. Create a visible shape that references the filter
            // ------------------------------------------------------------
            var rect = (SVGRectElement)document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "30");
            rect.SetAttribute("y", "30");
            rect.SetAttribute("width", "140");
            rect.SetAttribute("height", "140");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            document.RootElement.AppendChild(rect);

            // ------------------------------------------------------------
            // 5. Save the SVG document
            // ------------------------------------------------------------
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
