// Task: Close the current path by invoking Z to create a sealed shape; assign PathBuilder.Build() to a path
//       d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the path data using PathBuilder and close the shape with Z
            PathBuilder pathBuilder = new PathBuilder();
            pathBuilder
                .M(50, 50)   // Move to start point
                .L(150, 50)  // Line to right
                .L(150, 150) // Line down
                .L(50, 150)  // Line left
                .Z();         // Close the path (seal the shape)

            // Convert the built path to a string for the 'd' attribute
            string pathData = pathBuilder.Build();

            // Create the <svg> root element and add the <path> element using the built data
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)               // Canvas size
                .ViewBox(0, 0, 200, 200)              // ViewBox for scaling
                .AddPath(p => p
                    .SetAttribute("d", pathData)      // Assign the path data
                    .Fill(Color.Teal))                // Fill the shape
                .Build(document.FirstChild as SVGSVGElement); // Attach to the document root

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
