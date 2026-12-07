// Task: Chain feColorMatrix type saturate and values 0.5 after 'blurSmall' result, then save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        using (var document = new SVGDocument())
        {
            // Set basic canvas size.
            document.RootElement.SetAttribute("width", "400");
            document.RootElement.SetAttribute("height", "300");
            document.RootElement.SetAttribute("xmlns", "http://www.w3.org/2000/svg");

            // ---------- Create <defs> and the filter chain ----------
            // <defs>
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            document.RootElement.AppendChild(defs);

            // <filter id="blurSaturateFilter">
            var filter = document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.SetAttribute("id", "blurSaturateFilter");
            defs.AppendChild(filter);

            // <feGaussianBlur in="SourceGraphic" result="blurResult" stdDeviation="2 2"/>
            var blur = (SVGFEGaussianBlurElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feGaussianBlur");
            blur.In1.BaseVal = "SourceGraphic";
            blur.Result.BaseVal = "blurResult";
            blur.SetStdDeviation(2, 2);
            filter.AppendChild(blur);

            // <feColorMatrix in="blurResult" type="saturate" values="0.5"/>
            var colorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feColorMatrix");
            colorMatrix.In1.BaseVal = "blurResult";
            colorMatrix.SetAttribute("type", "saturate");
            colorMatrix.SetAttribute("values", "0.5");
            filter.AppendChild(colorMatrix);

            // ---------- Add a visible shape that uses the filter ----------
            // <rect x="20" y="20" width="200" height="100" fill="orange" filter="url(#blurSaturateFilter)"/>
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#blurSaturateFilter)");
            document.RootElement.AppendChild(rect);

            // Save the resulting SVG.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
