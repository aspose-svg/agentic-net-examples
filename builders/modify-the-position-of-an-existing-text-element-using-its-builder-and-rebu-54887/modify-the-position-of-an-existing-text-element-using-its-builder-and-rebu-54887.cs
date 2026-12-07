// Task: Modify the position of an existing text element using its builder and rebuild the SVG; attach the
//       constructed elements and save a local SVG document.

// Program.cs
// Modifies the position of an existing <text> element using the SVG Builder API
// and saves the updated SVG document.

using System;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the first <text> element (e.g., the one with id="text1")
            SVGTextElement textElement = document
                .GetElementsByTagName("text")
                .FirstOrDefault() as SVGTextElement;

            if (textElement == null)
                throw new InvalidOperationException("No <text> element found in the SVG document.");

            // Modify its position using the SVGTextElementBuilder
            // (e.g., move the text to coordinates (100,200))
            new SVGTextElementBuilder()
                .X(100)   // New X coordinate
                .Y(200)   // New Y coordinate
                .Build(textElement); // Apply changes to the existing element

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
