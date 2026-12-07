// Task: Load an SVG, read the OuterHTML of the document root element, and write it to a text file.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the SVG file to be loaded (present in the working directory)
        const string svgPath = "input.svg";

        // Path for the text file that will contain the root element markup
        const string outputPath = "output.txt";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Get the outer HTML of the root <svg> element
            string rootMarkup = document.DocumentElement.OuterHTML;

            // Write the markup to a text file
            File.WriteAllText(outputPath, rootMarkup);
        }

        // Inform the user about the created file
        Console.WriteLine($"Saved {outputPath}");
    }
}
