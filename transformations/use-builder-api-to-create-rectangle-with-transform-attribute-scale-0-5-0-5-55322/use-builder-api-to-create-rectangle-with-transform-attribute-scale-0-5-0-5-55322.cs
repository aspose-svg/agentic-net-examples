// Task: Use Builder API to create rectangle with transform attribute "scale(0.5,0.5) skewY(10)", then save;
//       attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;   // for Color (optional)

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and add a rectangle with the required transform
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // optional canvas size
                .AddRect(r => r
                    .Rect(0, 0, 100, 100)                  // x, y, width, height
                    .Transform(t => t
                        .Scale(0.5, 0.5)                   // scale(0.5,0.5)
                        .SkewY(10))                        // skewY(10)
                    .Fill(Color.LightGray))                // optional fill so the rect is visible
                .Build(document.RootElement);                          // attaches the <svg> (with the rect) to the document

            // Save the SVG file to the working directory
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
