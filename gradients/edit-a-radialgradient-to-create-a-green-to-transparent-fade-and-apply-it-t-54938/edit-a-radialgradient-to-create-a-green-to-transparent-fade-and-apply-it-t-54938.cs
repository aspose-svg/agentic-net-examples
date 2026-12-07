// Task: Edit a radialGradient to create a green-to-transparent fade and apply it to ellipse stroke, then
//       save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -------------------------------------------------
            // Create <defs> container for definitions
            // -------------------------------------------------
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // -------------------------------------------------
            // Create a radial gradient that fades from green to transparent
            // -------------------------------------------------
            SVGRadialGradientElement radialGrad = (SVGRadialGradientElement)document.CreateElementNS(SvgNamespace, "radialGradient");
            radialGrad.Id = "GreenFade";
            // Optional radius – set to 0.7 (70% of the bounding box)
            radialGrad.R.BaseVal.ValueAsString = "0.7";
            defs.AppendChild(radialGrad);

            // First stop – solid green at the centre
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "green");
            radialGrad.AppendChild(stop1);

            // Second stop – fully transparent at the edge
            SVGStopElement stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "green");
            stop2.SetAttribute("stop-opacity", "0");
            radialGrad.AppendChild(stop2);

            // -------------------------------------------------
            // Create an ellipse and apply the gradient to its stroke
            // -------------------------------------------------
            SVGEllipseElement ellipse = (SVGEllipseElement)document.CreateElementNS(SvgNamespace, "ellipse");
            ellipse.Cx.BaseVal.Value = 150;   // centre X
            ellipse.Cy.BaseVal.Value = 100;   // centre Y
            ellipse.Rx.BaseVal.Value = 80;    // radius X
            ellipse.Ry.BaseVal.Value = 50;    // radius Y
            ellipse.SetAttribute("fill", "none");                     // no fill
            ellipse.SetAttribute("stroke", "url(#GreenFade)");        // use gradient for stroke
            ellipse.SetAttribute("stroke-width", "4");                // visible stroke width
            svgRoot.AppendChild(ellipse);

            // Save the SVG document
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
