// Task: Use Builder API to create rectangle with transform attribute "rotate(60,50,50)", then save; attach
//       the rectangle to the SVG root and save a local SVG file.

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
            // Build the root <svg> element, set its size and add a rectangle with a rotate transform
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // optional canvas size
                .AddRect(r => r
                    .Rect(10, 10, 80, 80)                  // x, y, width, height
                    .Transform(t => t.Rotate(60, 50, 50))) // rotate(60,50,50)
                .Build(document.RootElement);                          // attach to the document

            // Save the SVG to a local file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
