// Task: Define a three‑stop linear gradient, assign it to rectangle fill, and generate SVG document.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // <defs> container for reusable definitions
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // Define a three‑stop linear gradient
            SVGLinearGradientElement gradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            gradient.Id = "myGradient";
            gradient.X1.BaseVal.ValueAsString = "0%";
            gradient.Y1.BaseVal.ValueAsString = "0%";
            gradient.X2.BaseVal.ValueAsString = "100%";
            gradient.Y2.BaseVal.ValueAsString = "0%";
            defs.AppendChild(gradient);

            // First stop (red at 0%)
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            gradient.AppendChild(stop1);

            // Second stop (green at 50%)
            SVGStopElement stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "50%");
            stop2.SetAttribute("stop-color", "green");
            gradient.AppendChild(stop2);

            // Third stop (blue at 100%)
            SVGStopElement stop3 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop3.SetAttribute("offset", "100%");
            stop3.SetAttribute("stop-color", "blue");
            gradient.AppendChild(stop3);

            // Rectangle that uses the gradient as its fill
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "url(#myGradient)");
            svg.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
