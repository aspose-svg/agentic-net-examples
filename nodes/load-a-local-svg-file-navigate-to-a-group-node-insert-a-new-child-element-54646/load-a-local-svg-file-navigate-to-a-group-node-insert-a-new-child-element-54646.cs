// Task: Load a local SVG file, navigate to a group node, insert a new child element, and save.

using System;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths are relative to the current working directory.
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Find the first <g> element with id="shapesGroup".
            SVGGElement targetGroup = svgRoot
                .GetElementsByTagName("g")
                .FirstOrDefault(e => (e as SVGGElement)?.Id == "shapesGroup") as SVGGElement;

            if (targetGroup == null)
            {
                Console.WriteLine("Group with id='shapesGroup' not found.");
                return;
            }

            // Create a new <rect> element.
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;      // X position
            rect.Y.BaseVal.Value = 20;      // Y position
            rect.Width.BaseVal.Value = 60;  // Width
            rect.Height.BaseVal.Value = 40; // Height
            rect.SetAttribute("fill", "#FF0000"); // Red fill

            // Insert the rectangle as a child of the target group.
            targetGroup.AppendChild(rect);

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
