// Task: Set the filter's x and y attributes to -20% to prevent clipping, then save SVG; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG that already contains a filter definition (blurFilter1)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -----------------------------------------------------------------
            // 1. Adjust the filter's x and y attributes to -20% to avoid clipping
            // -----------------------------------------------------------------
            // Locate the filter element by its id
            Element filterElement = document.QuerySelector("#blurFilter1");
            if (filterElement == null)
                throw new InvalidOperationException("Filter with id 'blurFilter1' not found.");

            // Set the x and y attributes to -20%
            filterElement.SetAttribute("x", "-20%");
            filterElement.SetAttribute("y", "-20%");

            // Save the modified SVG (filter attributes updated)
            string adjustedPath = "filter-adjusted.svg";
            document.Save(adjustedPath);
            Console.WriteLine($"Saved {adjustedPath}");

            // ---------------------------------------------------------------
            // 2. Ensure the filter is actually used by a visible shape (a rect)
            // ---------------------------------------------------------------
            // Create a <rect> element that references the filter
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");          // position
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "120");    // size
            rect.SetAttribute("height", "80");
            rect.SetAttribute("fill", "orange");  // visible fill
            rect.SetAttribute("filter", "url(#blurFilter1)"); // apply the filter

            // Append the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the final SVG where the filter is referenced by a shape
            string referencedPath = "filter-referenced.svg";
            document.Save(referencedPath);
            Console.WriteLine($"Saved {referencedPath}");
        }
    }
}
