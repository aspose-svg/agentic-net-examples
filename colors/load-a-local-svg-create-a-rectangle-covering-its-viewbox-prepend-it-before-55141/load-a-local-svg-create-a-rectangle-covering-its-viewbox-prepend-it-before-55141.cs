// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #808080 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element that covers the whole viewBox
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position at (0,0) and size to 100% of the viewport
            backgroundRect.X.BaseVal.Value = 0;
            backgroundRect.Y.BaseVal.Value = 0;
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");

            // Apply fill colour via an inline style
            backgroundRect.Style.SetProperty("fill", "#808080");

            // Insert the rectangle as the first child so it appears behind existing content
            svgRoot.InsertBefore(backgroundRect, svgRoot.FirstChild);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
