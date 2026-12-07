// Task: Load a local SVG file, edit path data of a specific <path> element, and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document from the local file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Access the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find the <path> element with id="path1"
            SVGPathElement pathElement = svgRoot.QuerySelector("#path1") as SVGPathElement;
            if (pathElement == null)
                throw new InvalidOperationException("Path element with id 'path1' not found.");

            // Replace its path data (the 'd' attribute) with a new rectangle shape
            pathElement.SetAttribute("d", "M10 10 L200 10 L200 200 L10 200 Z");

            // Save the edited SVG document
            document.Save(outputFile);
        }

        Console.WriteLine("Saved output.svg");
    }
}
