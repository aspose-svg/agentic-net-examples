// Task: Set required filter attributes x, y, width, height on the <filter> via SetAttribute; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Output file name
        const string outputPath = "output.svg";

        // Create an empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // -----------------------------------------------------------------
            // 1. Create <defs> container and add it to the root <svg> element
            // -----------------------------------------------------------------
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            document.RootElement.AppendChild(defs);

            // ---------------------------------------------------------------
            // 2. Create a <filter> element, set required attributes via SetAttribute
            // ---------------------------------------------------------------
            Element filter = document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "myFilter");   // filter identifier
            filter.SetAttribute("x", "-20%");        // extended region to avoid clipping
            filter.SetAttribute("y", "-20%");        // extended region to avoid clipping
            filter.SetAttribute("width", "140%");    // extended region to avoid clipping
            filter.SetAttribute("height", "140%");   // extended region to avoid clipping
            defs.AppendChild(filter);

            // ---------------------------------------------------------------
            // 3. Add a simple primitive to the filter (e.g., feGaussianBlur)
            // ---------------------------------------------------------------
            Element feBlur = document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.SetAttribute("in", "SourceGraphic");
            feBlur.SetAttribute("stdDeviation", "4");
            filter.AppendChild(feBlur);

            // ---------------------------------------------------------------
            // 4. Create a visible shape (a rectangle) that references the filter
            // ---------------------------------------------------------------
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "160");
            rect.SetAttribute("height", "160");
            rect.SetAttribute("fill", "#ff8800");
            // Apply the filter defined above
            rect.SetAttribute("filter", "url(#myFilter)");
            document.RootElement.AppendChild(rect);

            // ---------------------------------------------------------------
            // 5. Save the SVG document
            // ---------------------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
