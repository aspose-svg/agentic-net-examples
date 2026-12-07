// Task: Set feDropShadow result attribute to 'shadowOut' and reference it in subsequent blur primitive, then
//       save SVG; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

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
            // Root <svg> element.
            var svgRoot = document.RootElement;

            // Create <defs> container.
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            svgRoot.AppendChild(defs);

            // Build a <filter> element.
            var filter = new SVGFilterElementBuilder()
                .Build(document);
            filter.SetAttribute("id", "myFilter");
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // Add <feDropShadow> primitive with result="shadowOut".
            var dropShadow = new SVGFEDropShadowElementBuilder()
                .Dx(10)               // horizontal offset
                .Dy(10)               // vertical offset
                .StdDeviation(3)      // blur radius
                .Build(document);
            dropShadow.SetAttribute("result", "shadowOut"); // set the result name
            filter.AppendChild(dropShadow);

            // Add <feGaussianBlur> that uses the previous result as input.
            var blur = new SVGFEGaussianBlurElementBuilder()
                .StdDeviation(2)      // additional blur
                .Build(document);
            blur.SetAttribute("in", "shadowOut"); // reference the drop‑shadow output
            blur.SetAttribute("result", "blurOut");
            filter.AppendChild(blur);

            // (Optional) Add a blend to combine with the original graphic.
            var blend = document.CreateElementNS("http://www.w3.org/2000/svg", "feBlend");
            blend.SetAttribute("in", "SourceGraphic");
            blend.SetAttribute("in2", "blurOut");
            blend.SetAttribute("mode", "normal");
            filter.AppendChild(blend);

            // Create a visible rectangle that uses the filter.
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // Save the SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
