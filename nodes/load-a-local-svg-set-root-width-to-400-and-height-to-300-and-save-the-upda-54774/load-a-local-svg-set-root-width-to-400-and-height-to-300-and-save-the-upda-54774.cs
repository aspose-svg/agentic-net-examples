// Task: Load a local SVG, set root width to 400 and height to 300, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG (has different width/height than required)
        const string inputPath = "shapes.svg";
        // Output SVG with updated dimensions
        const string outputPath = "updated.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Set the required width and height on the root element
            root.Width.BaseVal.Value = 400;
            root.Height.BaseVal.Value = 300;

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
