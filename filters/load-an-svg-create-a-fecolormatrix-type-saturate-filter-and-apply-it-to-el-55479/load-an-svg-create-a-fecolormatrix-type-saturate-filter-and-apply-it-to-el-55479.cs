// Task: Load an SVG, create a <feColorMatrix type="saturate"> filter and apply it to elements via one
//       reference, then save; use feColorMatrix type saturate and values 0.5; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Locate an existing <defs> element or create a new one
            // ------------------------------------------------------------
            SVGDefsElement defs = null;
            var existingDefs = svgRoot.GetElementsByTagName("defs");
            foreach (var node in existingDefs)
            {
                if (node is SVGDefsElement d)
                {
                    defs = d;
                    break;
                }
            }
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                svgRoot.AppendChild(defs);
            }

            // ------------------------------------------------------------
            // 2. Create the filter with a saturate feColorMatrix
            //    using the builder API to set filterUnits="userSpaceOnUse"
            // ------------------------------------------------------------
            var filterBuilder = new SVGFilterElementBuilder();
            filterBuilder.FilterUnits(CoordinateUnits.UserSpaceOnUse);
            filterBuilder.Id("saturateHalf");
            filterBuilder.Attribute("x", "-20%");
            filterBuilder.Attribute("y", "-20%");
            filterBuilder.Attribute("width", "140%");
            filterBuilder.Attribute("height", "140%");

            SVGFilterElement filter = (SVGFilterElement)filterBuilder.Build(document);
            defs.AppendChild(filter);

            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 3. Create an <image> element that uses the filter
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";
            image.X.BaseVal.Value = 10f;
            image.Y.BaseVal.Value = 10f;
            image.Width.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Height.BaseVal.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_PX);
            image.Width.BaseVal.Value = 200f;
            image.Height.BaseVal.Value = 150f;
            image.SetAttribute("filter", "url(#saturateHalf)");
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // 4. Apply the same filter to all elements with class "shape"
            // ------------------------------------------------------------
            var shapeNodes = document.QuerySelectorAll(".shape");
            foreach (var node in shapeNodes)
            {
                if (node is Element element)
                {
                    element.SetAttribute("filter", "url(#saturateHalf)");
                }
            }

            // ------------------------------------------------------------
            // 5. Save the modified SVG
            // ------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
