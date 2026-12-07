// Task: Apply the final filter to a group of shapes and save the resulting SVG; ensure a complete filter in
//       defs is referenced by a visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG that contains shapes (input.svg)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // 1. Create <defs> and a complete filter definition
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="finalFilter">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "finalFilter";
            // Set filter region (optional but typical)
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // <feGaussianBlur in="SourceGraphic" stdDeviation="5"/>
            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.SetAttribute("stdDeviation", "5");
            filter.AppendChild(blur);

            // ------------------------------------------------------------
            // 2. Create a group of shapes and apply the filter to the group
            // ------------------------------------------------------------
            SVGGElement shapeGroup = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            // Apply the filter to the whole group
            shapeGroup.SetAttribute("filter", "url(#finalFilter)");

            // Example shape 1: red rectangle
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "#ff0000");
            shapeGroup.AppendChild(rect);

            // Example shape 2: blue circle
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 200;
            circle.Cy.BaseVal.Value = 200;
            circle.R.BaseVal.Value = 50;
            circle.SetAttribute("fill", "#0000ff");
            shapeGroup.AppendChild(circle);

            // Add the group to the SVG root
            svgRoot.AppendChild(shapeGroup);

            // ------------------------------------------------------------
            // 3. Add a locally sourced image that also references the filter
            // ------------------------------------------------------------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";               // local raster image
            image.X.BaseVal.Value = 0;
            image.Y.BaseVal.Value = 0;
            image.Width.BaseVal.Value = 96;
            image.Height.BaseVal.Value = 64;
            image.SetAttribute("filter", "url(#finalFilter)");
            svgRoot.AppendChild(image);

            // ------------------------------------------------------------
            // 4. Save the resulting SVG
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
