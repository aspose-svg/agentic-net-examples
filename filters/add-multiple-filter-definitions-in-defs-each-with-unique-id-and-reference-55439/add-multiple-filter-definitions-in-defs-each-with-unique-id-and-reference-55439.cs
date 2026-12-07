// Task: Add multiple filter definitions in <defs>, each with unique id, and reference them on different
//       elements; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        string outputPath = "output.svg";

        using (SVGDocument document = new SVGDocument())
        {
            // 1. Create <defs> container
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            document.RootElement.AppendChild(defs);

            // 2. First filter: Gaussian blur
            SVGFilterElement blurFilter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            blurFilter.Id = "blurFilter";
            blurFilter.SetAttribute("x", "-20%");
            blurFilter.SetAttribute("y", "-20%");
            blurFilter.SetAttribute("width", "140%");
            blurFilter.SetAttribute("height", "140%");
            defs.AppendChild(blurFilter);

            var feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.In1.BaseVal = "SourceGraphic";
            feBlur.SetStdDeviation(4, 4);
            blurFilter.AppendChild(feBlur);

            // 3. Second filter: hue rotation
            SVGFilterElement hueFilter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            hueFilter.Id = "hueFilter";
            hueFilter.SetAttribute("x", "-20%");
            hueFilter.SetAttribute("y", "-20%");
            hueFilter.SetAttribute("width", "140%");
            hueFilter.SetAttribute("height", "140%");
            defs.AppendChild(hueFilter);

            var feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "150");
            hueFilter.AppendChild(feColorMatrix);

            // 4. Rectangle using blur filter
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "120");
            rect.SetAttribute("height", "80");
            rect.SetAttribute("fill", "#ffa500");
            rect.SetAttribute("filter", "url(#blurFilter)");
            document.RootElement.AppendChild(rect);

            // 5. Image using hue rotation filter
            Element image = document.CreateElementNS(SvgNamespace, "image");
            image.SetAttribute("href", "image.png");
            image.SetAttribute("x", "160");
            image.SetAttribute("y", "20");
            image.SetAttribute("width", "96");
            image.SetAttribute("height", "64");
            image.SetAttribute("filter", "url(#hueFilter)");
            document.RootElement.AppendChild(image);

            // 6. Save the SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
