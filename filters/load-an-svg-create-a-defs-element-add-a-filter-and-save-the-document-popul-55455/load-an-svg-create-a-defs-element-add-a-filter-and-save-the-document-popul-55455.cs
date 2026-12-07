// Task: Load an SVG, create a <defs> element, add a <filter>, and save the document; populate the filter
//       with feColorMatrix type saturate, values 0.5; ensure a complete filter in defs is referenced by a
//       visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // -----------------------------------------------------------------
            // 1. Create <defs> and add it to the root
            // -----------------------------------------------------------------
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(svgNs, "defs");
            svg.AppendChild(defs);

            // -----------------------------------------------------------------
            // 2. Create a <filter> with an id and add it to <defs>
            // -----------------------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(svgNs, "filter");
            filter.Id = "myfilter";
            defs.AppendChild(filter);

            // -----------------------------------------------------------------
            // 3. Create <feColorMatrix> (type=saturate, values=0.5) and add it to the filter
            // -----------------------------------------------------------------
            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(svgNs, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // -----------------------------------------------------------------
            // 4. Create a visible shape (a rectangle) and reference the filter
            // -----------------------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myfilter)");
            svg.AppendChild(rect);

            // -----------------------------------------------------------------
            // 5. Save the modified SVG
            // -----------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
