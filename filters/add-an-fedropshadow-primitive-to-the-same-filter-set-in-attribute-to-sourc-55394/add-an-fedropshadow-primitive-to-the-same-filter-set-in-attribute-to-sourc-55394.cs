// Task: Add an feDropShadow primitive to the same filter, set in attribute to SourceAlpha, and save SVG;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            const string SvgNs = "http://www.w3.org/2000/svg";

            // Root <svg> element.
            var root = document.RootElement;

            // <defs> container for definitions.
            var defs = document.CreateElementNS(SvgNs, "defs");
            root.AppendChild(defs);

            // Create a <filter> element and set its attributes.
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNs, "filter");
            filter.Id = "shadow";
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // Create a <feDropShadow> primitive, configure it, and add it to the filter.
            var dropShadow = (SVGFEDropShadowElement)document.CreateElementNS(SvgNs, "feDropShadow");
            dropShadow.Dx.BaseVal = 10;
            dropShadow.Dy.BaseVal = 10;
            dropShadow.SetStdDeviation(3, 3);
            dropShadow.In1.BaseVal = "SourceAlpha";
            filter.AppendChild(dropShadow);

            // Create a visible rectangle that uses the filter.
            var rect = document.CreateElementNS(SvgNs, "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#shadow)");
            root.AppendChild(rect);

            // Save the SVG file.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
