// Task: Add an feDropShadow primitive with dx and dy set to 5, then save SVG; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Set basic size for the root <svg> element
            var root = document.RootElement;
            root.SetAttribute("width", "200");
            root.SetAttribute("height", "200");

            // <defs> container for definitions
            var defs = (SVGElement)document.CreateElementNS(SvgNamespace, "defs");
            root.AppendChild(defs);

            // <filter> element that will hold the drop‑shadow primitive
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "shadow";
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // Add <feDropShadow> primitive with dx=5 and dy=5
            var dropShadowBuilder = new SVGFEDropShadowElementBuilder()
                .Dx(5)
                .Dy(5);
            var dropShadow = (SVGFEDropShadowElement)dropShadowBuilder.Build(document);
            filter.AppendChild(dropShadow);

            // A visible rectangle that references the filter
            var rect = (SVGElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#shadow)");
            root.AppendChild(rect);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
