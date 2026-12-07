// Task: Load an SVG, modify a polyline's transform attribute, and save to a file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG containing a <polyline id="polyline1">
        const string inputFile = "input.svg";
        // Output file name
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the polyline element by its ID
            SVGPolylineElement polyline = document.RootElement.GetElementById("polyline1") as SVGPolylineElement;
            if (polyline == null)
                throw new InvalidOperationException("Polyline with ID 'polyline1' not found.");

            // Modify the transform attribute (e.g., translate the polyline)
            polyline.SetAttribute("transform", "translate(50,30)");

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
