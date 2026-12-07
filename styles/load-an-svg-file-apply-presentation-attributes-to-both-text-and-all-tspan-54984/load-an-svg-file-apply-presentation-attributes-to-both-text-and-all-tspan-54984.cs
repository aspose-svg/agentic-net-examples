// Task: Load an SVG file, apply presentation attributes to both <text> and all <tspan> elements, and save
//       the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG that contains <text> and <tspan> elements
        string inputPath = "text.svg";

        // Output file name
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Apply presentation attributes to every <text> element
            var textElements = document.QuerySelectorAll("text");
            foreach (Element elem in textElements)
            {
                elem.SetAttribute("fill", "red");        // presentation attribute
                elem.SetAttribute("font-size", "24");   // presentation attribute
            }

            // Apply the same presentation attributes to every <tspan> element
            var tspanElements = document.QuerySelectorAll("tspan");
            foreach (Element elem in tspanElements)
            {
                elem.SetAttribute("fill", "red");
                elem.SetAttribute("font-size", "24");
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
