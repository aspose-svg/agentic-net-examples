// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ff8c00 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (relative to the working directory)
        const string inputFile = "input.svg";
        // Path for the updated SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element that covers the whole viewBox
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");

            // Set the fill colour using an inline style
            rect.Style.SetProperty("fill", "#ff8c00");

            // Insert the rectangle as the first child (behind existing painted content)
            svgRoot.InsertBefore(rect, svgRoot.FirstChild);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
