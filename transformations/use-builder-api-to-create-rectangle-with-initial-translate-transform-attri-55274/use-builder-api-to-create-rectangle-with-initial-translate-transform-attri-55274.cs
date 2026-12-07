// Task: Use Builder API to create rectangle with initial translate transform attribute, then save; attach
//       the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <rect> element with a translate transform using the Builder API
            var rect = new SVGRectElementBuilder()
                .Rect(50, 50, 100, 100)          // x, y, width, height
                .Fill(Color.Blue)                // fill colour
                .Transform(t => t.Translate(150, 50)) // initial translate transform
                .Build(document);                // create the element

            // Attach the rectangle to the root <svg> element
            document.RootElement.AppendChild(rect);

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
