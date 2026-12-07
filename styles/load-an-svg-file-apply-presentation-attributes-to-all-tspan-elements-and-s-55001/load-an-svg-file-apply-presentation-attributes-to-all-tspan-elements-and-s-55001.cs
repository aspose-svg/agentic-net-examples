// Task: Load an SVG file, apply presentation attributes to all <tspan> elements, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Input SVG that contains <tspan> elements
        string inputPath = "text.svg";
        // Output SVG after applying presentation attributes
        string outputPath = "output.svg";

        // Load the SVG document from file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all <tspan> elements in the document
            NodeList tSpans = document.QuerySelectorAll("tspan");

            // Apply presentation attributes to each <tspan>
            foreach (Element tSpan in tSpans)
            {
                // Example attributes – you can adjust values as needed
                tSpan.SetAttribute("fill", "red");          // presentation attribute
                tSpan.SetAttribute("font-size", "24");      // presentation attribute
            }

            // Save the modified SVG back to disk
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
