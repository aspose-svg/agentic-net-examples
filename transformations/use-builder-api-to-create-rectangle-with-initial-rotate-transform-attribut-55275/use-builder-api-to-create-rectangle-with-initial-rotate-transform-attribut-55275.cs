// Task: Use Builder API to create rectangle with initial rotate transform attribute including center
//       coordinates, then save; attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build a rectangle with position, size and an initial rotate transform
            // Rotate 45° around the rectangle centre (cx = 100, cy = 90)
            var rect = new SVGRectElementBuilder()
                .Rect(50, 50, 100, 80)               // x, y, width, height
                .Transform(t => t.Rotate(45, 100, 90)) // angle, cx, cy
                .Build(document);                     // creates the element (not yet attached)

            // Attach the rectangle to the root <svg> element
            document.RootElement.AppendChild(rect);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
