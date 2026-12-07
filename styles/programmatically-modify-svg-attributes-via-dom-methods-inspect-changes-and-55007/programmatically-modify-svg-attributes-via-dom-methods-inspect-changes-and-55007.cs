// Task: Programmatically modify SVG attributes via DOM methods, inspect changes, and save the resulting SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths to the input and output SVG files (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // -----------------------------------------------------------------
            // Modify the fill attribute of the rectangle with id="rect1"
            // -----------------------------------------------------------------
            Element rect = document.QuerySelector("rect#rect1");
            if (rect != null)
            {
                rect.SetAttribute("fill", "#FF0000"); // set fill to red
                string newFill = rect.GetAttribute("fill");
                Console.WriteLine($"Rectangle fill attribute updated to: {newFill}");
            }

            // -----------------------------------------------------------------
            // Modify the stroke attribute of the circle with id="circle1"
            // -----------------------------------------------------------------
            Element circle = document.QuerySelector("circle#circle1");
            if (circle != null)
            {
                circle.SetAttribute("stroke", "#00FF00"); // set stroke to green
                string newStroke = circle.GetAttribute("stroke");
                Console.WriteLine($"Circle stroke attribute updated to: {newStroke}");
            }

            // -----------------------------------------------------------------
            // Modify the opacity attribute of the line with id="line1"
            // -----------------------------------------------------------------
            Element line = document.QuerySelector("line#line1");
            if (line != null)
            {
                line.SetAttribute("opacity", "0.5"); // semi‑transparent
                string newOpacity = line.GetAttribute("opacity");
                Console.WriteLine($"Line opacity attribute updated to: {newOpacity}");
            }

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
