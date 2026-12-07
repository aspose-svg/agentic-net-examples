// Task: Create a filter with id 'blurShadow', include Gaussian blur and drop shadow primitives, then save
//       SVG; ensure a complete filter in defs is referenced by a visible shape or a locally sourced image,
//       then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Set basic canvas size (optional, but makes the output clearer).
            document.RootElement.SetAttribute("width", "200");
            document.RootElement.SetAttribute("height", "200");

            // Create <defs> container for definitions.
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            document.RootElement.AppendChild(defs);

            // Build the <filter> element with id 'blurShadow'.
            var filterBuilder = new SVGFilterElementBuilder()
                .Id("blurShadow")
                .X(0)
                .Y(0)
                .Width(200)
                .Height(200);
            var filter = filterBuilder.Build(document);
            defs.AppendChild(filter);

            // Add a Gaussian blur primitive to the filter.
            var blur = new SVGFEGaussianBlurElementBuilder()
                .StdDeviation(2)               // blur radius
                .Build(document);
            filter.AppendChild(blur);

            // Add a drop shadow primitive to the filter.
            var dropShadow = new SVGFEDropShadowElementBuilder()
                .Dx(4)                         // horizontal offset
                .Dy(4)                         // vertical offset
                .StdDeviation(2)               // shadow blur
                .Build(document);
            filter.AppendChild(dropShadow);

            // Create a visible rectangle that uses the filter.
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#blurShadow)");
            document.RootElement.AppendChild(rect);

            // Save the SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
