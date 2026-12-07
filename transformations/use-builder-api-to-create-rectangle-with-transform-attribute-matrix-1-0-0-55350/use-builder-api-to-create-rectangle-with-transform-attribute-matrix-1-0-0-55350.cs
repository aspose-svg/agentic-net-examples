// Task: Use Builder API to create rectangle with transform attribute "matrix(1,0,0,1,30,40)", then save;
//       attach the rectangle to the SVG root and save a local SVG file.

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
            // Build the <svg> root element and add a <rect> with the required transform
            new SVGSVGElementBuilder()
                .AddRect(rect => rect
                    .X(0)                // rectangle position (can be any value)
                    .Y(0)
                    .Width(120)          // rectangle size (can be any value)
                    .Height(80)
                    // Apply the exact transform string using the builder extension
                    .SetAttribute("transform", "matrix(1,0,0,1,30,40)"))
                // Build the element hierarchy into the existing document root
                .Build(document.RootElement);

            // Save the SVG file in the current working directory
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
