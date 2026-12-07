// Task: Load SVG, replace a CSS inline style color with an HSLA transparent value, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select the rectangle that has its stroke defined via the CSS class ".shape"
            Element target = document.QuerySelector("#rect1");
            if (target == null)
                throw new InvalidOperationException("Element with id 'rect1' not found.");

            // Apply an HSLA transparent stroke using the element's inline style
            if (target is SVGElement svgElement)
            {
                // Set the stroke property; empty priority means default (no !important)
                svgElement.Style.SetProperty("stroke", "hsla(120, 100%, 50%, 0.5)", string.Empty);
            }
            else
            {
                throw new InvalidOperationException("Target element is not an SVG element that supports inline styles.");
            }

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine("Saved output.svg");
        }
    }
}
