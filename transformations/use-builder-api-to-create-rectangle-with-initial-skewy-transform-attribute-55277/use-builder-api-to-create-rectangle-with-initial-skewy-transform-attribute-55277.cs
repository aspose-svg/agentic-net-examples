// Task: Use Builder API to create rectangle with initial skewY transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build a rectangle with geometry and an initial skewY transform
            SVGRectElement rect = new SVGRectElementBuilder()
                .Rect(10, 20, 100, 50)               // x, y, width, height
                .Transform(t => t.SkewY(30))          // apply skewY(30) transform
                .Build(document);                     // create the element in the document

            // Attach the rectangle to the root <svg> element
            document.RootElement.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
