// Task: Add an SVGFEGaussianBlurElement to the filter, set stdDeviation to 5, and save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path for the output SVG file
        string outputPath = "output.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Set basic size on the root <svg> element
            SVGSVGElement root = document.RootElement;
            root.SetAttribute("width", "200");
            root.SetAttribute("height", "200");
            root.SetAttribute("xmlns", "http://www.w3.org/2000/svg");

            // ---------- Create <defs> ----------
            Element defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            root.AppendChild(defs);

            // ---------- Create <filter> ----------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.Id = "blurFilter";

            // Extend the filter region to avoid clipping
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");

            defs.AppendChild(filter);

            // ---------- Add <feGaussianBlur> ----------
            SVGFEGaussianBlurElement feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feGaussianBlur");
            feBlur.In1.BaseVal = "SourceGraphic";
            feBlur.SetStdDeviation(5, 5);
            filter.AppendChild(feBlur);

            // ---------- Create a visible shape that uses the filter ----------
            Element rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "160");
            rect.SetAttribute("height", "160");
            rect.SetAttribute("fill", "red");
            rect.SetAttribute("filter", "url(#blurFilter)");
            root.AppendChild(rect);

            // Save the SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
