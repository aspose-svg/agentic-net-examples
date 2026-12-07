// Task: Set filter's y attribute to -10% to prevent top clipping, apply to line, and save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Adjust the filter's region and coordinate system to avoid clipping
            // ------------------------------------------------------------
            SVGFilterElement filter = svgRoot.QuerySelector("filter#blurFilter1") as SVGFilterElement;
            if (filter == null)
                throw new InvalidOperationException("Filter with id 'blurFilter1' not found.");

            // Use userSpaceOnUse so the region is based on absolute coordinates
            filter.SetAttribute("filterUnits", "userSpaceOnUse");
            // Expand the filter region beyond the line bounds
            filter.SetAttribute("x", "-10%");
            filter.SetAttribute("y", "-10%");
            filter.SetAttribute("width", "120%");
            filter.SetAttribute("height", "120%");

            // ------------------------------------------------------------
            // 2. Apply the filter to an existing line element (line1)
            // ------------------------------------------------------------
            SVGLineElement line = svgRoot.QuerySelector("line#line1") as SVGLineElement;
            if (line == null)
                throw new InvalidOperationException("Line with id 'line1' not found.");

            line.SetAttribute("filter", "url(#blurFilter1)");

            // ------------------------------------------------------------
            // 3. Ensure the filter is referenced by a visible shape.
            //    Add a local image element that also uses the same filter.
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";

            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.Value = 100;
            image.Height.BaseVal.Value = 100;
            image.X.BaseVal.Value = 20;
            image.Y.BaseVal.Value = 20;

            image.SetAttribute("filter", "url(#blurFilter1)");
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // 4. Save the modified SVG
            // ------------------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
