// Task: Set feDropShadow in attribute to SourceGraphic, apply to polygon, and save SVG; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // <defs> container for definitions.
            Element defs = (Element)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter> element that will hold the feDropShadow primitive.
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "shadow");
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // feDropShadow primitive – set dx, dy, stdDeviation and the required 'in' attribute.
            SVGFEDropShadowElement dropShadow = new SVGFEDropShadowElementBuilder()
                .Dx(5)                     // horizontal offset
                .Dy(5)                     // vertical offset
                .StdDeviation(3)           // blur amount
                .Build(document);          // create the element in the document
            dropShadow.SetAttribute("in", "SourceGraphic"); // use the source graphic as input
            filter.AppendChild(dropShadow);

            // Create a polygon that will use the filter.
            SVGPolygonElement polygon = new SVGPolygonElementBuilder()
                .Build(document);          // create the element in the document
            polygon.SetAttribute("points", "50,15 90,80 10,80"); // triangle shape
            polygon.SetAttribute("fill", "orange");
            polygon.SetAttribute("filter", "url(#shadow)");    // reference the filter
            svgRoot.AppendChild(polygon);

            // Save the resulting SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
