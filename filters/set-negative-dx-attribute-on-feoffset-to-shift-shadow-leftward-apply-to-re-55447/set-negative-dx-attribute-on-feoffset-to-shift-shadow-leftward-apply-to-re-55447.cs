// Task: Set negative dx attribute on feOffset to shift shadow leftward, apply to rectangle, and save; ensure
//       a complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -------------------------------------------------
            // Build <defs> with a filter that uses a negative dx
            // -------------------------------------------------
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="shadow" x="-20" y="-20" width="150" height="150">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "shadow");
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // <feOffset in="SourceAlpha" dx="-10" dy="0" result="offset" />
            SVGFEOffsetElement offset = (SVGFEOffsetElement)document.CreateElementNS(SvgNamespace, "feOffset");
            offset.SetAttribute("in", "SourceAlpha");
            offset.SetAttribute("dx", "-10");   // negative dx shifts the shadow leftward
            offset.SetAttribute("dy", "0");
            offset.SetAttribute("result", "offset");
            filter.AppendChild(offset);

            // <feGaussianBlur in="offset" stdDeviation="3" result="blur" />
            Element blur = document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.SetAttribute("in", "offset");
            blur.SetAttribute("stdDeviation", "3");
            blur.SetAttribute("result", "blur");
            filter.AppendChild(blur);

            // <feBlend in="SourceGraphic" in2="blur" mode="normal" />
            SVGFEBlendElement blend = (SVGFEBlendElement)document.CreateElementNS(SvgNamespace, "feBlend");
            blend.SetAttribute("in", "SourceGraphic");
            blend.SetAttribute("in2", "blur");
            blend.SetAttribute("mode", "normal");
            filter.AppendChild(blend);

            // -------------------------------------------------
            // Create a rectangle that references the filter
            // -------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 40;
            rect.Y.BaseVal.Value = 40;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#shadow)");
            svgRoot.AppendChild(rect);

            // Save the resulting SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
