// Task: Load an SVG, define a filter inside <defs>, reference it from an <image> element, and save; populate
//       the filter with feColorMatrix type saturate, values 0.5; ensure a complete filter in defs is
//       referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;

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
            var svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // Create an <image> element that will use the filter
            // ------------------------------------------------------------
            var image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";                     // local raster image
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.Value = 200;                     // 200 px height
            image.Width.BaseVal.Value = 200;                      // 200 px width
            image.X.BaseVal.Value = 10;                           // position x
            image.Y.BaseVal.Value = 10;                           // position y
            image.SetAttribute("filter", "url(#saturationHalf)"); // reference the filter
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // Create a <defs> element (if the source SVG already has one,
            // adding another is still valid)
            // ------------------------------------------------------------
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // Define the filter inside <defs>
            // ------------------------------------------------------------
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "saturationHalf";
            defs.AppendChild(filter);

            // ------------------------------------------------------------
            // Add <feColorMatrix> primitive (saturate = 0.5)
            // ------------------------------------------------------------
            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // Save the modified SVG
            // ------------------------------------------------------------
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
