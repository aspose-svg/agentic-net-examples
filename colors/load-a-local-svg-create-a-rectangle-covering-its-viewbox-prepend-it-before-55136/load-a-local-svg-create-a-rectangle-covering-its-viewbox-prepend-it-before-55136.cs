// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #0000ff using an inline style, and save the updated SVG.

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
            SVGSVGElement svgElement = document.RootElement;

            // Namespace for SVG elements
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element that will act as a background
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Position the rectangle at the origin
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;

            // Make the rectangle cover the whole viewBox using percentages
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");

            // Set the fill colour via an inline style
            rectElement.Style.SetProperty("fill", "#0000ff");

            // Insert the rectangle as the first child so it appears behind existing content
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
