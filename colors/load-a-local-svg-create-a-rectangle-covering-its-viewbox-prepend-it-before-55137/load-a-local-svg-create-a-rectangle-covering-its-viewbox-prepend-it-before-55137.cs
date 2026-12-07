// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ffff00 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the updated SVG file
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element that covers the whole canvas
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position at (0,0) and size to 100% of the viewBox
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");

            // Apply fill colour via an inline style
            rect.Style.SetProperty("fill", "#ffff00");

            // Insert the rectangle as the first child (behind existing painted content)
            svgRoot.InsertBefore(rect, svgRoot.FirstChild);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
