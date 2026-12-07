// Task: Load an SVG, retrieve the ID of a specified element, and write the ID to a local text file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string svgFile = "input.svg";

        // Output text file that will contain the element ID
        const string outputFile = "element_id.txt";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(svgFile))
        {
            // Locate the element with the known ID using a CSS selector.
            // Change "#rect1" to the required selector if a different element is needed.
            Element element = document.QuerySelector("#rect1");

            if (element == null)
                throw new InvalidOperationException("The specified element was not found in the SVG.");

            // The Id property is defined on SVGElement (base class of all SVG DOM elements)
            string id = (element as SVGElement)?.Id;

            if (string.IsNullOrEmpty(id))
                throw new InvalidOperationException("The selected element does not have an Id attribute.");

            // Write the retrieved ID to a text file
            File.WriteAllText(outputFile, id);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
