// Task: Create a new SVG document, add a <defs> element, and save to file; ensure a complete filter in defs
//       is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        string outputPath = "output.svg";

        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svgRoot = document.RootElement;

            // Create <defs> element
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create <filter> element with extended region
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "blurFilter";
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // Add <feGaussianBlur> primitive
            var feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.In1.BaseVal = "SourceGraphic";
            feBlur.StdDeviationX.BaseVal = 5;
            feBlur.StdDeviationY.BaseVal = 5;
            filter.AppendChild(feBlur);

            // Create an <image> element referencing a local raster file and apply the filter
            var image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";
            image.X.BaseVal.Value = 10;
            image.Y.BaseVal.Value = 10;
            image.Width.BaseVal.Value = 200;
            image.Height.BaseVal.Value = 150;
            image.SetAttribute("filter", "url(#blurFilter)");
            svgRoot.AppendChild(image);

            // Save the SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
