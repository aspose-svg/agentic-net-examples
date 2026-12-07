// Task: Insert a filter definition into an SVG, apply it to an element, then save the edited SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svgRoot = document.RootElement;

            // Create <defs> container
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Define a blur filter
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "blurFilter";
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // Add Gaussian blur primitive
            SVGFEGaussianBlurElement feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.In1.BaseVal = "SourceGraphic";
            feBlur.StdDeviationX.BaseVal = 4;
            feBlur.StdDeviationY.BaseVal = 4;
            filter.AppendChild(feBlur);

            // Create a rectangle and apply the filter
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "#ff0000");
            rect.SetAttribute("filter", "url(#blurFilter)");
            svgRoot.AppendChild(rect);

            // Save the SVG document
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
