// Task: Load an SVG, build a filter containing <feColorMatrix type="hueRotate"> and apply it to an image,
//       then save; use feColorMatrix type hueRotate and values 45; ensure a complete filter in defs is
//       referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Namespace for SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Ensure a <defs> element exists
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a <filter> element with an id
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "hueRotate45";
            defs.AppendChild(filter);

            // Create <feColorMatrix> primitive for hue rotation (45 degrees)
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "45");
            filter.AppendChild(feColorMatrix);

            // Add an <image> element that references a local raster image and applies the filter
            var image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.SetAttribute("href", "image.png");          // local image file
            image.SetAttribute("x", "10");
            image.SetAttribute("y", "10");
            image.SetAttribute("width", "200");
            image.SetAttribute("height", "150");
            image.SetAttribute("filter", "url(#hueRotate45)");
            svgRoot.AppendChild(image);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
