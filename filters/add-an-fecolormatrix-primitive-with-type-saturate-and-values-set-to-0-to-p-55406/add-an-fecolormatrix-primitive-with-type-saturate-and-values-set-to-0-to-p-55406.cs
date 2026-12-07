// Task: Add an feColorMatrix primitive with type saturate and values set to 0 to produce grayscale, then
//       save SVG; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -------------------------------------------------
            // 1. Create <defs> container
            // -------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // -------------------------------------------------
            // 2. Create a <filter> element with an id
            // -------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "grayscale";
            defs.AppendChild(filter);

            // -------------------------------------------------
            // 3. Add <feColorMatrix> primitive (saturate = 0)
            // -------------------------------------------------
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0");
            filter.AppendChild(feColorMatrix);

            // -------------------------------------------------
            // 4. Create a visible shape (rectangle) that uses the filter
            // -------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "orange");
            // Reference the filter defined above
            rect.SetAttribute("filter", "url(#grayscale)");
            svgRoot.AppendChild(rect);

            // -------------------------------------------------
            // 5. Save the SVG document
            // -------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
