// Task: Load an SVG, replace all stroke colors named black with RGBA 0,0,0,0.6, then save the document.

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
            // Select every element in the document
            var allElements = document.QuerySelectorAll("*");

            // Replace stroke="black" with a semi‑transparent black RGBA value
            foreach (Element element in allElements)
            {
                string stroke = element.GetAttribute("stroke");
                if (!string.IsNullOrEmpty(stroke) && stroke.Equals("black", StringComparison.OrdinalIgnoreCase))
                {
                    element.SetAttribute("stroke", "rgba(0,0,0,0.6)");
                }
            }

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
