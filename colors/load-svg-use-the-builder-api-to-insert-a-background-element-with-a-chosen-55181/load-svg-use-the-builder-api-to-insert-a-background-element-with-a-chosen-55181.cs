// Task: Load SVG, use the Builder API to insert a background element with a chosen color, then save.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            var svgRoot = document.RootElement;

            // Build a background rectangle (inside a <g> element) that covers the canvas
            var backgroundGroup = new SVGGElementBuilder()
                .AddRect(r => r
                    .Rect(0, 0, 400, 300)          // position and size
                    .Fill(Color.LightBlue))        // chosen background color
                .Build(document);                  // create the element in the document

            // Insert the background group as the first child so it appears behind other content
            svgRoot.InsertBefore(backgroundGroup, svgRoot.FirstChild);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
