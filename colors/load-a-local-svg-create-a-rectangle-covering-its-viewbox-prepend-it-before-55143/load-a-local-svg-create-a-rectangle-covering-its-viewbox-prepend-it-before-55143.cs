// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #800080 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (relative to the working directory)
        const string inputPath = "input.svg";
        // Path for the updated SVG file
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a <rect> element that covers the whole canvas
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position at (0,0) – defaults are fine, but set explicitly for clarity
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;

            // Use percentages to cover the entire viewBox
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");

            // Apply fill colour via an inline style
            rectElement.Style.SetProperty("fill", "#800080");

            // Insert the rectangle as the first child (behind existing painted content)
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
