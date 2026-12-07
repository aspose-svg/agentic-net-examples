// Task: Set feColorMatrix result attribute to 'colorOut' and reference it in subsequent filter primitive,
//       then save SVG; ensure a complete filter in defs is referenced by a visible shape or a locally
//       sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svgRoot = document.RootElement;

            // ---------- defs ----------
            // <defs> container for definitions.
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ---------- filter ----------
            // <filter id="myFilter">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            // ---------- feColorMatrix ----------
            // <feColorMatrix in="SourceGraphic" type="hueRotate" values="150" result="colorOut"/>
            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "150");
            feColorMatrix.SetAttribute("result", "colorOut");
            filter.AppendChild(feColorMatrix);

            // ---------- feGaussianBlur ----------
            // <feGaussianBlur in="colorOut" stdDeviation="2"/>
            SVGFEGaussianBlurElement feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.In1.BaseVal = "colorOut";
            feBlur.SetAttribute("stdDeviation", "2");
            filter.AppendChild(feBlur);

            // ---------- visible shape ----------
            // <rect x="20" y="20" width="200" height="100" fill="orange" filter="url(#myFilter)"/>
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // Save the SVG file.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
