// Task: Load an SVG, update the d attribute of a complex path, and save to a file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputFile = "input.svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the <path> element with id="path1"
            // QuerySelector supports CSS selectors; #id selects by id.
            SVGPathElement pathElement = document.QuerySelector("#path1") as SVGPathElement;
            if (pathElement == null)
            {
                Console.WriteLine("Path element with id 'path1' not found.");
                return;
            }

            // New path data – replace the existing 'd' attribute.
            // This example draws a simple triangle; replace with any complex data as needed.
            string newPathData = "M 100 100 L 300 100 L 200 300 Z";

            // Update the 'd' attribute of the path.
            pathElement.SetAttribute("d", newPathData);

            // Save the modified SVG to a new file.
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
