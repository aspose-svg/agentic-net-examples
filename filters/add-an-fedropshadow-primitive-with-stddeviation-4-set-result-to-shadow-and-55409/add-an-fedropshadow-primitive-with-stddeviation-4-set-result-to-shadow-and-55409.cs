// Task: Add an feDropShadow primitive with stdDeviation 4, set result to 'shadow', and save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Root <svg> element.
            var svgRoot = document.RootElement;

            // <defs> container for definitions.
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            svgRoot.AppendChild(defs);

            // <filter> element that will hold the drop‑shadow primitive.
            var filter = document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.SetAttribute("id", "shadow");
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // <feDropShadow> primitive with stdDeviation 4 and result name "shadow".
            var dropShadow = document.CreateElementNS("http://www.w3.org/2000/svg", "feDropShadow") as SVGFEDropShadowElement;
            if (dropShadow == null) throw new InvalidOperationException("Failed to create feDropShadow element.");
            dropShadow.SetStdDeviation(4, 4);               // stdDeviation="4 4"
            dropShadow.Result.BaseVal = "shadow";           // result="shadow"
            filter.AppendChild(dropShadow);

            // A visible rectangle that references the filter.
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#shadow)");
            svgRoot.AppendChild(rect);

            // Save the SVG document.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
