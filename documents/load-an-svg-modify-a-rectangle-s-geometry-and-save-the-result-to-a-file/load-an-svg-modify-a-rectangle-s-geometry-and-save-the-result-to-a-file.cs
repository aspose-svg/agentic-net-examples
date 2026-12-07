// Task: Load an SVG, modify a rectangle's geometry, and save the result to a file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";
        // Output SVG file
        const string outputPath = "modified.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the first <rect> element in the document
            SVGRectElement rect = document.RootElement.QuerySelector("rect") as SVGRectElement;
            if (rect == null)
            {
                Console.WriteLine("No <rect> element was found.");
                return;
            }

            // Modify rectangle geometry
            rect.X.BaseVal.Value = 50;      // new X position
            rect.Y.BaseVal.Value = 30;      // new Y position
            rect.Width.BaseVal.Value = 200; // new width
            rect.Height.BaseVal.Value = 150; // new height

            // Save the edited SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
