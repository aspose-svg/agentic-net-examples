// Task: Create a filter with feBlend primitive, set result attribute, and use it as input for subsequent
//       primitive; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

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
            // Set up the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;
            svgRoot.SetAttribute("width", "200");
            svgRoot.SetAttribute("height", "200");

            // ------------------------------------------------------------
            // 1. Create <defs> and a <filter> element.
            // ------------------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "myFilter");
            filter.SetAttribute("x", "0");
            filter.SetAttribute("y", "0");
            filter.SetAttribute("width", "200");
            filter.SetAttribute("height", "200");
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 2. First primitive – Gaussian blur (produces intermediate result).
            // ------------------------------------------------------------
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.SetAttribute("stdDeviation", "4");
            blur.SetAttribute("result", "blurOut");
            filter.AppendChild(blur);

            // ------------------------------------------------------------
            // 3. Second primitive – feBlend (uses the blur result).
            //    Set its own result attribute for later use.
            // ------------------------------------------------------------
            var blend = (SVGFEBlendElement)document.CreateElementNS(SvgNamespace, "feBlend");
            blend.SetAttribute("in", "SourceGraphic");
            blend.SetAttribute("in2", "blurOut");
            blend.SetAttribute("mode", "multiply");
            blend.SetAttribute("result", "blendOut");
            filter.AppendChild(blend);

            // ------------------------------------------------------------
            // 4. Third primitive – feOffset (takes the blend result as input).
            // ------------------------------------------------------------
            var offset = (SVGFEOffsetElement)document.CreateElementNS(SvgNamespace, "feOffset");
            offset.In1.BaseVal = "blendOut";
            offset.SetAttribute("dx", "10");
            offset.SetAttribute("dy", "10");
            offset.SetAttribute("result", "finalOut");
            filter.AppendChild(offset);

            // ------------------------------------------------------------
            // 5. Visible shape that references the filter.
            // ------------------------------------------------------------
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "160");
            rect.SetAttribute("height", "160");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // Save the SVG document.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
