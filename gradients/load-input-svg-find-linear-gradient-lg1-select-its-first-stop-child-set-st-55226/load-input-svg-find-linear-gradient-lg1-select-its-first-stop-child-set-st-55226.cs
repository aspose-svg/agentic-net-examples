// Task: Load input.svg, find linear gradient lg1, select its first stop child, set stop-color to #FF5733,
//       and save edited.svg.

using System;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string svgNs = "http://www.w3.org/2000/svg";

        // ------------------------------------------------------------
        // Step 1: Create a minimal SVG containing a linear gradient
        //         with id="lg1" and a rectangle that uses it.
        // ------------------------------------------------------------
        using (SVGDocument doc = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = doc.RootElement;

            // <defs> container
            SVGDefsElement defs = (SVGDefsElement)doc.CreateElementNS(svgNs, "defs");
            svgRoot.AppendChild(defs);

            // <linearGradient id="lg1">
            SVGLinearGradientElement linearGrad = (SVGLinearGradientElement)doc.CreateElementNS(svgNs, "linearGradient");
            linearGrad.Id = "lg1";
            linearGrad.X1.BaseVal.ValueAsString = "0%";
            linearGrad.Y1.BaseVal.ValueAsString = "0%";
            linearGrad.X2.BaseVal.ValueAsString = "100%";
            linearGrad.Y2.BaseVal.ValueAsString = "0%";
            defs.AppendChild(linearGrad);

            // First stop (will be recolored later)
            SVGStopElement stop1 = (SVGStopElement)doc.CreateElementNS(svgNs, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "#000000");
            linearGrad.AppendChild(stop1);

            // Second stop
            SVGStopElement stop2 = (SVGStopElement)doc.CreateElementNS(svgNs, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "#FFFFFF");
            linearGrad.AppendChild(stop2);

            // Rectangle that uses the gradient
            SVGRectElement rect = (SVGRectElement)doc.CreateElementNS(svgNs, "rect");
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "url(#lg1)");
            svgRoot.AppendChild(rect);

            // Save the source file
            doc.Save("input.svg");
        }

        // ------------------------------------------------------------
        // Step 2: Load the SVG, locate the gradient, modify its first stop,
        //         and save the edited document.
        // ------------------------------------------------------------
        using (SVGDocument doc = new SVGDocument("input.svg"))
        {
            // Find the linearGradient element with id="lg1"
            Element gradient = doc.QuerySelector("linearGradient#lg1");
            if (gradient == null)
                throw new InvalidOperationException("Gradient 'lg1' was not found.");

            // Get the first <stop> child
            Element firstStop = (Element)gradient.QuerySelectorAll("stop").FirstOrDefault();
            if (firstStop == null)
                throw new InvalidOperationException("No <stop> elements found inside gradient 'lg1'.");

            // Set the new stop-color
            firstStop.SetAttribute("stop-color", "#FF5733");

            // Save the edited SVG
            doc.Save("edited.svg");
        }

        Console.WriteLine("Saved edited.svg");
    }
}
