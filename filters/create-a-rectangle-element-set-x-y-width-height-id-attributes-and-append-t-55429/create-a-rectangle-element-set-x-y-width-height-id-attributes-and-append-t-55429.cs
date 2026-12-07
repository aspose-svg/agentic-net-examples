// Task: Create a rectangle element, set x, y, width, height, id attributes, and append to SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    // SVG namespace used for all element creation
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ---------- Create <defs> and a filter ----------
            // <defs> container
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter> element with required attributes
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // <feOffset> primitive
            Element feOffset = document.CreateElementNS(SvgNamespace, "feOffset");
            feOffset.SetAttribute("in", "SourceAlpha");
            feOffset.SetAttribute("dx", "5");
            feOffset.SetAttribute("dy", "5");
            feOffset.SetAttribute("result", "offset");
            filter.AppendChild(feOffset);

            // <feGaussianBlur> primitive
            Element feGaussianBlur = document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feGaussianBlur.SetAttribute("in", "offset");
            feGaussianBlur.SetAttribute("stdDeviation", "3");
            feGaussianBlur.SetAttribute("result", "blur");
            filter.AppendChild(feGaussianBlur);

            // <feBlend> primitive
            Element feBlend = document.CreateElementNS(SvgNamespace, "feBlend");
            feBlend.SetAttribute("in", "SourceGraphic");
            feBlend.SetAttribute("in2", "blur");
            feBlend.SetAttribute("mode", "normal");
            filter.AppendChild(feBlend);

            // ---------- Create a rectangle that uses the filter ----------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;      // x attribute
            rect.Y.BaseVal.Value = 50;      // y attribute
            rect.Width.BaseVal.Value = 100; // width attribute
            rect.Height.BaseVal.Value = 100; // height attribute
            rect.Id = "myRect";             // id attribute
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)"); // reference the filter
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
