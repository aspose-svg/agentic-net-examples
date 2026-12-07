// Task: Define result attribute on feOffset, feed it into feGaussianBlur, and use result in feBlend; use
//       feBlend in and in2 attributes, never in1; ensure a complete filter in defs is referenced by a
//       visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;
            svgRoot.SetAttribute("width", "200");
            svgRoot.SetAttribute("height", "200");

            // <defs> container for definitions.
            var defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter> element with an id.
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "myFilter");
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // <feOffset> with a result name.
            var feOffset = document.CreateElementNS(SvgNamespace, "feOffset");
            feOffset.SetAttribute("dx", "5");
            feOffset.SetAttribute("dy", "5");
            feOffset.SetAttribute("in", "SourceAlpha");
            feOffset.SetAttribute("result", "offsetOut");
            filter.AppendChild(feOffset);

            // <feGaussianBlur> that takes the offset result and produces another result.
            var feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.In1.BaseVal = "offsetOut";
            feBlur.Result.BaseVal = "blurOut";
            feBlur.SetStdDeviation(3, 3);
            filter.AppendChild(feBlur);

            // <feBlend> that blends the original graphic with the blurred offset.
            var feBlend = document.CreateElementNS(SvgNamespace, "feBlend");
            feBlend.SetAttribute("in", "SourceGraphic");   // first input
            feBlend.SetAttribute("in2", "blurOut");        // second input (result from blur)
            feBlend.SetAttribute("mode", "normal");
            filter.AppendChild(feBlend);

            // A visible rectangle that uses the filter.
            var rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "160");
            rect.SetAttribute("height", "160");
            rect.SetAttribute("fill", "#ff8800");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // Save the SVG document.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
