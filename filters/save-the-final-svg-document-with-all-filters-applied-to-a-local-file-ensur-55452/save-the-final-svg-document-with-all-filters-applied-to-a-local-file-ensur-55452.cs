// Task: Save the final SVG document with all filters applied to a local file; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Output file name
        const string outputPath = "output.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement root = document.RootElement;

            // -----------------------------------------------------------------
            // 1. Create <defs> container
            // -----------------------------------------------------------------
            Element defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            root.AppendChild(defs);

            // -----------------------------------------------------------------
            // 2. Define a filter (Gaussian blur)
            // -----------------------------------------------------------------
            // <filter id="blurFilter" x="-20%" y="-20%" width="140%" height="140%">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.Id = "blurFilter";
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // <feGaussianBlur in="SourceGraphic" stdDeviation="5 5" />
            SVGFEGaussianBlurElement feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feGaussianBlur");
            feBlur.In1.BaseVal = "SourceGraphic";
            feBlur.StdDeviationX.BaseVal = 5;
            feBlur.StdDeviationY.BaseVal = 5;
            filter.AppendChild(feBlur);

            // -----------------------------------------------------------------
            // 3. Add a visible shape that references the filter
            // -----------------------------------------------------------------
            // <rect x="20" y="20" width="200" height="100" fill="orange" filter="url(#blurFilter)" />
            Element rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#blurFilter)");
            root.AppendChild(rect);

            // -----------------------------------------------------------------
            // 4. Save the SVG document
            // -----------------------------------------------------------------
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
