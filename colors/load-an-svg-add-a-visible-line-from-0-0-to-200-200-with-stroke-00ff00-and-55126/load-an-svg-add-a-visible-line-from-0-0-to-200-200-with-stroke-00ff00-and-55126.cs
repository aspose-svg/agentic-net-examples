// Task: Load an SVG, add a visible line from 0,0 to 200,200 with stroke #00FF00 and stroke-width 2, and
//       save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // SVG namespace URI required for creating new elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a new <line> element
            SVGLineElement line = (SVGLineElement)document.CreateElementNS(SvgNamespace, "line");

            // Set geometry attributes
            line.SetAttribute("x1", "0");
            line.SetAttribute("y1", "0");
            line.SetAttribute("x2", "200");
            line.SetAttribute("y2", "200");

            // Set visual style attributes
            line.SetAttribute("stroke", "#00FF00");
            line.SetAttribute("stroke-width", "2");

            // Append the line to the SVG root
            svgRoot.AppendChild(line);

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
