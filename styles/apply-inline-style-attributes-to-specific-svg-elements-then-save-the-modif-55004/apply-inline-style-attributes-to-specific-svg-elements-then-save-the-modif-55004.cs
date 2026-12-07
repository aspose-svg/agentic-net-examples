// Task: Apply inline style attributes to specific SVG elements, then save the modified SVG file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Output SVG file
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Example: apply an inline style to the rectangle with id="rect1"
            Element rect = document.QuerySelector("#rect1");
            if (rect != null)
            {
                rect.SetAttribute("style", "fill: #ff0000; stroke: #000000");
            }

            // Example: apply an inline style to the circle with id="circle1"
            Element circle = document.QuerySelector("#circle1");
            if (circle != null)
            {
                circle.SetAttribute("style", "fill: #00ff00; stroke: #0000ff");
            }

            // Example: apply an inline style to the text element with id="text1"
            Element text = document.QuerySelector("#text1");
            if (text != null)
            {
                text.SetAttribute("style", "fill: #333333; stroke: none");
            }

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
