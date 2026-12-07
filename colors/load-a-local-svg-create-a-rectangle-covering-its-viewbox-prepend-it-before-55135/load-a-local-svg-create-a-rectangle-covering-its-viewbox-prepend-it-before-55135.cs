// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #00ff00 using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a <rect> element that covers the whole viewBox
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");

            // Set the fill colour via an inline style
            rectElement.Style.SetProperty("fill", "#00ff00");

            // Insert the rectangle as the first child (behind existing painted content)
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
