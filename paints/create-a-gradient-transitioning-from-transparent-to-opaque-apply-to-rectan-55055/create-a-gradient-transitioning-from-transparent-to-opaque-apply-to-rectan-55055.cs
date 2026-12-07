// Task: Create a gradient transitioning from transparent to opaque, apply to rectangle fill, and save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // -------------------------------------------------
            // Define a linear gradient that goes from transparent to opaque
            // -------------------------------------------------
            // <defs> container
            SVGDefsElement defsElement = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgElement.AppendChild(defsElement);

            // <linearGradient id="grad1">
            SVGLinearGradientElement linearGradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.Id = "grad1";
            // Optional: set gradient direction (top to bottom)
            linearGradient.X1.BaseVal.Value = 0;
            linearGradient.Y1.BaseVal.Value = 0;
            linearGradient.X2.BaseVal.Value = 0;
            linearGradient.Y2.BaseVal.Value = 1;
            defsElement.AppendChild(linearGradient);

            // First stop – fully transparent (0%)
            SVGStopElement stopTransparent = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stopTransparent.SetAttribute("offset", "0%");
            // Using RGBA to encode transparency
            stopTransparent.SetAttribute("stop-color", "rgba(0,0,255,0)");
            linearGradient.AppendChild(stopTransparent);

            // Second stop – fully opaque (100%)
            SVGStopElement stopOpaque = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stopOpaque.SetAttribute("offset", "100%");
            stopOpaque.SetAttribute("stop-color", "rgba(0,0,255,1)");
            linearGradient.AppendChild(stopOpaque);

            // -------------------------------------------------
            // Create a rectangle and fill it with the gradient
            // -------------------------------------------------
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = 20;
            rectElement.Y.BaseVal.Value = 20;
            rectElement.Width.BaseVal.Value = 300;
            rectElement.Height.BaseVal.Value = 150;
            // Apply the gradient as fill
            rectElement.SetAttribute("fill", "url(#grad1)");
            svgElement.AppendChild(rectElement);

            // Save the SVG file
            string outputPath = "gradient-rect.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
