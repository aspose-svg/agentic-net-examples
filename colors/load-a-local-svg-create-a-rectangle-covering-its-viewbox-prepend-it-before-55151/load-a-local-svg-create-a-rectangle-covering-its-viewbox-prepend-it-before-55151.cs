// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ff69b4 using an inline style, and save the updated SVG.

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

            // Create a <rect> element in the SVG namespace
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position the rectangle at the origin (optional, defaults to 0)
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;

            // Make the rectangle cover the entire viewBox using percentages
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");

            // Set the fill colour via an inline style (#ff69b4 – hot pink)
            rect.Style.SetProperty("fill", "#ff69b4");

            // Insert the rectangle as the first child so it appears behind existing content
            svgRoot.InsertBefore(rect, svgRoot.FirstChild);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
