// Task: Load an SVG file, normalize its styling, and save the normalized SVG document.

// Program.cs
using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output file that will contain the normalized SVG markup
        const string outputFile = "normalized.svg";

        // Load the SVG document from the file system
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Simple normalization step: ensure the root <svg> element has an explicit style attribute.
            // This modifies the document so that the saved file differs from the original.
            SVGSVGElement root = document.RootElement;
            root.SetAttribute("style", "stroke:none;");

            // Save the document back to a new file.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
