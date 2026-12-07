// Task: Load an SVG, apply radialGradient fill with stops HSLA 0,100%,50%,1 and #00FF00 to new circle, then
//       save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create or reuse a <defs> element
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // Create a radial gradient and add it to <defs>
            SVGRadialGradientElement radial = (SVGRadialGradientElement)document.CreateElementNS(SvgNamespace, "radialGradient");
            radial.Id = "MyRadialGradient";
            // Optional radius – set to 0.7 (same as documentation example)
            radial.R.BaseVal.ValueAsString = "0.7";
            defs.AppendChild(radial);

            // First stop: HSLA(0,100%,50%,1) at 0%
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "hsla(0,100%,50%,1)");
            radial.AppendChild(stop1);

            // Second stop: #00FF00 at 100%
            SVGStopElement stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "#00FF00");
            radial.AppendChild(stop2);

            // Create a new circle that uses the gradient as its fill
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 150;   // position X
            circle.Cy.BaseVal.Value = 150;   // position Y
            circle.R.BaseVal.Value = 80;     // radius
            circle.SetAttribute("fill", "url(#MyRadialGradient)");

            // Append the circle to the SVG root
            svgRoot.AppendChild(circle);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
