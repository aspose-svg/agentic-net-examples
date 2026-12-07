// Task: Load an SVG, define a <defs> filter with id="myFilter", reference it from multiple elements, and
//       save; populate the filter with feColorMatrix type saturate, values 0.5; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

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

            // ------------------------------------------------------------
            // 1. Create <defs> and <filter> with a feColorMatrix primitive
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";                     // <filter id="myFilter">
            defs.AppendChild(filter);

            // <feColorMatrix type="saturate" values="0.5" in="SourceGraphic" />
            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(feColorMatrix);

            // ------------------------------------------------------------
            // 2. Reference the filter from multiple elements
            // ------------------------------------------------------------

            // a) Existing rectangle (if present) – set filter attribute
            //    For demonstration we create a new rectangle.
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 80;
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // b) Existing circle – create a new circle and apply the filter
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 200;
            circle.Cy.BaseVal.Value = 60;
            circle.R.BaseVal.Value = 40;
            circle.SetAttribute("fill", "green");
            circle.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(circle);

            // c) Local raster image – apply the same filter
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png"; // local image file
            image.X.BaseVal.Value = 300;
            image.Y.BaseVal.Value = 10;
            image.Width.BaseVal.Value = 96;
            image.Height.BaseVal.Value = 64;
            image.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // 3. Save the modified SVG
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
