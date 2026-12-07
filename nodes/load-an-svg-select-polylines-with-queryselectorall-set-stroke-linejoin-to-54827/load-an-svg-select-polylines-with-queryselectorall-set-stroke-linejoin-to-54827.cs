// Task: Load an SVG, select polylines with QuerySelectorAll, set stroke-linejoin to round, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the edited SVG output
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all <polyline> elements using a CSS selector
            NodeList polylineNodes = document.QuerySelectorAll("polyline");

            // Update each polyline: set stroke-linejoin to round
            foreach (Node node in polylineNodes)
            {
                if (node is SVGPolylineElement polyline)
                {
                    polyline.SetAttribute("stroke-linejoin", "round");
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
