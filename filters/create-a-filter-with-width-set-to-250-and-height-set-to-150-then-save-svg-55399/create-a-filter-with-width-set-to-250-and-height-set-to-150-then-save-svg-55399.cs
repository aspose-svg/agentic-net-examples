// Task: Create a filter with width set to 250% and height set to 150%, then save SVG; ensure a complete
//       filter in defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Output file name
        const string outputFile = "filter-demo.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> container
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // 2. Create a <filter> with custom width/height
            // ------------------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("width", "250%");   // 250% width
            filter.SetAttribute("height", "150%");  // 150% height
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // 3. Add a simple primitive (Gaussian blur) so the filter is complete
            // ------------------------------------------------------------
            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.StdDeviationX.BaseVal = 2;
            blur.StdDeviationY.BaseVal = 2;
            filter.AppendChild(blur);

            // ------------------------------------------------------------
            // 4. Create a visible element that references the filter.
            //    Here we use a local raster image (image.png) already present.
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";               // local image file
            image.X.BaseVal.Value = 20;
            image.Y.BaseVal.Value = 20;
            image.Width.BaseVal.Value = 200;
            image.Height.BaseVal.Value = 150;
            image.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // 5. Save the SVG document
            // ------------------------------------------------------------
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
