// Task: Apply a linear gradient to a polyline stroke while keeping its fill solid, then save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the source SVG.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Ensure a <defs> element exists.
            var defs = document.QuerySelector("defs") as SVGDefsElement;
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // Build a linear gradient (red → blue).
            var linearGradient = (SVGLinearGradientElement)document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "grad1");
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            var stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            linearGradient.AppendChild(stop1);

            var stop2 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");
            linearGradient.AppendChild(stop2);

            defs.AppendChild(linearGradient);

            // Locate the first <polyline> element.
            var polyline = document.QuerySelector("polyline") as SVGPolylineElement;
            if (polyline == null)
                throw new InvalidOperationException("No <polyline> element found in the SVG.");

            // Apply the gradient to the stroke and set a solid fill via inline style.
            polyline.Style.SetProperty("stroke", "url(#grad1)", string.Empty);
            polyline.Style.SetProperty("stroke-width", "4", string.Empty);
            polyline.Style.SetProperty("fill", "green", string.Empty);

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
