// Task: Add feOffset and feGaussianBlur primitives to a filter for custom shadow effect; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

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
            // Set basic size for the root <svg> element.
            document.RootElement.SetAttribute("width", "400");
            document.RootElement.SetAttribute("height", "300");
            document.RootElement.SetAttribute("viewBox", "0 0 400 300");

            // Create <defs> container for definitions.
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            document.RootElement.AppendChild(defs);

            // Build a <filter> element with an id.
            var filterBuilder = new SVGFilterElementBuilder();
            filterBuilder.Id("customShadow");
            filterBuilder.Attribute("x", "-20%");
            filterBuilder.Attribute("y", "-20%");
            filterBuilder.Attribute("width", "140%");
            filterBuilder.Attribute("height", "140%");
            var filter = filterBuilder.Build(document);
            defs.AppendChild(filter);

            // Add <feOffset> primitive.
            var offset = new SVGFEOffsetElementBuilder()
                .In("SourceAlpha")
                .Result("offset")
                .Dx(4)          // horizontal offset
                .Dy(4)          // vertical offset
                .Build(document);
            filter.AppendChild(offset);

            // Add <feGaussianBlur> primitive.
            var blur = new SVGFEGaussianBlurElementBuilder()
                .In("offset")
                .Result("blur")
                .StdDeviation(3)   // blur radius
                .Build(document);
            filter.AppendChild(blur);

            // Add <feBlend> primitive to combine the original graphic with the blurred offset.
            var blend = document.CreateElementNS("http://www.w3.org/2000/svg", "feBlend") as SVGFEBlendElement;
            blend.In1.BaseVal = "SourceGraphic";
            blend.In2.BaseVal = "blur";
            blend.SetAttribute("mode", "normal");
            filter.AppendChild(blend);

            // Create a visible rectangle that uses the filter.
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "100");
            rect.SetAttribute("y", "80");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "120");
            rect.SetAttribute("fill", "#ff6600");               // orange fill
            rect.SetAttribute("filter", "url(#customShadow)"); // apply the custom filter
            document.RootElement.AppendChild(rect);

            // Save the SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
