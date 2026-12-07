// Task: Load SVG, update the opacity attribute on a group element to increase transparency, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        string inputPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select the group whose opacity we want to change (e.g., <g id="shapesGroup">)
            Element group = document.QuerySelector("#shapesGroup");
            if (group == null)
                throw new InvalidOperationException("Group element with id 'shapesGroup' not found.");

            // Increase transparency by setting a lower opacity value (0 = fully transparent, 1 = opaque)
            group.SetAttribute("opacity", "0.5");

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
