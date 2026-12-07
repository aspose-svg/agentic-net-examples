// Task: Load an SVG, set feBlend attributes in and in2 to SourceGraphic and a defined blurred result, set
//       mode normal, apply the filter to a shape, and save; ensure a complete filter in defs is referenced
//       by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // -------------------------------------------------
            // 1. Ensure a <defs> element exists
            // -------------------------------------------------
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // -------------------------------------------------
            // 2. Create the filter and its primitives
            // -------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            // Gaussian blur primitive
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.Result.BaseVal = "blurResult";
            blur.StdDeviationX.BaseVal = 5;
            blur.StdDeviationY.BaseVal = 5;
            filter.AppendChild(blur);

            // Blend primitive
            var blend = document.CreateElementNS(SvgNamespace, "feBlend");
            blend.SetAttribute("in", "SourceGraphic");
            blend.SetAttribute("in2", "blurResult");
            blend.SetAttribute("mode", "normal");
            filter.AppendChild(blend);

            // -------------------------------------------------
            // 3. Apply the filter to a visible shape (first <rect>)
            // -------------------------------------------------
            Element shape = document.QuerySelector("rect");
            if (shape != null)
            {
                shape.SetAttribute("filter", "url(#myFilter)");
            }
            else
            {
                // No rectangle found – create one
                var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
                rect.X.BaseVal.Value = 20;
                rect.Y.BaseVal.Value = 20;
                rect.Width.BaseVal.Value = 120;
                rect.Height.BaseVal.Value = 80;
                rect.SetAttribute("fill", "orange");
                rect.SetAttribute("filter", "url(#myFilter)");
                document.RootElement.AppendChild(rect);
            }

            // -------------------------------------------------
            // 4. Save the modified SVG
            // -------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
