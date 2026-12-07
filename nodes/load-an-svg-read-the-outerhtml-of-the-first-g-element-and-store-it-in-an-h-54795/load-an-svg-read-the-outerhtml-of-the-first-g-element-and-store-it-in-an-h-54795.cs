// Task: Load an SVG, read the OuterHTML of the first <g> element, and store it in an HTML file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputPath = "input.svg";

        // Output HTML file that will contain the <g> element markup
        const string outputPath = "output.html";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Find the first <g> element using a CSS selector
            Element gElement = document.QuerySelector("g");

            if (gElement == null)
            {
                Console.WriteLine("No <g> element was found in the SVG.");
                return;
            }

            // Get the markup of the <g> element (including its children)
            string outerHtml = gElement.OuterHTML;

            // Write the markup to an HTML file
            File.WriteAllText(outputPath, outerHtml);
        }

        // Inform the user
        Console.WriteLine($"Saved {outputPath}");
    }
}
