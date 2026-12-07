// Task: Create a <defs> element, add an SVGFilterElement with id 'blurFilter', and save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string outputPath = "output.svg";

        using (SVGDocument document = new SVGDocument())
        {
            // Create <defs> element and add it to the root <svg>
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            document.RootElement.AppendChild(defs);

            // Build a <filter> element with proper region attributes
            var builder1 = new SVGFilterElementBuilder();
            builder1.Id("blurFilter");
            builder1.Attribute("x", "-20%");
            builder1.Attribute("y", "-20%");
            builder1.Attribute("width", "140%");
            builder1.Attribute("height", "140%");
            var filterBuilder = builder1.AddFeGaussianBlur(fb =>
                {
                    fb.In("SourceGraphic");
                    fb.StdDeviation(4);
                });

            // Create the filter element and attach it to <defs>
            var filterElement = filterBuilder.Build(document);
            defs.AppendChild(filterElement);

            // Create a visible rectangle that references the filter
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#blurFilter)");
            document.RootElement.AppendChild(rect);

            // Save the SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
