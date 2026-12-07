// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ff4500 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element that covers the whole viewBox
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");

            // Apply fill via an inline style
            rect.Style.SetProperty("fill", "#ff4500");

            // Insert the rectangle as the first child (behind existing painted content)
            svgRoot.InsertBefore(rect, svgRoot.FirstChild);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
