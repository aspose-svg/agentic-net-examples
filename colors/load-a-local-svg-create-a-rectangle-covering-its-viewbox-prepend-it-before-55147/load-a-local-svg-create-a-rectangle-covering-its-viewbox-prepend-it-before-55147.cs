// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ff1493 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element that covers the whole viewBox
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            backgroundRect.X.BaseVal.Value = 0;
            backgroundRect.Y.BaseVal.Value = 0;
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");

            // Apply fill colour via an inline style
            backgroundRect.Style.SetProperty("fill", "#ff1493");

            // Insert the rectangle as the first child (behind existing painted content)
            svgRoot.InsertBefore(backgroundRect, svgRoot.FirstChild);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine("Saved output.svg");
    }
}
