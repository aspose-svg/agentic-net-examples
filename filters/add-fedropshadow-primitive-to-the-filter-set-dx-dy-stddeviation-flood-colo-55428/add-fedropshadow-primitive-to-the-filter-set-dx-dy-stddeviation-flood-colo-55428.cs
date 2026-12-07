// Task: Add feDropShadow primitive to the filter, set dx, dy, stdDeviation, flood-color, flood-opacity
//       attributes; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Root <svg> element.
            var svg = document.RootElement;
            // Optional size for the canvas.
            svg.SetAttribute("width", "200");
            svg.SetAttribute("height", "200");

            // <defs> container for definitions.
            var defs = (SVGDefsElement)document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            svg.AppendChild(defs);

            // <filter> element that will hold the drop‑shadow primitive.
            var filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.Id = "shadow";
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "200");
            filter.SetAttribute("height", "200");
            defs.AppendChild(filter);

            // <feDropShadow> primitive.
            var dropShadow = (SVGFEDropShadowElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feDropShadow");
            // Set offset, blur radius and colour/opacity of the shadow.
            dropShadow.Dx.BaseVal = 5;                     // dx attribute
            dropShadow.Dy.BaseVal = 5;                     // dy attribute
            dropShadow.SetStdDeviation(3, 3);              // stdDeviation attribute
            dropShadow.SetAttribute("flood-color", "gray");   // shadow colour
            dropShadow.SetAttribute("flood-opacity", "0.7"); // shadow opacity
            filter.AppendChild(dropShadow);

            // A visible rectangle that uses the filter.
            var rect = (SVGRectElement)document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "120");
            rect.SetAttribute("height", "120");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#shadow)");
            svg.AppendChild(rect);

            // Save the SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
