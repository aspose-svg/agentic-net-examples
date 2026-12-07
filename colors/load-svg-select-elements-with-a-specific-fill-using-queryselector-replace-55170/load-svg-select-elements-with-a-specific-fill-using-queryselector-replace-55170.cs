// Task: Load SVG, select elements with a specific fill using QuerySelector, replace the fill, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Select the first element that has a fill attribute equal to "red"
            // (e.g., the circle with id="dotRed")
            Element element = root.QuerySelector("[fill='red']");

            // If such an element exists, replace its fill color with "blue"
            if (element != null)
            {
                element.SetAttribute("fill", "blue");
            }

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
