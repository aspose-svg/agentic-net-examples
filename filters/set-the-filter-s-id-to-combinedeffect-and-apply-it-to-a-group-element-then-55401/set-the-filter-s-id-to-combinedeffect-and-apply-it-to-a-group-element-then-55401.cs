// Task: Set the filter's id to 'combinedEffect' and apply it to a group element, then save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // ---------- Defs and filter ----------
            // <defs> container
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // <filter id="combinedEffect"> with a simple blur primitive
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "combinedEffect";
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // <feGaussianBlur in="SourceGraphic" stdDeviation="4 4"/>
            SVGFEGaussianBlurElement blur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.StdDeviationX.BaseVal = 4;
            blur.StdDeviationY.BaseVal = 4;
            filter.AppendChild(blur);

            // ---------- Group with filter applied ----------
            SVGGElement group = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            // Apply the filter to the group
            group.SetAttribute("filter", "url(#combinedEffect)");
            svg.AppendChild(group);

            // A visible rectangle inside the group
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "orange");
            group.AppendChild(rect);

            // ---------- Image referencing the same filter ----------
            SVGImageElement image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";               // local raster image
            image.X.BaseVal.Value = 250;
            image.Y.BaseVal.Value = 10;
            image.Width.BaseVal.Value = 96;
            image.Height.BaseVal.Value = 64;
            image.SetAttribute("filter", "url(#combinedEffect)");
            svg.AppendChild(image);

            // Save the resulting SVG
            document.Save("combinedEffect.svg");
            Console.WriteLine("Saved combinedEffect.svg");
        }
    }
}
