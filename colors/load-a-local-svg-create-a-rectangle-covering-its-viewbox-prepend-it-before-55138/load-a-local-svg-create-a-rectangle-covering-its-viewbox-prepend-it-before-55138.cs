// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ff00ff using an inline style, and save the updated SVG.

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

            // Create a <rect> element that covers the entire viewBox
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");

            // Apply fill color via an inline style
            rectElement.Style.SetProperty("fill", "#ff00ff");

            // Insert the rectangle as the first child (background) of the <svg> element
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
