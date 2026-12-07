// Task: Load a local SVG file, add a transform attribute to a specific group, and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        string inputPath = "input.svg";
        // Path for the modified SVG output
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find the target group by its id (e.g., the group with id="shapesGroup")
            SVGGElement targetGroup = svgRoot.QuerySelector("#shapesGroup") as SVGGElement;
            if (targetGroup == null)
                throw new InvalidOperationException("Group with id 'shapesGroup' not found.");

            // Apply a simple translate transform to keep the result visible
            targetGroup.SetAttribute("transform", "translate(20,30)");

            // Save the modified document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
