// Task: Add a text element using AddText, then apply a lambda to set its styles before saving the file;
//       attach the constructed elements and save a local SVG document.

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
            // Build the root <svg> element and add a text element with styled attributes
            var svg = new SVGSVGElementBuilder()
                .Width(400).Height(300) // optional canvas size
                .AddText(t => t
                    .X(20)                     // X position
                    .Y(50)                     // Y position
                    .Fill(Color.Black)         // Text fill color
                    .FontSize(24, LengthType.Pt) // Font size in points
                    .AddContent("Hello, Aspose!")) // Text content
                .Build(document.RootElement); // Attach to the document's root

            // Save the SVG file to the working directory
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
