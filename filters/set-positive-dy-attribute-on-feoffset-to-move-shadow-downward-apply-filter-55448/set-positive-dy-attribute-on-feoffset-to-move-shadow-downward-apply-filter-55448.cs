// Task: Set positive dy attribute on feOffset to move shadow downward, apply filter, and save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    // SVG namespace constant used for CreateElementNS calls
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Root <svg> element
            var svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> container and add it to the root
            // ------------------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Build a <filter> element (id="shadow") inside <defs>
            // ------------------------------------------------------------
            var filterBuilder = new SVGFilterElementBuilder()
                .Id("shadow")
                .X(-20)
                .Y(-20)
                .Width(150)
                .Height(150);

            var filter = filterBuilder.Build(document);
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 3. Add <feOffset> with a positive dy (move shadow down)
            // ------------------------------------------------------------
            var offset = new SVGFEOffsetElementBuilder()
                .Dx(0)          // no horizontal shift
                .Dy(5)          // positive vertical shift
                .Build(document);
            offset.In1.BaseVal = "SourceAlpha";
            offset.Result.BaseVal = "offset";
            filter.AppendChild(offset);

            // ------------------------------------------------------------
            // 4. Add <feGaussianBlur> to blur the offset result
            // ------------------------------------------------------------
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "offset";
            blur.SetAttribute("stdDeviation", "3");
            blur.Result.BaseVal = "blur";
            filter.AppendChild(blur);

            // ------------------------------------------------------------
            // 5. Add <feBlend> to blend the blurred shadow with the original graphic
            // ------------------------------------------------------------
            var blend = (SVGFEBlendElement)document.CreateElementNS(SvgNamespace, "feBlend");
            blend.SetAttribute("in", "SourceGraphic");
            blend.SetAttribute("in2", "blur");
            blend.SetAttribute("mode", "normal");
            filter.AppendChild(blend);

            // ------------------------------------------------------------
            // 6. Create a visible shape (rectangle) that uses the filter
            // ------------------------------------------------------------
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#shadow)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // 7. Save the resulting SVG
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
