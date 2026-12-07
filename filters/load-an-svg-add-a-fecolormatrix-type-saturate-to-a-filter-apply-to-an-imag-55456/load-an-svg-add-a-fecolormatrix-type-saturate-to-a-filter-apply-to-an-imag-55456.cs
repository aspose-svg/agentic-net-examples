// Task: Load an SVG, add a <feColorMatrix type="saturate"> to a filter, apply to an image, and save; use
//       feColorMatrix type saturate and values 0.5; ensure a complete filter in defs is referenced by a
//       visible shape or a locally sourced image, then save the SVG.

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
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // Create <defs> (or reuse existing one) and add a new filter
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="saturateFilter">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "saturateFilter";
            defs.AppendChild(filter);

            // <feColorMatrix type="saturate" values="0.5" in="SourceGraphic">
            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // Add an <image> element that uses the filter
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";               // local raster image
            image.X.BaseVal.Value = 0;
            image.Y.BaseVal.Value = 0;

            // Set width/height in pixels
            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.Value = 200;
            image.Height.BaseVal.Value = 200;

            // Apply the filter
            image.SetAttribute("filter", "url(#saturateFilter)");

            // Add the image to the SVG root
            svgRoot.AppendChild(image);

            // Save the modified SVG
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
