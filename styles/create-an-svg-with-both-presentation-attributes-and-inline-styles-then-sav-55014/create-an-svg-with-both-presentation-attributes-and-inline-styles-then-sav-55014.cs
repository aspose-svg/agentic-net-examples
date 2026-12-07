// Task: Create an SVG with both presentation attributes and inline styles, then save with the updated
//       styling applied.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Prepare SVG markup with a rectangle that has a presentation attribute (fill="blue")
        string svgMarkup = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                                <rect id='myRect' x='20' y='20' width='160' height='160' fill='blue' />
                             </svg>";

        // Create a new SVG document from the markup (no external file is loaded)
        using (SVGDocument document = new SVGDocument(svgMarkup, "."))
        {
            // Locate the rectangle element by its id
            Element rect = document.QuerySelector("#myRect");
            if (rect == null)
            {
                Console.WriteLine("Rectangle element not found.");
                return;
            }

            // Apply an inline style that overrides the presentation attribute
            rect.SetAttribute("style", "fill: red; stroke: black; stroke-width: 4");

            // Save the updated SVG to a file in the working directory
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
