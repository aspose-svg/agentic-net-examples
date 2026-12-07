// Task: Load an SVG, apply RGBA 128,0,128,0.3 to fill of all <polygon> elements, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file named "input.svg" from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select all <polygon> elements in the document
            var polygons = document.QuerySelectorAll("polygon");

            // Apply the semi‑transparent purple fill to each polygon
            foreach (Element polygon in polygons)
            {
                polygon.SetAttribute("fill", "rgba(128,0,128,0.3)");
            }

            // Save the modified SVG to "output.svg" in the current directory
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
