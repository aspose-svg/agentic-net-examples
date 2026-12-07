// Task: Load a local SVG, select #wave and set its d to M 10 50 Q 50 10 90 50, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // ------------------------------------------------------------
        // 1. Create a minimal SVG containing a <path id="wave"> element
        // ------------------------------------------------------------
        using (SVGDocument doc = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement root = doc.RootElement;

            // Create the <path> element
            SVGPathElement wavePath = (SVGPathElement)doc.CreateElementNS(SvgNamespace, "path");
            wavePath.SetAttribute("id", "wave");
            // Placeholder geometry – will be replaced later
            wavePath.SetAttribute("d", "M0 0 L0 0");
            // Make the path visible
            wavePath.SetAttribute("stroke", "black");
            wavePath.SetAttribute("fill", "none");

            // Add the path to the document
            root.AppendChild(wavePath);

            // Save the initial SVG
            doc.Save(inputFile);
        }

        // ------------------------------------------------------------
        // 2. Load the SVG, locate #wave and update its 'd' attribute
        // ------------------------------------------------------------
        using (SVGDocument doc = new SVGDocument(inputFile))
        {
            // Find the element with id="wave"
            Element wave = doc.QuerySelector("#wave");
            if (wave == null)
                throw new InvalidOperationException("Element with id 'wave' was not found.");

            // Set the new path data
            wave.SetAttribute("d", "M 10 50 Q 50 10 90 50");

            // Save the modified SVG
            doc.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
