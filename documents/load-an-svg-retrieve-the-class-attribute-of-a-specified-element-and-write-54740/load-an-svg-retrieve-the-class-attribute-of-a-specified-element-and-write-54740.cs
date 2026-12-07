// Task: Load an SVG, retrieve the class attribute of a specified element, and write it to a local text file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the SVG file (present in the working directory)
        const string svgPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Locate the element whose class attribute we want.
            // Here we use the rectangle with id="rect1" as an example.
            Element element = document.QuerySelector("#rect1");

            if (element == null)
            {
                Console.WriteLine("Element with id 'rect1' not found.");
                return;
            }

            // Retrieve the value of the 'class' attribute
            string classValue = element.GetAttribute("class");

            // Write the class attribute value to a text file
            const string outputPath = "class.txt";
            File.WriteAllText(outputPath, classValue ?? string.Empty);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
