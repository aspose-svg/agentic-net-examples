// Task: Create a polygon element, apply the combined filter, and save the output SVG; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

// Program.cs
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
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> container for definitions (filters, etc.)
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Build a combined filter (Gaussian blur + hue rotation)
            // ------------------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "combined";
            // Set filter region (optional)
            filter.X.BaseVal.Value = -20;
            filter.Y.BaseVal.Value = -20;
            filter.Width.BaseVal.Value = 140;
            filter.Height.BaseVal.Value = 140;
            defs.AppendChild(filter);

            // 2a. feGaussianBlur primitive
            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.StdDeviationX.BaseVal = 3;
            blur.StdDeviationY.BaseVal = 3;
            blur.Result.BaseVal = "blurResult"; // name the output of the blur
            filter.AppendChild(blur);

            // 2b. feColorMatrix primitive (hue rotation) that uses the blur result
            SVGFEColorMatrixElement hueRotate = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            hueRotate.In1.BaseVal = "blurResult"; // take the blurred graphic as input
            hueRotate.SetAttribute("type", "hueRotate");
            hueRotate.SetAttribute("values", "90"); // rotate hue by 90 degrees
            filter.AppendChild(hueRotate);

            // ------------------------------------------------------------
            // 3. Create a polygon that uses the combined filter
            // ------------------------------------------------------------
            SVGPolygonElement polygon = (SVGPolygonElement)document.CreateElementNS(SvgNamespace, "polygon");
            polygon.SetAttribute("points", "50,150 150,150 100,50");
            polygon.SetAttribute("fill", "orange");
            polygon.SetAttribute("stroke", "black");
            polygon.SetAttribute("stroke-width", "2");
            polygon.SetAttribute("filter", "url(#combined)");
            svgRoot.AppendChild(polygon);

            // ------------------------------------------------------------
            // 4. Save the SVG document
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
