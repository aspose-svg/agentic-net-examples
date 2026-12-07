// Task: Inspect presentation attributes of a shape element using DOM inspection tools and export the SVG.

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
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the first shape element (has class "shape")
            Element shape = document.QuerySelector(".shape");
            if (shape == null)
            {
                Console.WriteLine("No element with class \"shape\" was found.");
                return;
            }

            // Print presentation attributes of the shape
            Console.WriteLine("Presentation attributes of the selected shape:");
            foreach (string name in shape.GetAttributeNames())
            {
                // Get the attribute value
                string value = shape.GetAttribute(name);
                Console.WriteLine($"{name} = {value}");
            }

            // Optionally, show the element markup
            Console.WriteLine("\nElement markup:");
            Console.WriteLine(shape.OuterHTML);

            // Save the (unchanged) SVG document to a new file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
