// Task: Load an SVG, select a group by CSS selector, set its SVG transform attribute to rotate(45), and save
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";

        // Output SVG file
        const string outputFile = "rotated.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select the group with id="shapesGroup" using a CSS selector
            Element group = svgRoot.QuerySelector("g#shapesGroup");
            if (group == null)
                throw new InvalidOperationException("Group 'shapesGroup' not found in the SVG.");

            // Apply a rotation transform of 45 degrees to the selected group
            group.SetAttribute("transform", "rotate(45)");

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
