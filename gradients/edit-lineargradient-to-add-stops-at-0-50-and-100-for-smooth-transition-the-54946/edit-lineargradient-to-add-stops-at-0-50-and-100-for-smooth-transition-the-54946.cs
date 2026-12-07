// Task: Edit linearGradient to add stops at 0%, 50% and 100% for smooth transition, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Add a <defs> container to the root <svg>
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            document.RootElement.AppendChild(defs);

            // Create a <linearGradient> element with an id and vector attributes
            Element linearGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "myGradient");
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            // First stop at 0%
            Element stop0 = document.CreateElementNS(SvgNamespace, "stop");
            stop0.SetAttribute("offset", "0%");
            stop0.SetAttribute("stop-color", "red");

            // Middle stop at 50%
            Element stop50 = document.CreateElementNS(SvgNamespace, "stop");
            stop50.SetAttribute("offset", "50%");
            stop50.SetAttribute("stop-color", "green");

            // Last stop at 100%
            Element stop100 = document.CreateElementNS(SvgNamespace, "stop");
            stop100.SetAttribute("offset", "100%");
            stop100.SetAttribute("stop-color", "blue");

            // Assemble the gradient
            linearGradient.AppendChild(stop0);
            linearGradient.AppendChild(stop50);
            linearGradient.AppendChild(stop100);
            defs.AppendChild(linearGradient);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
