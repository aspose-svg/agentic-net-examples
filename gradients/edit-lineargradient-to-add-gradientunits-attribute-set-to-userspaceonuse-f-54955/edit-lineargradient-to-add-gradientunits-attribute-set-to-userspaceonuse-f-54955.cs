// Task: Edit linearGradient to add gradientUnits attribute set to userSpaceOnUse for precise coordinate
//       control, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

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
            SVGSVGElement root = document.RootElement;

            // Create a <defs> container and attach it to the root
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            root.AppendChild(defs);

            // Create a <linearGradient> element
            Element linearGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "myGradient");
            // Add the required gradientUnits attribute
            linearGradient.SetAttribute("gradientUnits", "userSpaceOnUse");

            // (Optional) Add two stop elements so the gradient is visible
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");

            // Assemble the gradient definition
            linearGradient.AppendChild(stop1);
            linearGradient.AppendChild(stop2);
            defs.AppendChild(linearGradient);

            // Save the SVG document
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
