// Task: Edit a linearGradient definition to transition from red to yellow and assign it as rectangle fill,
//       then save.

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
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // Create <defs> container and add it to the root
            // ------------------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // Define a linear gradient that goes from red to yellow
            // ------------------------------------------------------------
            SVGLinearGradientElement gradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            gradient.Id = "linear-gradient";
            gradient.X1.BaseVal.ValueAsString = "0%";
            gradient.Y1.BaseVal.ValueAsString = "0%";
            gradient.X2.BaseVal.ValueAsString = "100%";
            gradient.Y2.BaseVal.ValueAsString = "0%";
            defs.AppendChild(gradient);

            // First stop – red at 0%
            SVGStopElement stopRed = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stopRed.SetAttribute("offset", "0%");
            stopRed.SetAttribute("stop-color", "red");
            gradient.AppendChild(stopRed);

            // Second stop – yellow at 100%
            SVGStopElement stopYellow = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stopYellow.SetAttribute("offset", "100%");
            stopYellow.SetAttribute("stop-color", "yellow");
            gradient.AppendChild(stopYellow);

            // ------------------------------------------------------------
            // Create a rectangle and apply the gradient as its fill
            // ------------------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "url(#linear-gradient)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // Save the SVG document
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
