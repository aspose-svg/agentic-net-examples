// Task: Add an feGaussianBlur primitive with stdDeviation 2.5, set result 'blurSmall', and save SVG; ensure
//       a complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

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
            // Define the SVG namespace URI
            const string svgNs = "http://www.w3.org/2000/svg";

            // Set basic size for the root <svg> element
            document.RootElement.SetAttribute("width", "400");
            document.RootElement.SetAttribute("height", "300");

            // -------------------------------------------------
            // Create <defs> container
            // -------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(svgNs, "defs");
            document.RootElement.AppendChild(defs);

            // -------------------------------------------------
            // Create a <filter> element with an ID
            // -------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(svgNs, "filter");
            filter.Id = "blurFilter";
            // Optional: expand filter region to avoid clipping
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // -------------------------------------------------
            // Add <feGaussianBlur> primitive
            // -------------------------------------------------
            SVGFEGaussianBlurElement feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(svgNs, "feGaussianBlur");
            // Input source
            feBlur.In1.BaseVal = "SourceGraphic";
            // Name the result for later use (if needed)
            feBlur.Result.BaseVal = "blurSmall";
            // Set standard deviation (both axes)
            feBlur.SetStdDeviation(2.5f, 2.5f);
            filter.AppendChild(feBlur);

            // -------------------------------------------------
            // Create a visible shape that uses the filter
            // -------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.SetAttribute("x", "50");
            rect.SetAttribute("y", "100");
            rect.SetAttribute("width", "300");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "steelblue");
            // Reference the filter defined above
            rect.SetAttribute("filter", "url(#blurFilter)");
            document.RootElement.AppendChild(rect);

            // Save the SVG document
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
