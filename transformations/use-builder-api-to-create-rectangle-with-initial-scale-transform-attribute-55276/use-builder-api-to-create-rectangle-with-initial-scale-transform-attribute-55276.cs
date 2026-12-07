// Task: Use Builder API to create rectangle with initial scale transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element, add a rectangle with an initial scale transform,
            // and attach it to the document's root.
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // canvas size
                .AddRect(r => r
                    .Rect(20, 20, 80, 40)                  // x, y, width, height
                    .Fill(Color.Green)                     // visible fill
                    .Transform(t => t.Scale(1.5, 1.5)))    // initial scale transform
                .Build(document.FirstChild as SVGSVGElement); // attach to root

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
