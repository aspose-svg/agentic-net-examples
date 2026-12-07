// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #c0c0c0 using an inline style, and save the updated SVG.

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

            // Create a <rect> element that will serve as the background
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Position the rectangle at the origin
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;

            // Make the rectangle cover the entire viewBox using percentages
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");

            // Set the fill colour via an inline style
            rectElement.Style.SetProperty("fill", "#c0c0c0");

            // Insert the rectangle as the first child so it appears behind existing content
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
