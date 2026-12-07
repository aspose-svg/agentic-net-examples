// Task: Add an feColorMatrix primitive with type saturate and values 0.3 to reduce colors, then save SVG;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ---------- Create <defs> ----------
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            svgRoot.AppendChild(defs);

            // ---------- Create <filter> ----------
            var filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.Id = "saturateFilter";               // give the filter an id
            defs.AppendChild(filter);

            // ---------- Create <feColorMatrix> ----------
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic"; // input source
            feColorMatrix.SetAttribute("type", "saturate"); // saturate operation
            feColorMatrix.SetAttribute("values", "0.3");    // reduce saturation to 30%
            filter.AppendChild(feColorMatrix);

            // ---------- Create a visible shape that uses the filter ----------
            var rect = (SVGRectElement)document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 150;
            rect.SetAttribute("fill", "orange");                     // original fill
            rect.SetAttribute("filter", "url(#saturateFilter)");    // apply the filter
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
