// Task: Load an SVG, create feComponentTransfer with feFuncB type linear, slope 1 and intercept 0.1, apply
//       it to a logo, and save SVG; ensure a complete filter in defs is referenced by a visible shape or a
//       locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create <defs> element and add it to the root
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create <filter> element with an id
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "logoFilter";
            defs.AppendChild(filter);

            // Create <feComponentTransfer> element inside the filter
            SVGFEComponentTransferElement componentTransfer = (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(componentTransfer);

            // Create <feFuncB> element with linear type, slope 1 and intercept 0.1
            SVGFEFuncBElement funcB = (SVGFEFuncBElement)document.CreateElementNS(SvgNamespace, "feFuncB");
            funcB.SetAttribute("type", "linear");
            funcB.SetAttribute("slope", "1");
            funcB.SetAttribute("intercept", "0.1");
            componentTransfer.AppendChild(funcB);

            // Create an <image> element that references a local raster image and apply the filter
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";               // local image file
            image.X.BaseVal.Value = 0;                      // position
            image.Y.BaseVal.Value = 0;
            image.Width.BaseVal.Value = 200;                // arbitrary size
            image.Height.BaseVal.Value = 100;
            image.SetAttribute("filter", "url(#logoFilter)");
            svgRoot.AppendChild(image);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine("Saved output.svg");
        }
    }
}
