// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #8b0000 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a <rect> element that will act as the background
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Position the rectangle at the origin
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;

            // Make the rectangle cover the entire viewBox using percentages
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");

            // Set the fill colour via an inline style
            rectElement.Style.SetProperty("fill", "#8b0000");

            // Insert the rectangle as the first child so it appears behind existing content
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
