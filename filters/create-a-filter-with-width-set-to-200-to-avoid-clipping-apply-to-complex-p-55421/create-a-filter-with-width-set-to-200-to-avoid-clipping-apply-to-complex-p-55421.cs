// Task: Create a filter with width set to 200% to avoid clipping, apply to complex path, then save SVG;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // ---------- Defs ----------
            // <defs> container
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // ---------- ClipPath ----------
            // Create a <clipPath> element
            SVGClipPathElement clipPath = (SVGClipPathElement)document.CreateElementNS(SvgNamespace, "clipPath");
            clipPath.Id = "myClip";

            // Define the clipping region (a rectangle)
            SVGRectElement clipRect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            clipRect.SetAttribute("x", "0");
            clipRect.SetAttribute("y", "0");
            clipRect.SetAttribute("width", "400");
            clipRect.SetAttribute("height", "300");
            clipPath.AppendChild(clipRect);

            // Add clipPath to <defs>
            defs.AppendChild(clipPath);

            // ---------- Filter ----------
            // <filter> with width set to 200% to avoid clipping
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("width", "200%");

            // Add a simple primitive (feColorMatrix) so the filter is not empty
            SVGFEColorMatrixElement feColor = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColor.In1.BaseVal = "SourceGraphic";
            feColor.SetAttribute("type", "matrix");
            feColor.SetAttribute("values", "1 0 0 0 0 0 1 0 0 0 0 0 1 0 0 0 0 0 1 0");
            filter.AppendChild(feColor);

            // Append filter to <defs>
            defs.AppendChild(filter);

            // ---------- Complex path ----------
            // Create a <path> element with some curve data
            SVGPathElement path = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            path.SetAttribute("d", "M50 150 C150 0 250 300 350 150");
            path.SetAttribute("stroke", "blue");
            path.SetAttribute("stroke-width", "2");
            path.SetAttribute("fill", "none");
            // Reference the filter and clipPath defined above
            path.SetAttribute("filter", "url(#myFilter)");
            path.SetAttribute("clip-path", "url(#myClip)");
            svg.AppendChild(path);

            // Save the resulting SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
