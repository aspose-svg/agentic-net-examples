// Task: Change the fill attribute of an element in an SVG, then save the modified SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        string inputPath = "input.svg";
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find the first <rect> element (you can change the selector as needed)
            SVGRectElement rectElement = svgRoot.QuerySelector("rect") as SVGRectElement;
            if (rectElement == null)
            {
                Console.WriteLine("No <rect> element was found.");
                return;
            }

            // Change its fill color
            rectElement.SetAttribute("fill", "lime");

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
