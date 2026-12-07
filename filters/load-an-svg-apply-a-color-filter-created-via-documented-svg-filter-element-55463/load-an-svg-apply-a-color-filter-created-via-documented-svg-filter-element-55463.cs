// Task: Load an SVG, apply a color filter created via documented SVG filter element types to a bitmap image,
//       and save; use feColorMatrix type saturate and values 0.5; ensure a complete filter in defs is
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

        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // Create <defs> and the filter definition with feColorMatrix
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="saturateHalf">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "saturateHalf";
            defs.AppendChild(filter);

            // <feColorMatrix type="saturate" values="0.5" in="SourceGraphic">
            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // Add a bitmap image and reference the filter
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            // Local bitmap file (image.png) placed in the working directory
            image.Href.BaseVal = "image.png";

            // Set image size (200x200 px) and position (0,0)
            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.Value = 200;
            image.Height.BaseVal.Value = 200;
            image.X.BaseVal.Value = 0;
            image.Y.BaseVal.Value = 0;

            // Apply the filter defined above
            image.SetAttribute("filter", "url(#saturateHalf)");

            // Add the image to the SVG document
            svgRoot.AppendChild(image);

            // Save the modified SVG
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
