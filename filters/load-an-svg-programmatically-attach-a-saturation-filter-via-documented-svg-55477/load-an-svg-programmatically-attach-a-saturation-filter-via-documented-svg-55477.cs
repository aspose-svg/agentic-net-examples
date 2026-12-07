// Task: Load an SVG, programmatically attach a saturation filter via documented SVG filter element types to
//       a background rectangle, and save; use feColorMatrix type saturate and values 0.5; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the source SVG file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Ensure a <defs> element exists
            // ------------------------------------------------------------
            SVGDefsElement defs = svgRoot.QuerySelector("defs") as SVGDefsElement;
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                svgRoot.AppendChild(defs);
            }

            // ------------------------------------------------------------
            // 2. Create the <filter> element with a saturation primitive
            // ------------------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "saturation";
            defs.AppendChild(filter);

            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 3. Attach the filter to the background rectangle
            // ------------------------------------------------------------
            // The original file contains a rectangle with id="background".
            // If it exists, apply the filter to it; otherwise create a new one.
            SVGRectElement backgroundRect = svgRoot.QuerySelector("rect#background") as SVGRectElement;
            if (backgroundRect == null)
            {
                backgroundRect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
                backgroundRect.X.BaseVal.Value = 0;
                backgroundRect.Y.BaseVal.Value = 0;
                backgroundRect.Width.BaseVal.Value = 400;   // fallback canvas size
                backgroundRect.Height.BaseVal.Value = 300;
                backgroundRect.SetAttribute("fill", "#ffffff");
                // Insert as the first child so it stays behind other content
                svgRoot.InsertBefore(backgroundRect, svgRoot.FirstChild);
            }

            backgroundRect.SetAttribute("filter", "url(#saturation)");

            // ------------------------------------------------------------
            // 4. Save the modified SVG
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
        }
    }
}
